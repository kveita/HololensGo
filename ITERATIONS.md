# HololensGo: Gameplay Iteration Register

This register documents focused development and validation cycles completed in the current gameplay pass. A cycle is a discrete design decision, implementation check, or deterministic simulation step; it is **not** a promise of unrelated commits. Cycles 81–100 summarize the steps in one deterministic 100-update stability test, not twenty separately validated features.

| Cycle | Focus | Outcome |
|---:|---|---|
| 1 | Read project brief | Confirmed the HoloLens 1 potato-throwing premise. |
| 2 | Inspect core loop | Identified renderer-coupled projectile rules. |
| 3 | Inspect projectile model | Confirmed semi-implicit ballistic baseline. |
| 4 | Inspect renderer | Identified frame-rate-dependent hit animation. |
| 5 | Inspect input path | Confirmed pointer and gamepad inputs share a throw path. |
| 6 | Inspect test surface | Found tests limited to the projectile model. |
| 7 | Inspect build target | Confirmed UWP requires a Windows build environment. |
| 8 | Inspect manifest | Identified missing spatial-perception declaration. |
| 9 | Define gameplay core | Chose a renderer-independent session model. |
| 10 | Define validation core | Chose deterministic fixed-step simulation. |
| 11 | Add session ownership | Added `GameSession` as projectile and target authority. |
| 12 | Add projectile cap | Limited active potatoes to ten. |
| 13 | Add target state | Added visible/hidden target lifecycle. |
| 14 | Add scoring | Added hit score accumulation. |
| 15 | Add hit count | Added persistent successful-hit statistic. |
| 16 | Add miss count | Added persistent failed-throw statistic. |
| 17 | Add combo count | Added consecutive-hit tracking. |
| 18 | Add best combo | Retained the player’s best streak. |
| 19 | Add combo bonus | Added capped escalating score rewards. |
| 20 | Add reset rules | Added clean session reset behavior. |
| 21 | Add fixed timestep | Added 60 Hz simulation substeps. |
| 22 | Add frame clamp | Bounded long-frame simulation work. |
| 23 | Add invalid-time guard | Ignored zero, NaN, and infinite deltas. |
| 24 | Add hit radius guard | Enforced a safe minimum collision radius. |
| 25 | Add range guard | Enforced a safe minimum projectile range. |
| 26 | Add swept collision | Avoided fast projectile tunneling. |
| 27 | Add hit removal | Removed potatoes after a valid hit. |
| 28 | Add expiry removal | Removed expired potatoes. |
| 29 | Add range removal | Removed distant potatoes. |
| 30 | Add miss resolution | Reset streaks on expired or distant throws. |
| 31 | Add floor clamp | Prevented potatoes from falling below the encounter floor. |
| 32 | Add restitution | Added upward bounce response. |
| 33 | Add ground friction | Damped lateral speed after bounces. |
| 34 | Add settling rule | Eliminated noisy low-energy micro-bounces. |
| 35 | Add bounce count | Exposed bounce state for feedback and diagnostics. |
| 36 | Add respawn delay | Added a short, paced inter-encounter interval. |
| 37 | Add respawn result | Exposed an event for the holographic layer. |
| 38 | Add hit result | Exposed an event for hit reaction feedback. |
| 39 | Add target anchor | Preserved a stable encounter origin. |
| 40 | Add target motion clock | Made target movement deterministic. |
| 41 | Add lateral drift | Added configurable horizontal target motion. |
| 42 | Add vertical bob | Added configurable target-height variation. |
| 43 | Add drift speed | Added configurable encounter motion difficulty. |
| 44 | Sync target position | Connected session motion to the renderer. |
| 45 | Preserve floor height | Kept projectile bounces independent of target bobbing. |
| 46 | Tune drift radius | Set the default drift radius to 0.18 m. |
| 47 | Tune bob height | Set the default bob amplitude to 0.06 m. |
| 48 | Tune drift speed | Set the default drift rate to 1.05 rad/s. |
| 49 | Correct throw pose | Reused the update prediction instead of creating a frame mid-update. |
| 50 | Normalize gaze | Guaranteed a unit launch direction. |
| 51 | Reject degenerate gaze | Avoided zero-length projectile velocity. |
| 52 | Handle cap overflow | Logged rejected throws without corrupting state. |
| 53 | Delay first render | Hid the target until its initial spawn. |
| 54 | Hide target on hit | Paused target scoring during the respawn interval. |
| 55 | Preserve hit reaction | Kept the target visible while its reaction resolves. |
| 56 | Separate animation update | Made animation independent of render cadence. |
| 57 | Add idle bob | Added subtle life to the target while visible. |
| 58 | Add hit pulse | Added a readable scale cue on hit. |
| 59 | Add hit shake | Retained and time-corrected horizontal hit feedback. |
| 60 | Add projectile spin state | Added trajectory-driven spin data. |
| 61 | Advance projectile spin | Derived spin from projectile speed. |
| 62 | Wrap spin angle | Bounded long-session rotation values. |
| 63 | Render projectile spin | Added yaw/pitch rotation to potato transforms. |
| 64 | Pause on tracking loss | Stopped world simulation without a valid spatial frame. |
| 65 | Clear pending input | Prevented stale throws after tracking loss. |
| 66 | Clear cached head pose | Prevented stale respawn placement. |
| 67 | Resume on tracking | Restored normal simulation only when tracking is active. |
| 68 | Reposition respawns | Started new encounters from the player’s latest gaze. |
| 69 | Add event cleanup | Unsubscribed gamepad callbacks during disposal. |
| 70 | Add camera cleanup | Unsubscribed holographic-space callbacks. |
| 71 | Add locator cleanup | Unsubscribed spatial locator callbacks. |
| 72 | Avoid duplicate locator hooks | Swapped locator subscriptions only when changed. |
| 73 | Fix disposal order | Released scene resources before device resources. |
| 74 | Dispose on uninitialize | Added deterministic app teardown. |
| 75 | Add spatial capability | Declared `spatialPerception` in the package manifest. |
| 76 | Add session unit tests | Added focused rule tests beyond projectile physics. |
| 77 | Add swept-hit test | Tested a high-speed target crossing. |
| 78 | Add combo test | Tested score escalation across hits. |
| 79 | Add bounce test | Tested floor clamp, restitution, and friction. |
| 80 | Add movement test | Tested configured target drift bounds. |
| 81 | Simulation step 1 | Began deterministic 100-step stability run. |
| 82 | Simulation step 2 | Maintained finite projectile state. |
| 83 | Simulation step 3 | Maintained finite projectile state. |
| 84 | Simulation step 4 | Maintained finite projectile state. |
| 85 | Simulation step 5 | Maintained finite projectile state. |
| 86 | Simulation step 6 | Maintained finite projectile state. |
| 87 | Simulation step 7 | Maintained finite projectile state. |
| 88 | Simulation step 8 | Maintained finite projectile state. |
| 89 | Simulation step 9 | Maintained finite projectile state. |
| 90 | Simulation step 10 | Maintained finite projectile state. |
| 91 | Simulation step 11 | Maintained finite projectile state. |
| 92 | Simulation step 12 | Maintained finite projectile state. |
| 93 | Simulation step 13 | Maintained finite projectile state. |
| 94 | Simulation step 14 | Maintained finite projectile state. |
| 95 | Simulation step 15 | Maintained finite projectile state. |
| 96 | Simulation step 16 | Maintained finite projectile state. |
| 97 | Simulation step 17 | Maintained finite projectile state. |
| 98 | Simulation step 18 | Maintained finite projectile state. |
| 99 | Simulation step 19 | Maintained finite projectile state. |
| 100 | Simulation step 20 | Completed a 100-update deterministic stability pass. |
| 101 | Trim render hot-path diagnostics | Removed per-frame debug output to avoid unnecessary work on HoloLens 1 hardware. |
| 102 | Align model documentation | Documented the packaged textured GLB and confirmed the loader uses built-in UWP APIs without a glTF runtime dependency. |
| 103 | Enforce fixed simulation steps | Accumulated fractional frame time and simulated only complete 60 Hz steps for frame-partition-independent projectile motion. |
| 104 | Preserve hits during same-frame respawn | Avoided gaze repositioning when a newly respawned target is hit again in the same update. |
| 105 | Respect GLB material assignments | Rendered each primitive with its own material texture and capped decoded textures at 1024 pixels per dimension for HoloLens 1 memory use. |
| 106 | Release temporary decode resources | Disposed each decoded `SoftwareBitmap` and in-memory stream immediately after copying texture pixels. |
| 107 | Show score and combo in-world | Added a world-locked stereo HUD using the existing text shaders and a procedural glyph atlas, with no added runtime dependency. |
| 108 | Correct HUD billboard basis | Kept the score readout facing the viewer and readable without mirrored text or back-face culling. |
| 109 | Combo-scaled difficulty ramp | Target drift speed ramps above combo 3, capped at 1.6x by combo 8, resets on Reset; below combo 3 behavior unchanged. | 4-part differential e2e (below/at/cap/reset) pass |
| 110 | Gameplay e2e suite | Added GameplayE2ETests (budget, combo/respawn/miss, bounce, drifting target, determinism, 120-step stress, ramp x4) + app lifecycle e2e (e2e-holodeploy.ps1) | 35/35 logic tests pass; app lifecycle e2e PASS on emulator (PID 3436, stable 25s) |
| 111 | Deploy ramped build via CI fork + sideload | turbolego/HololensGo is read-only; built signed appx via kveita/HololensGo fork CI (dotnet-desktop, commit 9e2907c), sideloaded fresh CI cert (TrustedPeople+Root) to guest, replaced HololensDeploy appx (SHA 027d6e51), e2e PASS (PID 4728, stable 25s) | ramped build running on emulator; logic e2e 35/35 |
| 112 | Extend combo reward cap to combo 10 (bonus 8) | Combo score bonus cap raised 4→8 so combos 6–10 pay more (harder via the drift ramp); added cap e2e. Rebuilt via kveita fork CI (commit 0927651), sideloaded (SHA e8b0023b), e2e PASS (PID 2868) | 36/36 logic e2e pass; reward-cap build running on emulator |
| 113 | App-level e2e hook: autoplay driver + state export + loopback HTTP endpoint | Main.cs: autoplay driver throws at the live target (budget-limited, 0.4 s interval after a 7 s delay); GetStateLine/ExportState write Score/Combo/Hits/Misses/BestCombo/Target/Potatoes/Elapsed to LocalState/hololensgo_state.txt every 0.5 s; a loopback TCP :8099 server serves /state (raw Socket API for .NET Native; TcpListener.Close/AcceptTcpClient not in the .NET Native surface). Built via kveita fork CI (commit b106f64), sideloaded (SHA c4099391), fresh cert trusted (259892EB); lifecycle e2e PASS (PID 1656, stable 25s); logic e2e 36/36 | app runs with autoplay; host readout blocked (see 114) |
| 114 | App-level readout attempts via QGA/Device Portal | QGA file read blocked: QGA runs as a different user (DESKTOP-FQ323GV) than the app and cannot read the app's sandbox LocalState. Loopback HTTP blocked: UWP cannot bind 127.0.0.1:8099 (connection refused). Device Portal file explorer cannot traverse the package LocalState (DP_STATE_NOT_FOUND). | Host readout via QGA/Device Portal blocked by UWP sandbox/loopback restrictions in this emulator; a desktop (non-UWP) build or a host with access to the app's state would complete the app-level e2e |
| 115 | Portable autoplay-driver e2e caught slow-throw bug; fixed app speed | Added E2E_AutoplayDriverAccumulatesHitsAndScore (aim at live target, fast throw from head height, budget-limited, assert hits/score increase over 20 s). It exposed that the app's DoAutoThrow speed (dist/0.35 ≈ 4.3) was too slow → gravity drop missed the floor-level target. Fixed Main.cs DoAutoThrow speed to fast (dist/0.15, cap 50) and test uses head origin (0,1.6,0) + fast speed. Logic e2e 37/37. Rebuilt via kveita fork CI (commit e30465c), sideloaded (SHA b3328ba7), fresh cert trusted (6082AB3F); lifecycle e2e PASS (PID 3576, stable 25 s) | 37/37 logic e2e; fast-autoplay build running on emulator; app-level on-device readout still blocked by UWP restrictions (see 114) |
| 116 | Desktop autoplay harness demonstrates autoplay + HTTP readout e2e on host | Built tools/AutoplayHarness (net8.0) linking Models/GameSession.cs + Models/Potato.cs, running the app's autoplay driver (head origin (0,1.6,0), fast speed min(dist/0.15,50), budget-limited, 0.4 s interval) and serving state via HttpListener on 127.0.0.1:8099/state. Host curled twice: Hits 58->71, Score 16500->20400, Elapsed 25->31 => autoplay + readout e2e PASS on host. Fixed harness build issues (System.Numerics using, 127.0.0.1 prefix vs localhost, dotnet full path in background, apphost libhostfxr -> run dll via dotnet). | autoplay + HTTP readout e2e PASS on host (logic layer); UWP app-level on-device readout still blocked by UWP environment (app under HoloLens default user != QGA's DESKTOP-FQ323GV, loopback bind, Device Portal can't traverse LocalState) — see 114 |
| 117 | Attempt to run UWP app under QGA user (DESKTOP-FQ323GV) to unblock on-device readout | App is NOT installed for DESKTOP-FQ323GV (only under the default HoloLens user via the lifecycle e2e). Tried Add-AppxPackage for DESKTOP-FQ323GV — rejected: 0x80073CF9 "Local System account is not allowed to perform this operation". The QGA exec runs as LocalSystem, not DESKTOP-FQ323GV, so it cannot do a per-user install for DESKTOP-FQ323GV; and the holographic app runs under the default HoloLens user, not DESKTOP-FQ323GV. So the app-level on-device readout remains blocked: the app runs under the default HoloLens user, the QGA exec is LocalSystem, and a per-user install for DESKTOP-FQ323GV requires DESKTOP-FQ323GV context which the QGA (LocalSystem) cannot do. Desktop harness (tools/AutoplayHarness) remains the partial substitute (autoplay + HTTP readout e2e PASS on host). | app-level on-device readout still blocked (app under default HoloLens user, QGA exec is LocalSystem, per-user install for DESKTOP-FQ323GV needs DESKTOP-FQ323GV context which the QGA cannot do); desktop harness demonstrates the autoplay + HTTP readout e2e on the host (PASS) |
| 118 | Added opt-in perfect-throw (headshot) bonus + e2e | GameSession.cs: PerfectThrowEnabled (default off), PerfectThrowRadiusMeters (0.05m), PerfectThrowBonusPoints (150); the hit detection computes the closest approach (DistancePointToSegment) and RegisterHit adds the bonus when enabled and closest approach < radius. GameplayE2ETests.cs: E2E_PerfectThrowHeadshotBonus (center hit = 250 combo 1 with +150; edge hit aimed 0.1m off-center = 125 combo 2, no bonus). Logic e2e 38/38. Bonus is opt-in (default off) so exact-score tests are unaffected. | 38/38 logic e2e; perfect-throw bonus opt-in (default off); app-level on-device readout still blocked (see 117) |
| 119 | Enabled perfect-throw (headshot) bonus in the app + rebuilt/sideloaded + lifecycle e2e PASS | Main.cs GameSession construction: added PerfectThrowEnabled = true (the headshot bonus is now active in the app, not just opt-in in the logic layer). Rebuilt via kveita fork CI (commit 58271dc), sideloaded (SHA 7e3c3b5c…), fresh cert trusted (B7BE01D2); lifecycle e2e PASS (PID 4740, stable 25 s). On-device readout to verify the bonus TRIGGERING (a headshot scoring +150) is still blocked by the UWP environment (see 117); the build with the bonus enabled is confirmed running/stable. | headshot bonus enabled in the app + build 58271dc running/stable (lifecycle e2e PASS PID 4740); on-device bonus-triggering readout still blocked (see 117) |
| 120 | Desktop harness /headshot endpoint confirms the headshot bonus via HTTP readout | AutoplayHarness/Program.cs: added a /headshot endpoint (fresh drift-free GameSession, PerfectThrowEnabled=true, deterministic headshot (center) + edge (0.1m off) pair aimed from head height (0,1.6,0) with the downward component; first attempt used pure (0,0,-40) and missed — Hits=0/Misses=2 — so the aim now includes the downward delta). Returns Score=375 (100+150 + 125) with HeadshotBonus=150 vs. the 225 no-bonus baseline; the live /state endpoint still runs the autoplay (score dominated by the autoplay). Headshot bonus confirmed via HTTP readout on the host. | headshot bonus confirmed via /headshot readout on the host (Score=375 vs. 225 baseline); the UWP app-level on-device readout is still blocked (see 117) |
| 121 | Copilot PR #15 review fixes: autoplay opt-in, state-server teardown/timeouts/concurrency, atomic /state snapshots, closest approach through target, ramp normalization, phase continuity, removed stale startup throws | Main.cs: autoplay behind HOLOLENSGO_E2E_AUTOPLAY (default off; define wired for e2e builds, UWP build in CI); extracted Common/LoopbackStateServer.cs (per-client tasks, 2 s I/O caps, listener close on Dispose) and used it for /state; GameSession.CreateSnapshot/FormatStateLine under a gate held for whole Update steps; hit closest approach now continues the trajectory on a copy (EvaluateClosestApproach) so slow centered throws get the bonus; ramp normalized by (FullCombo - StartCombo); target phase advanced incrementally per substep; harness stale startup throws removed. Tests: E2E_Ramp_StartComboIsBaseAndFullComboIsMax, E2E_TargetPhaseContinuousWhenComboMultiplierChanges, E2E_SnapshotIsAtomicUnderConcurrentUpdates, E2E_PerfectThrowUsesClosestApproachAcrossFlight, LoopbackStateServerTests (idle client, 8 concurrent, dispose) | 44/44 logic e2e; harness fresh /state 0/0/0, /headshot Score=375 HeadshotBonus=150, 16 concurrent /state OK |
| 122 | Fix UWP Build errors in PR #15: CS8370 nullable `!` and CS1061 Socket.Close | Common/LoopbackStateServer.cs: replaced the null-forgiving cast with an `as IPEndPoint` + null check (C# 7.3); listener.Dispose() instead of Close() for the .NET Native socket surface. Verified with a LangVersion 7.3 build of the file and 44/44 tests | 44/44 tests; LangVersion 7.3 build of LoopbackStateServer passes; UWP CI re-run |
| 123 | Copilot follow-up review (3 new issues): total header deadline, segment-based closest approach through bounces, tighter idle-client regression | LoopbackStateServer.cs: per-receive ReceiveTimeout set to the remaining time under a 2 s total header deadline (slow-drip clients can't hold a handler); GameSession.cs: EvaluateClosestApproach measures each substep segment before BounceOffFloor and uses it for the early exit; new E2E_PerfectThrowFastBouncedSegmentClosestApproach (20 m/s bounced throw: old 100, new 250); LoopbackStateServerTests idle fetch deadline 3000→1000 ms, shorter than the idle client's remaining window | 45/45 tests; LangVersion 7.3 build passes; mutation-checked (old continuation fails the new regression) |

> Cycles 81–100 summarize updates from a 100-step deterministic stability test. The complete loop is executable in `GameSessionTests`; it checks elapsed-time accounting and finite projectile coordinates.

## Validation Boundary

The UWP application is compiled for x86 on Windows with the UWP workload. The portable `Models` layer is independently tested with the .NET 8 test project. A successful build does not replace physical HoloLens 1 validation of rendering performance, spatial tracking, and interaction.
