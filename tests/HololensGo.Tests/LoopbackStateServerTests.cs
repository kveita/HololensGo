using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HololensGo.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HololensGo.Tests;

[TestClass]
public class LoopbackStateServerTests
{
    private const string StateLine = "Score=42;Combo=3;Hits=5;Misses=1;BestCombo=3;TargetVisible=1;Potatoes=2;Elapsed=12.50;TargetX=0.100;TargetY=0.000;TargetZ=-1.500";

    private static string Fetch(int port, string request, int timeoutMs = 3000)
    {
        using var client = new TcpClient();
        if (!client.ConnectAsync("127.0.0.1", port).Wait(timeoutMs))
        {
            throw new TimeoutException("connect timed out");
        }

        using var stream = client.GetStream();
        stream.ReadTimeout = timeoutMs;
        byte[] req = Encoding.ASCII.GetBytes(request);
        stream.Write(req, 0, req.Length);

        using var ms = new MemoryStream();
        var buf = new byte[512];
        while (true)
        {
            int read = stream.Read(buf, 0, buf.Length);
            if (read <= 0) break;
            ms.Write(buf, 0, read);
        }
        return Encoding.ASCII.GetString(ms.ToArray());
    }

    private const string GetRequest = "GET /state HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n";

    [TestMethod]
    public void Server_IdleClientDoesNotBlockNextRequest()
    {
        using var server = new LoopbackStateServer(0, () => StateLine);

        // Connect and send nothing: this handler sits in Receive until its 2 s cap.
        using var idle = new TcpClient();
        idle.Connect("127.0.0.1", server.Port);
        Thread.Sleep(300);

        // A serial server with a blocking Receive would still be stuck on the idle
        // client here; the next request must be served immediately. The 1000 ms
        // deadline is shorter than the idle client's remaining ~1700 ms receive
        // window, so a serial server would fail this fetch instead of passing.
        string resp = Fetch(server.Port, GetRequest, 1000);
        StringAssert.Contains(resp, "200 OK");
        StringAssert.Contains(resp, StateLine);
    }

    [TestMethod]
    public void Server_HandlesManyConcurrentClients()
    {
        using var server = new LoopbackStateServer(0, () => StateLine);
        const int n = 8;
        var responses = new string[n];

        Parallel.For(0, n, i => responses[i] = Fetch(server.Port, GetRequest, 5000));

        for (int i = 0; i < n; i++)
        {
            Assert.IsTrue(responses[i].Contains("200 OK"), $"response {i} missing status: {responses[i]}");
            StringAssert.Contains(responses[i], StateLine);
        }
    }

    [TestMethod]
    public void Server_DisposesListener()
    {
        var server = new LoopbackStateServer(0, () => StateLine);
        int port = server.Port;
        server.Dispose();

        bool refused = false;
        try
        {
            using var client = new TcpClient();
            if (!client.ConnectAsync("127.0.0.1", port).Wait(1000))
            {
                throw new TimeoutException();
            }
        }
        catch (SocketException) { refused = true; }
        catch (IOException) { refused = true; }
        catch (TimeoutException) { refused = true; }
        catch (AggregateException) { refused = true; }

        Assert.IsTrue(refused, "listener should be closed after Dispose");
    }
}