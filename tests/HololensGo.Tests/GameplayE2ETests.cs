using System;
using System.Numerics;
using HololensGo.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HololensGo.Tests;

/// <summary>
/// End-to-end gameplay tests that sequence real throws/hits/misses/respawns on the
/// actual GameSession (the same logic the UWP app runs). Complements the single-rule
/// unit tests in GameSessionTests/PotatoTests.
/// </summary>
[TestClass]
public class GameplayE2ETests
{
    private static readonly Vector3 Zero = Vector3.Zero;

    // ── helpers ──────────────────────────────────────────────────────────────

    /// <summary>Advances the simulation by `seconds`, stepping below the 0.25s frame clamp.</summary>
    private static void Advance(GameSession s, float seconds)
    {
        int steps = Math.Max(1, (int)Math.Ceiling(seconds / 0.2f));
        for (int i = 0; i < steps; i++)
        {
            s.Update(Math.Min(0.2f, seconds - i * 0.2f), Zero, 0f);
        }
    }

    private static GameSession MakeRampedSession(bool ramp)
    {
        return new GameSession
        {
            TargetRespawnDelaySeconds = 0.2f,
            TargetDriftRadiusMeters = 0f,   // no drift during combo building (reliable hits)
            TargetBobHeightMeters = 0f,
            TargetDriftRadiansPerSecond = 1.0f,
            DifficultyRampMaxMultiplier = ramp ? 1.6f : 1f, // control disables the ramp
        };
    }

