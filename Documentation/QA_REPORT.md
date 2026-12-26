# Alpha QA | 0.1.0-alpha

The working project stayed in place. Unity 6000.7.1f1 ran against a local isolated copy at Builds/Phase02Check. Windows x64 build support was available. Logs live under the repository Logs directory. Test output, builds and Library files are intentionally ignored.

## Automated checks

| Log | Scope | Result |
|---|---|---|
| ProfileBaseB13 and ProfileAlphaB | Standard 7843 after warmup | Passed. See [measurements](PERFORMANCE_REPORT.md) |
| StartupAlphaB | Project checks, state, movement course, firing, range, reload, survival, diagnostics, paused reload, retro | Passed, 12 render target combinations and 12 captures |
| WorldAlphaB | 100 small, 50 Standard and 10 stress plans. Repeatability, topology, validation, tier isolation and traversal | Passed, zero fallback plans. Seed 99 with deliberately invalid dimensions rejected as required. Recovery seed 182 worked. 25 further regenerations with unique active root and grounded spawn |
| CreatureAlphaB | Commitment, memory, feeding, flight, occlusion, predator capture and search, retreat and territory | Passed |
| SandboxAlphaB | Four species weapon traces, warning and movement memory | Passed. Guard observed, warned, prepared and reduced player health to 64. Search retained prior location after player moved |
| EvolutionAlphaB | Acquisition, costs, limits, effects, ability collision, cooldown, carry and order invariance | Passed including all 128 ownership masks |
| EcosystemAlphaB | Five lab experiments, 25, 50 and 100 actors, capacity guard | Passed. 1,800 accelerated baseline seconds and four 180-second treatments. See [ecology](ECOSYSTEM_DESIGN.md) for the predator loss |
| CampaignAlphaA | Accelerated timing, active ability, milestones, backup, validation, death and completion | Passed on all three seeds |
| BuildBothAlphaB | 3-scene player and 9-scene development player | Both succeeded. 213 and 253 warnings respectively, zero build errors. Warnings include Unity inference shader variants, arithmetic and component analysis |
| release13 | Unmodified packaged player with -batchmode and Direct3D 12 | Expedition menu ready logged. No logged game exception. The test process was stopped after smoke verification |

A recurring UnityEditor.Search.SearchDatabase index exception appeared at Editor startup. Batch tests clear the Editor pause and perform their own assertions. The exception is still visible in the logs. A direct desktop interaction attempt was denied by Computer Use. No hands-on standalone interaction is certified by a menu log.

## Reproduction

1. Use an isolated copy with matching Assets, Packages and ProjectSettings and writeable Logs. From the repository root open Unity and use Pestilentia > Alpha > Windows player or Windows development. No scene installation or package changes required.
2. For batch tests invoke Unity.exe -batchmode -projectPath <copy> -logFile <absolute-log> -executeMethod Pestilentia.Tests.StartupChecks.Run. Replace Startup with World, Creature, Sandbox, Ecosystem, Evolution, Campaign, Profile or Landmark. Do not set -quit for Play Mode tests. Add -fullJourney for real-time sequences and -soak for 36,000 ecosystem steps. Run one process at a time per project.
3. For both standard builds use -quit -executeMethod Pestilentia.Editor.AlphaBuild.Both. Run Tools/PackageAlpha.ps1 with an unused destination after the player build. Include the entire resulting directory. The packaged player and developer builds have separate scene lists. Avoid using development overrides on an ordinary save.
4. Optional automated standalone check uses -quit -executeMethod Pestilentia.Tests.ProbeBuild.Run. Run the separate Builds/Probe/PESTILENTIA.exe in batch mode once and then again with -resumeProbe. Use only disposable QA data. This configuration targets the separate Pestilentia QA company and writes its own settings and slot.

## Artifact integrity

The 77 WAVs have unique PCM payloads totaling 293.65 seconds. Mono 22,050 Hz 16-bit PCM, valid sizes and nonzero peaks below full scale. This confirms data integrity, not final mixing. The Windows ZIP contains 249 entries verified against their unpacked files, 67,725,436 bytes. SHA-256 78E687F8C5C99842FED9533055F809A5E794384E568D916182A91BE016652ADF. No debug backups, loose PDBs, editor source, logs, credentials or personal saves were selected for the package.

## Remaining manual gates

