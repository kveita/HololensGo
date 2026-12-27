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
    PerfectThrowEnabled = true,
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
            var body = ctx.Request.Url?.AbsolutePath == "/headshot" ? HeadshotLine() : StateLine(s);
            var bytes = Encoding.UTF8.GetBytes(body);
            ctx.Response.ContentType = "text/plain";
            ctx.Response.ContentLength64 = bytes.Length;
            ctx.Response.OutputStream.Write(bytes, 0, bytes.Length);
        }
        catch { }
        finally { ctx.Response.Close(); }
    }
});

// deterministic perfect-throw (headshot) demo at startup: disable drift, headshot (center) + edge (0.1m off)
s.TargetDriftRadiusMeters = 0f;
s.TargetDriftRadiansPerSecond = 0f;
s.SpawnTarget(new Vector3(0f, 0f, -1.5f));
s.TryThrow(new Potato { Position = new Vector3(0f, 1.6f, 0f), Velocity = new Vector3(0f, 0f, -40f) });
s.Update(0.5f, Vector3.Zero, 0f);   // headshot hit (combo 1: 100+150=250) + respawn start
s.Update(0.5f, Vector3.Zero, 0f);   // respawn
s.TryThrow(new Potato { Position = new Vector3(0f, 1.6f, 0f), Velocity = new Vector3(0.1f * 40f / 1.5f, 0f, -40f) });
s.Update(0.5f, Vector3.Zero, 0f);   // edge hit (combo 2: 100+25=125, no bonus) + respawn
s.TargetDriftRadiusMeters = 0.2f;
s.TargetDriftRadiansPerSecond = 1.0f;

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

static string HeadshotLine()
{
    var t = new GameSession
    {
        TargetRespawnDelaySeconds = 0.2f,
        TargetDriftRadiusMeters = 0f,
        TargetBobHeightMeters = 0f,
        TargetDriftRadiansPerSecond = 0f,
        PerfectThrowEnabled = true,
    };
    t.SpawnTarget(new Vector3(0f, 0f, -1.5f));
    // aim from head height (0,1.6,0) at target (0,0,-1.5): direction (0,-1.6,-1.5) * 40/|..|
    t.TryThrow(new Potato { Position = new Vector3(0f, 1.6f, 0f), Velocity = new Vector3(0f, -29.19f, -27.36f) });
    t.Update(0.5f, Vector3.Zero, 0f);
    t.Update(0.5f, Vector3.Zero, 0f);   // headshot hit (combo 1: 100+150=250)
    // edge: same aim but 0.1m off-center at the target distance
    t.TryThrow(new Potato { Position = new Vector3(0f, 1.6f, 0f), Velocity = new Vector3(1.82f, -29.15f, -27.33f) });
    t.Update(0.5f, Vector3.Zero, 0f);
    t.Update(0.5f, Vector3.Zero, 0f);   // edge hit (combo 2: 100+25=125, no bonus)
    return $"Score={t.Score};Combo={t.Combo};Hits={t.Hits};Misses={t.Misses};HeadshotBonus={t.Score - 225} (no-bonus baseline 225)";
}