    /// <summary>Builds `hits` consecutive hits with direct throws (radius 0 → reliable).</summary>
    private static void BuildCombo(GameSession s, int hits)
    {
        for (int i = 0; i < hits; i++)
        {
            s.SpawnTarget(new Vector3(0f, 0f, -0.1f));
            s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -2f) });
            s.Update(0.6f, Zero, 0f); // throw + register hit + start respawn
            s.Update(0.3f, Zero, 0f); // respawn
        }
        s.Update(0.5f, Zero, 0f); // ensure visible for measurement
    }

    /// <summary>Time-averaged drift speed (path length / seconds) over ~6s — phase-independent.</summary>
    private static float MeasureSpeed(GameSession s, float seconds)
    {
        s.TargetDriftRadiusMeters = 0.2f;
        s.TargetBobHeightMeters = 0f;
        s.TargetDriftRadiansPerSecond = 1.0f;
        Assert.IsTrue(s.TargetVisible, "target must be visible to measure drift");
        float prevX = s.TargetPosition.X, prevY = s.TargetPosition.Y, prevZ = s.TargetPosition.Z;
        double path = 0;
        int steps = (int)(seconds / 0.05f);
        for (int i = 0; i < steps; i++)
        {
            s.Update(0.05f, Zero, 0f);
            var p = s.TargetPosition;
            path += Math.Sqrt((p.X - prevX) * (p.X - prevX) + (p.Y - prevY) * (p.Y - prevY) + (p.Z - prevZ) * (p.Z - prevZ));
            prevX = p.X; prevY = p.Y; prevZ = p.Z;
        }
        return (float)(path / seconds);
    }

    /// <summary>
    /// Peak drift speed over a window (the elliptical path's peak is radius * angular
    /// speed), used so the ramped/base ratio is the multiplier itself.
    /// </summary>
    private static float MeasureMaxSpeed(GameSession s, float seconds)
    {
        s.TargetDriftRadiusMeters = 0.2f;
        s.TargetBobHeightMeters = 0f;
        s.TargetDriftRadiansPerSecond = 1.0f;
        for (int i = 0; i < 25; i++) s.Update(0.02f, Zero, 0f); // settle past the spawn placement jump

        float prevX = s.TargetPosition.X, prevY = s.TargetPosition.Y, prevZ = s.TargetPosition.Z;
        float max = 0f;
        int steps = (int)(seconds / 0.01f);
        for (int i = 0; i < steps; i++)
        {
            s.Update(0.01f, Zero, 0f);
            var p = s.TargetPosition;
            float d = MathF.Sqrt((p.X - prevX) * (p.X - prevX) + (p.Y - prevY) * (p.Y - prevY) + (p.Z - prevZ) * (p.Z - prevZ));
            max = Math.Max(max, d / 0.01f);
            prevX = p.X; prevY = p.Y; prevZ = p.Z;
        }
        return max;
    }

    /// <summary>
    /// Drift-speed ratio between a ramped and a base session measured from a common
    /// phase (both targets respawned) over a long window, so the elliptical path's
    /// phase offset cancels and the ratio is the multiplier itself.
    /// </summary>
    private static float MeasureMultiplier(GameSession ramp, GameSession control)
    {
        ramp.SpawnTarget(new Vector3(0f, 0f, -0.1f));
        control.SpawnTarget(new Vector3(0f, 0f, -0.1f));
        return MeasureMaxSpeed(ramp, 10f) / MeasureMaxSpeed(control, 10f);
    }

    private static void HitOnce(GameSession s)
    {
        s.SpawnTarget(new Vector3(0f, 0f, -0.1f));
        s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -2f) });
        s.Update(0.5f, Zero, 0f); // hit
        s.Update(0.5f, Zero, 0f); // respawn
    }

    private static void MissOnce(GameSession s)
    {
        // A potato thrown far out of range (> 20 m) is removed as a miss on the next step.
        s.TryThrow(new Potato { Position = new Vector3(30f, 0f, 0f), Velocity = Zero });
        s.Update(0.1f, Zero, 0f);
    }

    // ── budget ───────────────────────────────────────────────────────────────

    [TestMethod]
    public void E2E_RapidThrowEnforcesBudgetThenFreesAfterExpiry()
    {
        var s = new GameSession();
        for (int i = 0; i < 12; i++)
        {
            s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -1f) });
        }

        Assert.AreEqual(10, s.Potatoes.Count, "budget should cap at 10 active potatoes");
        Assert.IsFalse(s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -1f) }));

        Advance(s, 6f); // let active potatoes expire (lifetime 5s)
        Assert.AreEqual(0, s.Potatoes.Count, "budget should free after expiry");
        Assert.IsTrue(s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -1f) }), "budget reusable after expiry");
    }

    // ── combo escalation + respawn + miss reset ───────────────────────────────

    [TestMethod]
    public void E2E_ComboEscalationRespawnThenMissResetStreak()
    {
        var s = new GameSession();
        BuildCombo(s, 3);

        Assert.AreEqual(3, s.Hits);
        Assert.AreEqual(3, s.Combo);
        Assert.AreEqual(3, s.BestCombo);
        // combo1 +100, combo2 +125, combo3 +150
        Assert.AreEqual(375, s.Score);

        MissOnce(s);
        Assert.AreEqual(1, s.Misses);
        Assert.AreEqual(0, s.Combo, "a miss resets the combo streak");
        Assert.AreEqual(375, s.Score, "score is not reduced by a miss");
        Assert.AreEqual(3, s.BestCombo, "best combo is retained after a miss");
    }

    // ── bounce then hit (geometry forces a floor bounce before the target) ────

    [TestMethod]
    public void E2E_BouncingPotatoHitsFloorLevelTarget()
    {
        var s = new GameSession { BounceRestitution = 0.05f, GroundFriction = 0.95f };
        s.SpawnTarget(new Vector3(0f, 0f, -1.5f));
        // Drop from above with strong forward speed; low restitution settles it to the floor and it slides to the target.
        s.TryThrow(new Potato { Position = new Vector3(0f, 1f, 0f), Velocity = new Vector3(0f, -6f, -8f) });
        Advance(s, 3f);

        Assert.AreEqual(1, s.Hits, "a bouncing potato should hit the floor-level target");
        Assert.AreEqual(100, s.Score);
        Assert.AreEqual(0, s.Potatoes.Count, "the potato is consumed on hit");
    }

    // ── hitting a target that is currently drifting (aimed at live position) ──

    [TestMethod]
    public void E2E_HitsDriftingTargetAtItsLivePosition()
    {
        var s = new GameSession { TargetDriftRadiusMeters = 0.2f, TargetBobHeightMeters = 0f, TargetDriftRadiansPerSecond = 1.0f };
        s.SpawnTarget(new Vector3(0f, 0f, -1f));
        s.Update(0.2f, Zero, 0f); // let it drift to a live position

        Vector3 live = s.TargetPosition;
        Assert.IsTrue((live - new Vector3(0f, 0f, -1f)).Length() > 0.01f, "target should have moved");

        s.TryThrow(new Potato { Position = Zero, Velocity = (live - Zero) * 40f });
        var result = s.Update(0.1f, Zero, 0f);

        Assert.IsTrue(result.TargetHit, "a fast throw aimed at the live position should hit the drifting target");
        Assert.AreEqual(1, s.Hits);
    }

    // ── determinism / frame-partition independence at the gameplay level ──────

    [TestMethod]
    public void E2E_GameplayIsDeterministicAcrossFramePartitions()
    {
        // Same 4-hit gameplay driven with big frames vs many small substeps.
        var single = new GameSession { TargetRespawnDelaySeconds = 0.2f };
        var small = new GameSession { TargetRespawnDelaySeconds = 0.2f };

        BuildCombo(single, 4);

        for (int i = 0; i < 4; i++)
        {
            small.SpawnTarget(new Vector3(0f, 0f, -0.1f));
            small.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -2f) });
            small.Update(GameSession.SimulationStepSeconds * 3, Zero, 0f);
            small.Update(GameSession.SimulationStepSeconds * 20, Zero, 0f);
        }

        Assert.AreEqual(single.Score, small.Score);
        Assert.AreEqual(single.Hits, small.Hits);
        Assert.AreEqual(single.Combo, small.Combo);
        Assert.AreEqual(550, small.Score, "4 hits = 100+125+150+175");
    }

    // ── long mixed hit/miss stress with exact expected score ──────────────────

    [TestMethod]
    public void E2E_LongMixedStressMatchesExactScoreAndStaysFinite()
    {
        var s = new GameSession { TargetRespawnDelaySeconds = 0.2f };
        int expectedScore = 0, expectedCombo = 0, expectedHits = 0, expectedMisses = 0, expectedBest = 0;

        for (int i = 0; i < 120; i++)
        {
            if (i % 4 == 0)
            {
                MissOnce(s);
                expectedMisses++;
                expectedCombo = 0;
            }
            else
            {
                HitOnce(s);
                expectedHits++;
                expectedCombo++;
                expectedBest = Math.Max(expectedBest, expectedCombo);
                int bonus = Math.Min(expectedCombo - 1, 8);
                expectedScore += 100 + bonus * 25;
            }

            Assert.AreEqual(expectedScore, s.Score, $"score diverged at step {i}");
            Assert.AreEqual(expectedHits, s.Hits, $"hits diverged at step {i}");
            Assert.AreEqual(expectedMisses, s.Misses, $"misses diverged at step {i}");
            Assert.AreEqual(expectedCombo, s.Combo, $"combo diverged at step {i}");
            Assert.AreEqual(expectedBest, s.BestCombo, $"best combo diverged at step {i}");
            foreach (var p in s.Potatoes)
            {
                Assert.IsFalse(float.IsNaN(p.Position.X) || float.IsNaN(p.Position.Y) || float.IsNaN(p.Position.Z), "NaN position in stress");
            }
        }

        Assert.IsTrue(s.ElapsedSeconds > 0f, "session should have advanced time");
    }

    // ── combo-scaled difficulty ramp (differential vs a no-ramp control) ──────

    [TestMethod]
    public void E2E_Ramp_DoesNotChangeBelowStartCombo()
    {
        var ramp = MakeRampedSession(true);
        var control = MakeRampedSession(false);
        BuildCombo(ramp, 2);   // combo 2 < start 3
        BuildCombo(control, 2);

        float a = MeasureSpeed(ramp, 6f);
        float b = MeasureSpeed(control, 6f);
        Assert.IsTrue(Math.Abs(a / b - 1.0) < 0.06, $"below start combo drift should be base (ramp={a:F2}, control={b:F2})");
    }

    [TestMethod]
    public void E2E_Ramp_StartComboIsBaseAndFullComboIsMax()
    {
        // Combo == DifficultyRampStartCombo must be base speed; combo ==
        // DifficultyRampFullCombo must be exactly the max multiplier. The old
        // (Combo - Start + 1) / Full formula was off by one bin and only reached
        // the cap after FullCombo, so this pins both boundaries.
        foreach (int combo in new[] { 3, 4, 8 })
        {
            var ramp = MakeRampedSession(true);
            var control = MakeRampedSession(false);
            BuildCombo(ramp, combo);
            BuildCombo(control, combo);

            float ratio = MeasureMultiplier(ramp, control);
            float expected = combo >= 8 ? 1.6f : combo <= 3 ? 1.0f : 1f + 0.6f * (combo - 3) / 5f;
            Assert.AreEqual(expected, ratio, 0.05, $"combo {combo} multiplier should be {expected:F2} (got {ratio:F3}, rampCombo={ramp.Combo}, ctlCombo={control.Combo})");
        }
    }

    [TestMethod]
    public void E2E_Ramp_CapsAtMaxMultiplier()
    {
        var ramp12 = MakeRampedSession(true);
        var ctl12 = MakeRampedSession(false);
        BuildCombo(ramp12, 12);
        BuildCombo(ctl12, 12);
        float a12 = MeasureSpeed(ramp12, 6f);
                float b12 = MeasureSpeed(ctl12, 6f);
                Assert.AreEqual(12, ramp12.Combo);
                Assert.AreEqual(12, ctl12.Combo);
                Assert.IsTrue(a12 / b12 > 1.4 && a12 / b12 < 1.8, $"combo 12 should be ramped toward the ~1.6x cap (ratio={a12 / b12:F3})");

                // combo 20 is also capped -> equals combo 12, not growing.
                var ramp20 = MakeRampedSession(true);
                BuildCombo(ramp20, 20);
                Assert.AreEqual(20, ramp20.Combo);
                float a20 = MeasureSpeed(ramp20, 6f);
                Assert.IsTrue(Math.Abs(a20 / a12 - 1.0) < 0.08, $"combo 20 should equal capped combo 12 (a20/a12={a20 / a12:F3})");
    }

    [TestMethod]
    public void E2E_Ramp_ResetsBaseOnReset()
    {
        var ramp = MakeRampedSession(true);
        var control = MakeRampedSession(false);
        BuildCombo(ramp, 8);
        BuildCombo(control, 8);
        float ramped = MeasureSpeed(ramp, 6f);
        float baseCtl = MeasureSpeed(control, 6f);
        Assert.IsTrue(ramped > baseCtl * 1.2, "ramped session should be faster before reset");

        ramp.Reset();
        ramp.SpawnTarget(new Vector3(0f, 0f, -0.1f)); // Reset hides the target; respawn before measuring
        float afterReset = MeasureSpeed(ramp, 6f);
        Assert.IsTrue(Math.Abs(afterReset / baseCtl - 1.0) < 0.06, "after Reset the ramp should be back to base");
    }

    [TestMethod]
    public void E2E_ComboRewardScalesThenCapsAt8()
    {
        int Sum(int n)
        {
            int total = 0;
            for (int i = 1; i <= n; i++) total += 100 + Math.Min(i - 1, 8) * 25;
            return total;
        }
        var s10 = new GameSession { TargetRespawnDelaySeconds = 0.2f };
        BuildCombo(s10, 10);
        var s11 = new GameSession { TargetRespawnDelaySeconds = 0.2f };
        BuildCombo(s11, 11);
        Assert.AreEqual(10, s10.Hits);
        Assert.AreEqual(11, s11.Hits);
        Assert.AreEqual(Sum(10), s10.Score, "score should follow the scaled formula through combo 10");
        Assert.AreEqual(Sum(11), s11.Score, "score should follow the scaled formula through combo 11");
        Assert.AreEqual(300, s11.Score - s10.Score, "the 11th hit should be capped at 300 (bonus 8)");
        Assert.AreEqual(300, 100 + Math.Min(11 - 1, 8) * 25, "combo 11 marginal is capped at 300");
    }

    [TestMethod]
    public void E2E_AutoplayDriverAccumulatesHitsAndScore()
    {
        // Simulates the app's autoplay driver (Main.cs DoAutoThrow): throw toward the live
        // target on a fixed interval, budget-limited; assert hits/score increase over time.
        var s = new GameSession
        {
            TargetRespawnDelaySeconds = 0.2f,
            TargetDriftRadiusMeters = 0.2f,
            TargetBobHeightMeters = 0f,
            TargetDriftRadiansPerSecond = 1.0f,
        };
        s.SpawnTarget(new Vector3(0f, 0f, -1.5f));
        Advance(s, 0.5f); // let the target become visible/drifted before the autoplay starts
        const float ThrowInterval = 0.4f;
        const float SpeedDivisor = 0.15f;
        const float MaxSpeed = 50f;
        float nextThrow = 0f;
        int throws = 0;
        int half = (int)(10f / 0.05f);
        int total = (int)(20f / 0.05f);
        int hitsMid = 0, scoreMid = 0;
        for (int i = 0; i < total; i++)
        {
            if (s.ElapsedSeconds >= nextThrow && s.Potatoes.Count < GameSession.MaxActivePotatoes && s.TargetVisible)
            {
                Vector3 origin = new Vector3(0f, 1.6f, 0f); // head height (mirrors app headPose origin)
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
            s.Update(0.05f, Zero, 0f);
            if (i == half) { hitsMid = s.Hits; scoreMid = s.Score; }
        }
        Assert.IsTrue(throws > 0, "autoplay should have thrown");
        Assert.IsTrue(s.Hits > hitsMid, $"autoplay hits should increase over time ({hitsMid}->{s.Hits})");
        Assert.IsTrue(s.Score > scoreMid, $"autoplay score should increase over time ({scoreMid}->{s.Score})");
        Assert.IsTrue(s.Hits > 0 && s.Score > 0, "autoplay should score");
        Assert.IsTrue(float.IsFinite(s.Score) && float.IsFinite(s.Hits), "score/hits should be finite");
    }

    [TestMethod]
    public void E2E_PerfectThrowHeadshotBonus()
    {
        // Opt-in perfect-throw (headshot) bonus: a center hit (closest approach < PerfectThrowRadiusMeters)
        // scores +PerfectThrowBonusPoints; an edge hit (within target radius but outside the perfect radius) does not.
        var s = new GameSession
        {
            TargetRespawnDelaySeconds = 0.5f,
            PerfectThrowEnabled = true,
            PerfectThrowRadiusMeters = 0.05f,
            PerfectThrowBonusPoints = 150,
        };
        s.SpawnTarget(new Vector3(0f, 0f, -1.5f));
        Advance(s, 0.1f);
        // center hit -> combo 1: 100 + 150 headshot = 250
        s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -40f) });
        s.Update(0.5f, Zero, 0f);
        Assert.AreEqual(250, s.Score, $"center hit should be a headshot (100+150=250), got {s.Score}");
        // respawn, then edge hit (aimed 0.1m off-center at the target distance: within 0.15 target radius, outside 0.05 perfect) -> combo 2: 100+25=125, no bonus
        Advance(s, 0.5f);
        int beforeEdge = s.Score;
        s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0.1f * 40f / 1.5f, 0f, -40f) });
        s.Update(0.5f, Zero, 0f);
        Assert.AreEqual(beforeEdge + 125, s.Score, $"edge hit should be normal (no headshot bonus), got {s.Score} (expected {beforeEdge + 125})");
    }

    // ── perfect throw: closest approach over the whole flight ────────────────

    [TestMethod]
    public void E2E_PerfectThrowUsesClosestApproachAcrossFlight()
    {
        // Slow, floor-level throw into a centered target: the first touch is at the near
        // edge, but the trajectory passes through the centre. The bonus must use that
        // closest approach, not the collision substep (the old code scored a plain 100).
        var s = new GameSession
        {
            TargetRespawnDelaySeconds = 0.2f,
            PerfectThrowEnabled = true,
            PerfectThrowRadiusMeters = 0.05f,
            PerfectThrowBonusPoints = 150,
            TargetDriftRadiusMeters = 0f,
            TargetBobHeightMeters = 0f,
            TargetDriftRadiansPerSecond = 0f,
            GroundFriction = 1f,
            BounceRestitution = 0f,
        };
        s.SpawnTarget(new Vector3(0f, 0f, -1.5f));
        s.TryThrow(new Potato { Position = Vector3.Zero, Velocity = new Vector3(0f, 0f, -2f) });

        Advance(s, 2f);

        Assert.AreEqual(1, s.Hits, "slow throw should hit the centered target");
        Assert.AreEqual(250, s.Score, $"slow throw should get the headshot bonus (closest approach through target), got {s.Score}");
        Assert.IsTrue(s.Potatoes.Count == 0, "the potato is consumed on hit");
    }

    // ── target phase continuity across combo-multiplier changes ──────────────

    [TestMethod]
    public void E2E_TargetPhaseContinuousWhenComboMultiplierChanges()
    {
        // A miss resets the combo and therefore the drift multiplier. The target must
        // continue from its current phase instead of being re-phased from the accumulated
        // motion time (which teleported it in the old implementation).
        var s = new GameSession
        {
            TargetRespawnDelaySeconds = 0.2f,
            TargetDriftRadiusMeters = 0f, // build the combo without drift (reliable direct throws)
            TargetBobHeightMeters = 0f,
            TargetDriftRadiansPerSecond = 1.0f,
        };
        BuildCombo(s, 8); // combo 8 -> max multiplier
        s.TargetDriftRadiusMeters = 0.5f;
        Advance(s, 2f); // accumulate phase at the max multiplier

        Vector3 before = s.TargetPosition;
        MissOnce(s); // resets combo to 0 in this update; multiplier drops to 1
        Vector3 afterMiss = s.TargetPosition;

        // One substep of motion at the new (slower) multiplier must not teleport the target.
        float maxStepDelta = 0.5f * 1.0f * 0.05f * 1.6f + 0.05f; // radius-based bound plus slack
        Assert.IsTrue(Vector3.Distance(before, afterMiss) < maxStepDelta,
            $"target teleported when the combo multiplier changed (delta={Vector3.Distance(before, afterMiss):F3}, bound={maxStepDelta:F3})");
    }

    // ── /state snapshot consistency under concurrent updates ─────────────────

    [TestMethod]
    public void E2E_SnapshotIsAtomicUnderConcurrentUpdates()
    {
        var s = new GameSession
        {
            TargetRespawnDelaySeconds = 0.2f,
            PerfectThrowEnabled = false,
        };
        s.SpawnTarget(new Vector3(0f, 0f, -0.1f));

        var errors = new System.Collections.Concurrent.ConcurrentBag<string>();
        var started = new ManualResetEventSlim(false);
        var finished = new ManualResetEventSlim(false);

        Thread snapper = new Thread(() =>
        {
            started.Wait();
            int n = 0;
            while (true)
            {
                GameStateSnapshot snap = s.CreateSnapshot();
                // Every hit adds at least 100 points, so Score >= 100*Hits; a snapshot that
                // mixes a pre-hit Score with a post-hit Hits would violate this.
                if (snap.Score < snap.Hits * 100)
                    errors.Add($"mixed snapshot: Score={snap.Score} Hits={snap.Hits}");
                if (snap.Combo > snap.Hits)
                    errors.Add($"inconsistent combo: Combo={snap.Combo} Hits={snap.Hits}");
                if (snap.BestCombo > snap.Hits)
                    errors.Add($"inconsistent best: BestCombo={snap.BestCombo} Hits={snap.Hits}");
                if (Interlocked.Increment(ref n) > 300000 || finished.IsSet)
                {
                    break;
                }
            }
        });
        snapper.Start();
        started.Set();

        var random = new Random(1234);
        for (int i = 0; i < 400; i++)
        {
            if (random.Next(2) == 0)
            {
                s.SpawnTarget(new Vector3(0f, 0f, -0.1f));
                s.TryThrow(new Potato { Position = Zero, Velocity = new Vector3(0f, 0f, -2f) });
                s.Update(0.6f, Zero, 0f);
                s.Update(0.3f, Zero, 0f);
            }
            else
            {
                s.TryThrow(new Potato { Position = new Vector3(30f, 0f, 0f), Velocity = Zero });
                s.Update(0.1f, Zero, 0f);
            }
            Thread.Sleep(1);
        }
        finished.Set();
        snapper.Join();

        Assert.AreEqual(0, errors.Count, string.Join("; ", errors));
    }

    [TestMethod]
    public void E2E_PerfectThrowFastBouncedSegmentClosestApproach()
    {
        // A 20 m/s throw from z=0.4 arcs down, bounces off the floor, and rebounds
        // through a centered target at (0, 0.5, -2). The closest approach is inside
        // the perfect-throw radius at an interior point of a post-bounce substep, so
        // an endpoint-only continuation misses it (score 100) while the segment-based
        // continuation scores 250.
        var s = new GameSession
        {
            TargetRespawnDelaySeconds = 0.2f,
            PerfectThrowEnabled = true,
            PerfectThrowRadiusMeters = 0.05f,
            PerfectThrowBonusPoints = 150,
            TargetDriftRadiusMeters = 0f,
            TargetBobHeightMeters = 0f,
            TargetDriftRadiansPerSecond = 0f,
            GroundFriction = 0.72f,
            BounceRestitution = 0.45f,
        };
        s.SpawnTarget(new Vector3(0f, 0.5f, -2f));
        s.TryThrow(new Potato { Position = new Vector3(0f, 0f, 0.4f), Velocity = new Vector3(0f, -10f, -20f) });

        Advance(s, 3f);

        Assert.AreEqual(1, s.Hits, "fast bounced throw should hit the centered target");
        Assert.AreEqual(250, s.Score, $"fast bounced throw should get the headshot bonus (segment closest approach), got {s.Score}");
    }
}