Use a clean Windows profile. Test the entire menu with the mouse including replay and quit, run the [three routes](CAMPAIGN_DESIGN.md) without fixtures, test ordinary combat and avoidance, assess natural sample availability and record real durations. Check alt-tab while firing, in the journal and at a final station. Persist every setting across a restart, verify prior checkpoint selection, test recovery on copied data, inspect all HUD and menu combinations at 16:9, 16:10, 4:3 and ultrawide, listen for masking and clipping, then run a sustained gameplay profile on intended hardware. No hardware budget or clean-install acceptance has been signed off.

## Real-time campaign run

CampaignAlphaB exited 0. Both adapted journeys used sample pickups, field scans, analysis, actual integration costs and eligible decisions. The high-adaptation run activated Echo and verified cooldown. The human route used no permanent integration. All three routes restored an expended round, health, supplies, clock, residents, death and carcass state and inspected a physical station. The human route also died before reloading and verified that the clock held during pause. The file tests rejected missing, broken, invalid-version and non-finite data and a simulated locked staging file while keeping primary and previous checkpoint access.

| Seed | Outcome | Assimilation | Intro s | Start to summary s | Save ms | Reload to control ms |
|---:|---|---:|---:|---:|---:|---:|
| 7843 | Exodus | 0 | 66.99 | 96.85 | 39.86 | 2799.4 |
| -885 | Symbiosis | 65 | 1.31 | 30.89 | 47.57 | 2551.5 |
| 34917 | Liminal | 27 | 1.31 | 30.90 | 46.06 | 2540.7 |

Elapsed times are scripted wall times. The motor traverses link paths in tight loops. Sampling and research use direct interfaces, the shot spends ammo with a test callback, and the harness can position a scan ray or take a specimen directly. No debug ending bypass. This validates event and eligibility logic without proving ordinary combat difficulty, food availability on foot, investigation time or user comprehension. The separate Sandbox run tests weapon traces against bodies. The intro, late shots of all conclusions and return to menu were checked. Camera captures exclude immediate-mode overlays.

## Windows restart probe

The standard release was built before the separate test-only probe was compiled. The probe uses the same three scenes, non-development player flags, a batch-only scripting define and a different company namespace. No probe hooks are included in the player ZIP. The first two executions exited 0. Logs probeA-new and probeA-resume.

The harness invoked Play, advanced the opening, injected Space, verified seven landmarks, living clock and absence of a debug panel, used W and left mouse input, applied 17 damage through the survival API, saved and selected Breach and Rupture. It returned to one menu listener and quit. The second process loaded through Continue, verified the spent round, health and position and returned to the menu. It seeded preferences directly and verified that FOV 81 and Low detail survived restart and applied to the player. The menu buttons and settings sliders were not driven. The game reported 77 imported clips. The D3D12 shutdown diagnostic is in the performance report. Batch frame buffers were black when read before requesting an explicit render. These first captures are not accepted as visual evidence.

WorldSettled13 also passed the earlier world, traversal and regeneration assertions with four player frames between replacements and a single surviving root including inactive objects. See [performance](PERFORMANCE_REPORT.md).

## Twenty additional campaign layouts

Landmark13 exited 0. Every seed entered from MainMenu, reconstructed seven station colliders with working reach and line checks, registered a single audio listener and world root, walked all primary paths with the human motor, tested branches from their entrances and reached the lower fissure. This test uses simulated movement and returns before the ordinary opening checkpoint. No failed seed. Generation 119.4–229.7 ms, mean 151.22 ms, sampled allocations 722,494,440–737,184,145 bytes.

Seeds in order were −2147483648, 2147483647, 0, −16262, −12331, −8400, −4469, −538, 3393, 7324, 11255, 15186, 19117, 23048, 26979, 30910, 34841, 38772, 42703 and 46634. The separate 25-world cycle used seed −780 + 571 × i with i from 0 through 24.

## Repeat capture and milestone

ProbeBuild13B, probeB-new and probeB-resume exited 0. The probe now explicitly renders the main camera into the retro target before readback. All five 640 × 360 captures passed a contrast check and were visually inspected. Logs/Phase13 contains Menu, Survey, Warden, Breach and Rupture PNGs, plus the campaign and species captures. The weapon silhouettes and central sightline are visible. No GUI overlay or rendered desktop interaction is implied. World creation in the two runs took 207.6 and 185.7 ms. The graphics teardown warning recurred in both. Investigate before wider release.

The Unity project and its existing changes remain in the working tree. The release player uses the same gameplay source as the isolated project. Probe and cleanup harness changes after the player build are test-only. Assets were checked against the copy and no generated Unity cache or build output should be staged. Review AGENTS.md, the Phase 12 scene, Resources, scripts, tests and all matching metadata under Assets/_Pestilentia, Documentation and Tools together for a future 0.1.0-alpha milestone commit. No commit, upload or automatic publication.

