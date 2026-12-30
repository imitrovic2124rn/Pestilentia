# Performance record

## Phase 18 | Unity 6000.7.1f1

Twenty generated expeditions averaged 295.96 ms, range 220–500.9 ms, in the isolated Editor. Stress fixture measurements follow. The fixture raises the population cap for the test. All actors were on reduced fidelity. These figures do not predict frame rates in nearby mixed combat.

| Residents | Editor frame ms | Simulation tick ms | Motor average ms | Allocated MiB |
|---|---|---|---|---|
| 25 | 4.011 | 0.278 | 0.134 | 794 |
| 50 | 4.632 | 0.641 | 0.320 | 796 |
| 100 | 6.868 | 1.986 | 1.073 | 801 |

The first accelerated campaign pass reported saves of 10.25–13.18 ms and 2.51–2.77 seconds to input after reload. Measurements include editor overhead. Separate projectile cost and a human-paced session remain open.

## Phase 18 | Managed measurements only

The final isolated .NET 10 run took 3,091.4 ms for 2,053 plans including layout, logical validation, JSON round trips and test assertions. After warmup, 5,000 route constructions with validation took 44.13 ms. 100,000 tracked selections took 14.48 ms. The same early QA payload reserialized with System.Text.Json grew from 24,293 to 24,951 characters after expanding the ledger and assigning a variant. Unity save sizes will differ.

The projectile pool caps at 12 and uses a reusable hit buffer. These limits are implementation facts. See the later engine measurements above. Earlier measurements belong to prior versions.

## Phase 17 | Editor and optics

Unity 6000.7.1f1, i7-13620H and RTX 4060 Laptop GPU. FieldChecks sampled Standard 7843, Balanced, 22 residents, 321 × 531 reported Editor view, 45 warmup frames and 240 samples before the optics exercise. Compare the prior P16J run below to P17G in [the ledger](Phase17/Runs.txt). These are separate runs and the same seed now generates a different world.

| Counter | Beta 1 | Beta 2 |
|---|---:|---:|
| Mean frame ms | 4.712 | 6.515 |
| Main thread ms | 4.572 | 6.463 |
| Generation ms | 236.03 | 264.85 |
| AI ms | 0.044 | 0.071 |
| Ecology tick ms | 0.454 | 0.534 |
| Draw calls | 352 | 418 |
| Environment triangles | 336,234 | 304,078 |
| Mesh bytes | 82,976,262 | 75,936,762 |
| Texture bytes | 83,752,768 | 83,752,768 |
| GC bytes per frame | 10,145 | 10,183 |

At 1280 × 720 output, three warmup renders and twelve measured Camera.Render, grade and synchronous readback iterations per setting averaged 5.267 ms at 360p, 5.141 at 540p and 5.661 at 720p. The last includes four times the internal pixels of 360p. These figures include readback overhead. They cannot establish GPU-only cost or interactive frame rates. Investigate additional draw calls and frame time on lower-tier hardware. The depth chart has no dedicated runtime render target. Its standalone CPU cost and long-session allocation behavior were not isolated.

## Phase 16 | Same-seed comparison

FieldChecks, Unity 6000.7.1f1 Editor, i7-13620H, RTX 4060 Laptop, 16,008 MB RAM. Standard 7843, Balanced, spawn camera, 22 residents, 321 × 531 reported game view. Each sample covers 240 frames after 45 warmup frames, before the separate 640 × 360 comparison renders. Logs P16WideFieldChecks and P16JFieldChecks.

| Measure | Alpha 3 | Beta 1 |
|---|---:|---:|
| Mean frame ms | 5.050 | 4.712 |
| Main thread ms | 4.785 | 4.572 |
| Actor ms | 0.046 | 0.044 |
| Ecology tick ms | 0.457 | 0.454 |
| Generation ms | 150.66 | 236.03 |
| Draw calls | 322 | 352 |
| Mesh bytes | 45,913,082 | 82,976,262 |
| Texture bytes | 82,605,392 | 83,752,768 |
| GC allocated bytes per frame | 10,153 | 10,145 |
| Active objects | 455 | 456 |

Generation increased 57% and mesh memory 81%. Before the high-colony revision the F pass and G pass both reported 82,544,102 mesh bytes. Discarding the static trim CPU copy yielded no measured Editor reduction. Small timing differences are within plausible run variation. No claim of faster play. The beta snapshot reported 336,234 environment triangles, four enabled lights including one with shadows, 45 dust particles and 22 loaded render textures across the Editor. No corresponding baseline counters for those values. GPU timing, shadow-only cost, isolated route construction and player-only render texture memory were unavailable in this run. Profile full-screen gameplay on lower-tier GPUs before promotion.

## Phase 15 | Isolated Editor sample

Unity 6000.7.1f1, i7-13620H, RTX 4060 Laptop GPU, 16,008 MB system RAM. ProfileChecks regenerated Standard 7843 in the same isolated project and sampled 240 frames after a 45-frame warmup. The Editor reported 321 × 531. The actor list includes retained carcasses. These single runs do not establish a frame-rate improvement or an on-device performance target.

| Metric | Before | Phase 15 |
|---|---:|---:|
| Resident records | 16 | 22 |
| Active objects | 349 | 455 |
| Frame, ms | 5.058 | 4.987 |
| Resident update, ms | 0.036 | 0.046 |
| Ecology tick, ms | 0.351 | 0.478 |
| World generation, ms | 128.14 | 174.48 |
| Draw calls | 302 | 322 |
| GC bytes per frame | 10,181 | 11,338 |
| Mesh bytes | 45,628,378 | 45,913,082 |
| Texture bytes | 82,523,296 | 82,605,888 |

The expanded population costs more to generate and simulate. Keep shared meshes and per-renderer overrides. Investigate allocation sources before additional density increases.

### Mixed species stress

For seed 34917 the fast lab ran 120 editor updates per group, timing the final 100 after warmup. Reproduction and combat were disabled for this stress fixture. Reduced actors receive less frequent perception updates. The allocation column covers the whole Editor.

| Living | Reduced | Frame ms | Tick ms | Editor MiB |
|---:|---:|---:|---:|---:|
|25|23|5.043|0.344|762|
|50|46|5.904|0.783|765|
|100|94|8.758|2.317|770|

[Simulation observations](Phase15/Ecology.txt) include the ordinary web under both presets. Check repeated gallery use with a graphics memory profiler, a long campaign and lower-end hardware before setting a release budget.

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
