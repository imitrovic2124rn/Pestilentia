# Performance record | 0.1.0-alpha

Unity 6000.7.1f1 Windows batch Play Mode. Intel Core i7-13620H, RTX 4060 Laptop GPU, 16008 MB system RAM. The 321 × 531 Editor viewport is an unusually small portrait target. Do not extrapolate to native 1080p. ProfileChecks regenerates Standard 7843 at rest, waits 45 frames and samples 240 frames with 16 residents. This fixture enters Procedural_World directly and excludes campaign-only audio and panels. Logs ProfileBaseB13 and ProfileAlphaB. The first benchmark attempt used a missing API and the next stalled on an Editor pause. The paired results both use the corrected harness.

| Metric | Before | After |
|---|---:|---:|
| Average frame, ms | 18.144 | 12.755 |
| FPS from average frame | 55.1 | 78.4 |
| Main Thread counter, ms | 19.005 | 14.636 |
| Draw calls | 554 | 295 |
| GC allocated per frame, bytes | 10375 | 10327 |
| Managed memory counter, bytes | 54053576 | 50743118 |
| Texture memory, bytes | 80269471 | 80269471 |
| Mesh memory, bytes | 39975362 | 39975362 |
| Active objects | 349 | 349 |
| Population tick rolling estimate, ms | 0.203 | 0.151 |
| Ecological tick estimate, ms | 0.580 | 0.600 |
| First generation, ms | 542.8 | 597.5 |
| Warm generation, ms | 239.19 | 259.71 |

The camera caps layer 10 rendering beyond at least 64 m and three inverse fog densities, rounded upward. The cutoff clears when fog processing is off. Physics, AI and population accounting continue. Local motor requests avoid rebuilding equivalent single-point paths. The runs show 46.8% fewer draw calls and lower average frame time, alongside slower generation and a slightly longer ecology tick. A single pair cannot isolate causality or variance. No claimed improvement for generation. No usable render thread, GPU frame or standalone timing series. The mean frame counter includes different timing boundaries from the ProfilerRecorder main thread counter. Editor allocations include tooling.

Warm generation after changes recorded topology 0.03 ms, layout 0.01 ms, geometry 65.01 ms, content including placement 71.06 ms, validation and spawn 27.68 ms, dressing 46.33 ms and ecology 41.50 ms. These are partial stage measurements. Navigation uses link paths and physics probes without a separate navmesh bake. Development F1 > PERFORMANCE exports a text snapshot to persistentDataPath. Population timing includes resident work. The motor timer measures movement and collision and does not isolate path planning.

Resource ownership includes generated-world mesh lists, cached species meshes per population, released render targets, disposable cinematic sets, camera-scoped audio pools, listener removal and scoped profiling recorders. Check repeated regeneration and menu transitions alongside QA_REPORT. A short regeneration run does not establish leak-free endurance.

## Population scaling

EcosystemAlphaB used the stress layout, 20 warmup frames, then 100 single steps per target with reproduction and combat disabled. Recorded Editor frame time includes presentation. These populations exceed the ordinary campaign.

| Living | Reduced | Editor frame ms | Tick ms | Movement EMA ms | Allocated MiB |
|---:|---:|---:|---:|---:|---:|
| 25 | 22 | 9.664 | 0.607 | 0.301 | 738 |
| 50 | 47 | 19.286 | 2.028 | 1.086 | 740 |
| 100 | 97 | 19.576 | 5.457 | 3.281 | 743 |

The 100-resident run also exercised the configured technical cap. Movement and collision remain the largest measured component among those separately timed at 100. No 200-resident target was attempted.

## Campaign checkpoints

The full timeline journeys measured 39.86, 47.57 and 46.06 ms to capture, validate and write. Reload to restored input took 2799.4, 2551.5 and 2540.7 ms including wake-up time, scene transition and harness scheduling. The first case also contains pause verification. File operations are synchronous and can produce a visible hitch. Profile a long-history save on slower storage before changing persistence threading.

## Regeneration and lifetime

WorldAlphaB showed allocated memory rising from 955,516,813 to 1,806,988,001 bytes across rapid replacement. That test sampled immediately after Generate from Editor callbacks without advancing a specified number of player frames. The revised WorldChecks runner queues player updates and waits four frames after each replacement, then counts both active and inactive world roots. It does not force garbage collection or unload unused assets.

WorldSettled13 repeated the 25 seeds starting at −780 with stride 571 and profiles cycling small, Standard and stress. All passed. Total Unity allocation spanned 716,449,522–778,287,301 bytes, starting at 724,660,799 and ending at 718,059,251. Managed heap samples ranged from 41,775,104 to 104,497,152 bytes. Exactly one root survived each wait. Mesh counts varied from 119 to 231, ending at 119. Mean generation 193.65 ms, min 72.85 and max 435.64 ms across mixed profiles. The earlier growth did not reproduce at this cadence. Deferred destruction is consistent with the difference. It is not proof of its sole cause. Avoid looping generation without letting frames finish.

Windows batch probe shutdown reported a D3D12 unreleased evictable resource of 3,932,160 bytes in both processes. No sustained increase has been tied to that message. Investigate with a graphics debugger in a foreground build before certifying memory stability.

## Phase 14 | 0.2.0-alpha

Logs P14BProfileChecks and P14ProfileChecks. Same machine, Standard 7843, 321 × 531 batch Editor, 16 residents, 45 warm-up frames and 240 measured frames. The earlier Phase 14 iteration averaged 6.168 ms. The table compares the previous Alpha record with the second Phase 14 run.

| Metric | Alpha 1 | Phase 14 |
|---|---:|---:|
| Mean frame, ms | 12.755 | 5.979 |
| Main thread, ms | 14.636 | 5.236 |
| Draw calls | 295 | 302 |
| Managed allocation per frame, bytes | 10327 | 10152 |
| Managed memory, bytes | 50743118 | 44969984 |
| Texture memory, bytes | 80269471 | 82523296 |
| Mesh memory, bytes | 39975362 | 45628378 |
| Active objects | 349 | 349 |
| Population tick estimate, ms | 0.151 | 0.049 |
| Ecology tick estimate, ms | 0.600 | 0.392 |
| First generation, ms | 597.5 | 306.4 |
| Warm generation, ms | 259.71 | 140.13 |

The fixture measured seven additional draws and roughly 5.4 MiB more mesh memory. It excludes the armoury preview, campaign director and panels. The measurements span separate sessions with variable system load. They do not establish a speedup in the Windows player. Hardware audio, full-resolution GPU time, long-duration memory growth and particle counts over a campaign remain unmeasured. Existing decoration and particle presets are unchanged.

P14EcosystemChecks exercised 25, 50 and 100 residents on stress seed 34917. Editor frames averaged 4.628, 6.818 and 7.890 ms. Tick estimates were 0.318, 0.862 and 2.510 ms respectively. These are earlier Phase 14 results before guard and the last placement adjustments.