## Phase 14 | Isolated verification

Unity 6000.7.1f1 ran against Builds/Phase02Check. Editor checks use test-campaign, Windows probes use Pestilentia QA. The existing Alpha player and personal saves are outside this test path. Preserve logs P14* locally.

| Run | Result |
|---|---|
| P14BCampaignChecks | All three accelerated journeys passed. EXODUS 7843 in 7.27 s, SYMBIOSIS -885 in 7.13 s and LIMINAL 34917 in 7.10 s to summary. Includes pause, rack interaction, three pairs, ammo checks, backup, invalid format and duplicate rejection, restoration and conclusions. These are scripted timings. |
| P14BEvolutionChecks | 2,048 passive combinations, integration, old powers, snare, strike windup and damage, lunge collision, Guard resistance and expiry passed. |
| P14BWorldChecks | Passed 100 small, 50 standard and 10 stress logical seeds using signed 32-bit j × 73856093 − 15. Physical walks 7843, 182, -885, 34917, then 7843. Completed 25 regenerations using i × 571 − 780 for i from 0 to 24. Intentional invalid seed 99 configuration rejected. |
| P14BProfileChecks | Passed 240 measured frames. See [performance](PERFORMANCE_REPORT.md). |
| P14StartupChecks | Passed movement, range, survival, bootstrap, pause reload and 12 retro target combinations. |
| P14CreatureChecks, P14EcosystemChecks, P14SandboxChecks | Passed on the earlier Phase 14 revision. Baseline, removal, scarcity, disturbance and pressure matched at 180 simulated seconds. Stress included 100 residents. |

The world suite logged 33 sites including repeat traversal. Basin 14, clusters 6, corridor 5, wall 4, broken 2, pockets 1 and veins 1. It checked convex trigger membership at each cell centre and exclusion beyond the bounds, plus safe unmodified routes. This does not measure every perimeter or overlap in combat.

The first landmark fixture waited for scaled time while the rack paused play. Seed -2147483648 reached generation but the test timed out at 240 seconds. The revised runner waits for the choice and confirms before walking. An existing Unity Search startup ArgumentOutOfRangeException recurred. No claim of a clean Editor log.

The first hidden nonbatch probe failed movement at 1280 × 720 after the intro. UI captures of the rack and HUD were black. The two subsequent 1280 batch processes passed movement, fire, switching, exchange, save and restart on 7843. See [handoff](PHASE_14.md) for final build checks. No human playthrough, live listening session or comprehensive menu click-through was performed.

### Retry and Windows verification

P14BLandmarkChecks passed all 20 starts with a confirmed pair, full main-path walks and exit tests. Seeds were -2147483648, 2147483647, 0, -16262, -12331, -8400, -4469, -538, 3393, 7324, 11255, 15186, 19117, 23048, 26979, 30910, 34841, 38772, 42703 and 46634.

P14verify-1280-new, P14verify-1280-resume, P14verify-1920-new and P14verify-1920-resume exited successfully at requested 1280 × 720 and 1920 × 1080 in Unity batch mode. Each new run checked duplicate admission at 1, 12 and 64 calls, distant rejection, zero creature gain and four active attack voices. Each restart checked the settings, saved position, health and spent round. These probes used real Unity inputs injected in the QA build. They did not verify the desktop composition. The first separate rack camera capture revealed clipped firearms. Preview sizing was revised after these runs.

### Final revision

P14CProbeBuild and P14CAlphaBuild succeeded. P14CEvolutionChecks passed. P14CCampaignChecks passed EXODUS 7843, SYMBIOSIS -885 and LIMINAL 34917 in 7.33, 7.19 and 7.17 seconds of accelerated journey time. Four final batch runs on seed 7843 passed after the armoury fit changes. Log timestamps show approximately 16 and 8 seconds for P14final-1280-new and resume, then 16 and 9 seconds for P14final-1920-new and resume. Both captured the revised armoury, field and hazards offscreen. The final ordinary player payload was verified by file hashes after copying. It does not include the test launcher.

A second hidden nonbatch Windows QA attempt with Direct3D 11, 1280 × 720 and seed 7843 reached the rack but again failed the movement assertion after approximately 78 seconds. Its MenuUI, RackUI and FieldUI images had identical black contents. P14dx11-1280-new records the failure. The controller requires focus during normal play. Focus loss is a possible explanation and has not been established as the cause. Retest in a foreground interactive session before promotion. This limitation applies to review of the composited interface and mouse controls. No failed black screenshot is presented as evidence of appearance.
