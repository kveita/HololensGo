using System.Net;
using System.Numerics;
using System.Text;
using System.Threading;
using HololensGo.Models;

// Desktop harness: runs the app's autoplay driver on the real GameSession and serves the
// state over loopback HTTP (localhost:8099/state) so the host can read input->score.
// Mirrors Main.cs DoAutoThrow (head origin, fast throw, budget-limited) and GetStateLine.
var s = new GameSession
{
    TargetRespawnDelaySeconds = 0.2f,
    TargetDriftRadiusMeters = 0.2f,
    TargetBobHeightMeters = 0f,
    TargetDriftRadiansPerSecond = 1.0f,
};
s.SpawnTarget(new Vector3(0f, 0f, -1.5f));

const float ThrowInterval = 0.4f;
const float SpeedDivisor = 0.15f;   // fast: short flight, minimal gravity drop
const float MaxSpeed = 50f;
float nextThrow = 1.0f;             // brief delay like the app
int throws = 0;

var listener = new HttpListener();
listener.Prefixes.Add("http://127.0.0.1:8099/");
listener.Start();
_ = Task.Run(() =>
{
    while (true)
    {
        HttpListenerContext ctx;
        try { ctx = listener.GetContext(); } catch { break; }
        try
        {
            var body = StateLine(s);
            var bytes = Encoding.UTF8.GetBytes(body);
            ctx.Response.ContentType = "text/plain";
            ctx.Response.ContentLength64 = bytes.Length;
            ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
        }
        catch { }
        finally { ctx.Response.Close(); }
    }
});

var dt = 0.05f;
var sw = System.Diagnostics.Stopwatch.StartNew();
Console.WriteLine("AutoplayHarness: serving http://localhost:8099/state");
while (sw.Elapsed.TotalSeconds < 90)
{
    if (s.ElapsedSeconds >= nextThrow && s.Potatoes.Count < GameSession.MaxActivePotatoes && s.TargetVisible)
    {
        Vector3 origin = new Vector3(0f, 1.6f, 0f); // head height (mirrors app headPose)
        Vector3 target = s.TargetPosition;
        Vector3 delta = target - origin;
        float dist = delta.Length();
        if (dist > 0.05f)
        {
            Vector3 dir = delta / dist;
            float speed = Math.Min(dist / SpeedDivisor, MaxSpeed);
            s.TryThrow(new Potato { Position = origin + dir * 0.1f, Velocity = dir * speed, Lifetime = 0f });
            throws++;
        }
        nextThrow = s.ElapsedSeconds + ThrowInterval;
    }
    s.Update(dt, Vector3.Zero, 0f);
    Thread.Sleep(50);
}
static string StateLine(GameSession s)
{
    var t = s.TargetPosition;
    return $"Score={s.Score};Combo={s.Combo};Hits={s.Hits};Misses={s.Misses};BestCombo={s.BestCombo};TargetVisible={(s.TargetVisible ? 1 : 0)};Potatoes={s.Potatoes.Count};Elapsed={s.ElapsedSeconds:F2};TargetX={t.X:F3};TargetY={t.Y:F3};TargetZ={t.Z:F3}";
}