using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HololensGo.Common
{
    /// <summary>
    /// Minimal loopback HTTP server that serves a state line on GET /.
    /// Each connection is handled on its own task with bounded receive/send waits, so an
    /// idle or slow client can never block /state for subsequent connections. Dispose
    /// cancels the accept loop and closes the listener to unblock it.
    /// </summary>
    public sealed class LoopbackStateServer : IDisposable
    {
        private const int ClientTimeoutMs = 2000;

        private readonly Socket listener;
        private readonly Func<string> getStateLine;
        private readonly CancellationTokenSource cts = new CancellationTokenSource();
        private readonly int port;

        public LoopbackStateServer(int port, Func<string> getStateLine)
        {
            if (getStateLine == null) throw new ArgumentNullException(nameof(getStateLine));

            this.getStateLine = getStateLine;
            listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Loopback, port));
            listener.Listen(64);
            var localEndPoint = listener.LocalEndPoint as IPEndPoint;
            if (localEndPoint == null) throw new InvalidOperationException("Listener is not bound to an IP end point.");
            this.port = localEndPoint.Port;
            Task.Run(AcceptLoop);
        }

        public int Port => port;

        private void AcceptLoop()
        {
            try
            {
                while (!cts.IsCancellationRequested)
                {
                    Socket client;
                    try
                    {
                        client = listener.Accept();
                    }
                    catch (ObjectDisposedException)
                    {
                        break; // Dispose() closed the listener to stop shutdown
                    }
                    catch (SocketException) when (cts.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (SocketException)
                    {
                        continue;
                    }

                    // One task per client: an idle client can't hold up the next request.
                    _ = Task.Run(() => HandleClientAsync(client));
                }
            }
            catch { }
        }

        private void HandleClientAsync(Socket client)
        {
            try
            {
                client.ReceiveTimeout = ClientTimeoutMs;
                client.SendTimeout = ClientTimeoutMs;

                var buffer = new byte[1024];
                int received = 0;
                bool headersComplete = false;

                // Total header deadline: ReceiveTimeout only bounds one Receive call, so a
                // slow-drip client must not be able to hold the handler for the full
                // buffer size by trickling one byte per interval.
                int deadline = Environment.TickCount + ClientTimeoutMs;
                while (received < buffer.Length)
                {
                    int remaining = deadline - Environment.TickCount;
                    if (remaining <= 0)
                    {
                        break;
                    }

                    client.ReceiveTimeout = remaining;
                    int read = client.Receive(buffer, received, buffer.Length - received, SocketFlags.None);
                    if (read <= 0)
                    {
                        break;
                    }
                    received += read;
                    if (Encoding.ASCII.GetString(buffer, 0, received).Contains("\r\n\r\n"))
                    {
                        headersComplete = true;
                        break;
                    }
                }
                if (!headersComplete)
                {
                    return;
                }

                string body = getStateLine();
                string resp = "HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nConnection: close\r\nContent-Length: " + body.Length + "\r\n\r\n" + body;
                byte[] respBytes = Encoding.ASCII.GetBytes(resp);
                client.Send(respBytes, 0, respBytes.Length, SocketFlags.None);
            }
            catch (SocketException)
            {
                // Idle client, timeout, or reset connection: drop it and keep serving.
            }
            catch (ObjectDisposedException)
            {
                // Shutdown raced this client.
            }
            catch { }
            finally
            {
                try { client.Dispose(); } catch { }
            }
        }

        public void Dispose()
        {
            try { cts.Cancel(); } catch { }
            try { listener.Dispose(); } catch { }
            try { cts.Dispose(); } catch { }
        }
    }
}