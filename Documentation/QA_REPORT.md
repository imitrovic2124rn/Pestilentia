# PESTILENTIA QA

## Phase 18 | Unity follow-up, 29–30 December 2026

Unity Hub 4.0.4 was installed through WindowsApps. Signing into Hub made the Editor available. All tests used Builds/Phase02Check, editor test slots and Pestilentia QA. The standard three-scene Windows candidate built with zero errors, 160 ConvGeneric warnings and 50 Hidden/Sentis shader warnings from com.unity.ai.inference. Verified 209 local files by hash, three scenes, the version string and absence of QA entry points. The release executable was not run against the player's personal save.

- [Twenty full worlds](Phase18/Worlds.txt) passed generated-world, station, rack and occlusion checks in 75 s. Spindlemaw appeared in 17, Ripperback in 17, Siphon Wraith in 13 and Brood Sentinel in 16. WorldChecks passed another 160 logical plans plus physical traversal and regeneration.
- Accelerated campaigns C and D passed all three endings on 7843, −885 and 34917, including the Beta 1 compatibility fixture. These scripted runs use the controller, station rays, scanner, trait integrations, checkpoint files and ending interactions. They do not establish human completion time.
- The first resident run found insufficient ceiling clearance. Full-body placement checks fixed that failure. Two subsequent fixtures assumed space for another hound or an open route beside a wanderer. The test now uses the existing pack and checks sealed migration before trying a connected habitat. Run F passed all 13 species, wall interception, unobstructed thorn contact, anatomy, finite carrion and duplicate death checks.
- Creature, Evolution and Ecosystem passed. Ecology exercised five 180-second controlled trials and separate population stress runs. [Timings](PERFORMANCE_REPORT.md).
- Settings D timed out without an active player loop. E passed 15 render targets and 12 captures in 18 s using a temporary isolated Editor runner for the existing RenderChecks.
- Standalone C and E failed the first manual save attempt. The earlier global projectile guard could block saving during distant fights. F checked local trajectories and allowed up to five seconds for a safe save. The precise earlier cause was not recorded. The separate Windows QA player passed new game and restart with position, ammunition, HP, 720p, audio limits, movement, survival, firing and scanner handoff.
- Layout E returned early images and F timed out waiting for the splash flag. G recorded usable [settings screens](PHASE_18.md#instruments) at 1024 × 640. Its 1280 × 720 files were identical and excluded. The requested 1920 × 1080 window stayed at 1280 × 720, and both 1440-high windows were limited to 1086. G reported partial coverage (exit 2). H began at 1024 × 640 and captured all nine 1920 × 1080 combinations plus nine at 1024 × 640. The 1280 × 720 resize and both 1440-high sizes remained unavailable (exit 2).
- Campaign run F stalled on the −885 reload during concurrent testing and reached the 420 s timeout. Separate run G passed all three endings, the full 67 s opening on 7843 and the skip on the next two starts. Scripted times to summary were 99.39 s for EXODUS (7843), 30.96 s for SYMBIOSIS (−885) and 30.96 s for LIMINAL (34917). Beta 1 and Beta 2 QA checkpoints restored in Unity. The earlier stall remains unexplained.
- Open human checks include unaided paths A–D, sustained mixed combat, physical controls and long-session stability. UnityEditor.Search indexing exceptions occurred during Editor startup. They were absent from the successful QA player checks.

## Phase 18 | Initial managed validation, 29 December 2026

[Handoff](PHASE_18.md) · [Seed ledger](Phase18/Seeds.csv). Tested in Builds/Phase02Check using a copied Pestilentia QA slot. The live player slot was untouched.

- Unity 6000.7.1f1 returned 198 before project startup on all four attempts. Approximate log durations were ProbeBuild 7.3 s, ResidentChecks 5.1 s, CampaignChecks 2.2 s and ExpeditionChecks 2.3 s. No valid Editor license was found. No full worlds ran until license recovery.
- The bundled Roslyn compiler used the isolated Unity reference lists. Runtime, Editor, standard Windows symbols and QA symbols compiled separately. StandaloneProbe was present only in the QA player comparison. This was a C# compilation without Unity import, native execution or player packaging. An early compile exposed misplaced nursery logic in restoration, corrected before retest. An older isolated ArchiveChecks depended on GalleryLens. The final compile used the current project source set.
- The managed harness in Builds/Phase02Check/Check18/Verify.cs exercised actual compiled topology, spatial layout, placement, GenerationValidator.Plan, RoutePlan, Journey, settings geometry and checkpoint validation. It supplied Standard profile values directly. It used System.Text.Json for field round trips. A missing Unity scripting reference was resolved from the installed managed modules.
- Seeds −1024 through 1023 plus 7843, −885, 34917 and both signed 32-bit limits passed. 2,053 plans, 256 distinct codes, two orders per seed, no retries, duplicate route report hashes matched. Human eligibility, synthetic adapted eligibility, LIMINAL eligibility and one-time resolution passed. This tests rules separately from physical progression.
- Each species had at least one candidate room per seed by cover, anchors, space and depth. CSV room columns count candidates before collision, nursery and competition checks. They do not represent live spawns. Thirteen fauna definitions, fourteen relation slots per definition, three thirteen-diet profiles and tissue, fear and recognition tables passed structural checks.
- Tested 1280×720, 1920×1080, 2560×1440, 3440×1440 and 1024×640 with three preset mappings and 101 handle positions each. Panel bounds, equal button geometry and centerlines passed. Visual inspection and actual settings interaction remain open.
- The original validation plan included RenderChecks via the visual fixture, Resident, Creature, Ecosystem, World, Evolution, Campaign with -fullJourney, Expedition and both QA player modes. Manually complete technology, research and adapted shelf approaches, then compare a fresh random route. Record pressure and supplies before tuning.

## Beta 2 warning cleanup

Creature.Init supplies Mind, Motor and Colony at runtime. All three references are explicitly nonserialized. The camera-centered sky no longer sets Renderer.allowOcclusionWhenDynamic. Unity 6000.7.1f1 recompiled the game assembly in the isolated project. No UAC1001 or CS0618 diagnostics appeared in the three P17Clean logs.

Standard seed 7843 passed FieldChecks (83 s, including startup) and CreatureChecks (23 s). The crash-site capture retained the sky bands and planet. The existing UnityEditor.Search indexing exception recurred. The incremental Windows build (44 s) reported zero warnings and zero errors. Package shader warnings may return on a cold build. Verified 209 local player files against the rebuild. No standalone playthrough was repeated for this cleanup.

## Phase 17 | Local Beta 2

Used the isolated Builds/Phase02Check copy with separate test-campaign and Pestilentia QA slots. [Attempt ledger](Phase17/Runs.txt) includes approximate log lifetimes, seeds, selected counters, outcomes and failures. [Visual review and implementation](PHASE_17.md).

- G WorldChecks passed 100 small, 50 standard and 10 stress logical cases, each profile using unchecked signed 32-bit j × 73856093 − 15 from j = 0. Forced recovery searches 0–29 with one attempt. The invalid profile on 99 intentionally failed. Recovered on 182. The motor traversed 7843, 182, −885, 34917 and replayed 7843, including shelf and optional route checks. Rebuilds used i × 571 − 780 for i = 0…24. E and H ExpeditionChecks each passed 20 fresh random seeds. See LANDMARK lines for individual values.
- G FieldChecks tested 360p, 540p and 720p at 16:9, 16:10 and 3440 × 1440. It checked old settings migration, target reuse and point filtering. See [performance report](PERFORMANCE_REPORT.md).
- G Resident, Creature, Ecosystem, Evolution and Sandbox passed, including nine moving species, weapon handoffs, combat and 1,024 trait combinations. Ecosystem runs used −885, 34917 and 137 for 180 simulated seconds each at Balanced and Development Fast.
- H CampaignChecks exercised the opening, repeated chart toggles, blocked input, a wrong and correct receiver choice, scanner contacts, all gates, a shelf detour, human and adapted routes, early reload and a second late reload on 7843. Scripted elapsed journey counters were 9.83 s on 7843, 7.37 s on −885 and 7.37 s on 34917. The harness directly drives movement in loops, accelerates sequences and injects interactions. These timings cannot estimate ordinary completion length.
- A local Beta 1 QA checkpoint was copied to the isolated root as legacy17.sav. The fixture added the retired trait, contribution, cooldown and slot in memory. It verified removal and restoration on generation 2 including original position, ammunition and HP. The optional fixture is local and is excluded from project assets. File rotation for the new .beta1 backup suffix was reviewed in code only.
- Windows QA used 7843 and separate fresh and resumed processes, approximately 30 and 8 seconds. Both passed at 720p, including scanner input, held fire, checkpoint restoration and menu cleanup. The QA script grants the scanner after checkpoint creation. The normal build reported 137,596,272 bytes, 214 warnings and zero errors. Hashes matched all 209 copied build files. Verified level0 through level2, version metadata and absence of test types including ChartPlate. The ordinary binary was inspected statically to protect live saves.

**Failures and open checks.** B initially failed compilation due to a passage name collision. C CreatureChecks on 7843 saw a Rift Hound during the isolated search assertion. Paused bystanders were still visible, so that fixture moves them away for the two-actor test and restores them afterward. D CampaignChecks retained a seven-station count for 7843. The expanded campaign requires twelve. Subsequent suites passed. Unity SearchDatabase startup exceptions and shader and serialization warnings remain visible. No human playthrough, subjective control or readability sign-off, extended hardware soak, or measured 90–150 minute campaign. The side-survey bonus and all combinations of gate and optional branch placement lack exhaustive testing.

## Phase 16 | Local beta

All Unity runs used Builds/Phase02Check. Test-campaign and Pestilentia QA storage were isolated from ordinary expedition saves. The [attempt ledger](Phase16/Runs.txt) gives approximate process durations from log creation to last write and selected output. The first compilation found a duplicate Ready name. The scanner property became ScannerReady. The repeated UnityEditor.Search indexing exception also occurred on the earlier baseline. The J Windows build reported 137,566,016 bytes, 214 warnings and zero errors. Warnings include Sentis shader variants. Warnings remain open for review.

| Exercise | Evidence |
|---|---|
| Generation | WorldChecks passed 100 small, 50 standard and 10 stress plans. For each profile use signed 32-bit j × 73856093 − 15 starting at j = 0. Forced fallback searches s = 0 through 29 until recovery. Seed 99 deliberately failed with zero widths. Recovery 182, standard −885, stress 34917, replay 7843 and 25 rebuilds i × 571 − 780 for i = 0…24 passed. One settled root. |
| Random campaigns | F ExpeditionChecks passed all 20 fresh seeds with physical rack and scene checks. See LANDMARK entries. This run preceded the final aerial food and trim memory changes. |
| Combat and residents | F CreatureChecks and SandboxChecks passed. K ResidentChecks verified all nine species using scripted lateral movement, same-species crowd competition, a blocking wall, grace, decay, transfer prevention, repeated observation, high colony access, a real hazard, remains, preview disposal and all three firearm handoffs. |
| Evolution | J EvolutionChecks passed 2,048 trait combinations, V input, five partial reversals, gun visibility and ammo restoration, reload exclusion, a paused draw, death cleanup, respawn, scene replacement, research and abilities. |
| Ecology | J EcosystemChecks passed six 180-second simulations on −885, 34917 and 137 in Balanced and Development Fast. Seed 34917 had zero fed scavenger samples on both profiles. Some species disappeared on the fast profile. This warrants longer balance review. |
| Story | J CampaignChecks passed three scripted journeys, including ending sequences, on 7843, −885 and 34917. K repeated those journeys and confirmed that a generation 1 snapshot is rejected with the Alpha terrain message while the valid slot remains readable. Times are accelerated automation, never human completion estimates. |
| Windows | J QA player ran 7843 for about 17 seconds, then restarted and resumed for about 8 seconds. The probe exercised menu, intro skip, settings, pair selection, weapon input, movement, health, attack voice budget, checkpoint, rack exchange and scanner. It granted the kit after saving to test the equipment independently of story progression. Held fire spent no ammo through stow. The second process restored position, health and the spent round. Both returned to menu with one listener. |
| Ordinary player | Copied 209 build files excluding the backup directory, checked each hash, levels 0–2 and 0.4.0-beta.1 in globalgamemanagers. Assembly-CSharp contains LivingStone, FieldResearch and EvolutionRig and excludes StandaloneProbe, GalleryLens, ResidentChecks and FieldChecks. The separate QA player was executed. The ordinary player was inspected statically to preserve real save storage. |

**Visual review.** Inspected actual Unity comparison frames, five regional appearances, draw, operational and stow poses and the standalone VF-4 render. See [Phase 16](PHASE_16.md). No hands-on playthrough. Human preference for tracking and comfort, real mouse and keyboard timing, HUD scaling, every hazard category, free exploration of multiple seeds, prolonged ecosystem stability, visual clipping and both unaided endings remain unverified. No GPU timing or full-screen certification.

## Phase 15 | Isolated Windows verification

Used Builds/Phase02Check with separate test-campaign, preview and Pestilentia QA storage. Earlier entries are historical. [Phase handoff](PHASE_15.md) links the captures. The [run ledger](Phase15/Runs.txt) records attempts, approximate log durations and failure information. [Ecology](Phase15/Ecology.txt) lists starting and ending species counts in enum order from Skitter to Pale Wanderer. The final build reported 137,022,864 bytes, three scenes, 215 warnings and zero errors. Warnings include Sentis compute shaders, the existing HollowPulse power expression on Direct3D 11 and 12, and Unity serialization diagnostics for runtime Creature references. The ordinary player data contains 0.3.0-alpha and level0 through level2. Its Assembly-CSharp contains the resident and archive code and excludes StandaloneProbe, GalleryLens and ResidentChecks.

The editor indexed the project with intermittent SearchDatabase exceptions, including before changes. Its stack originated in UnityEditor.Search rather than a game script.

| Coverage | Observed outcome |
|---|---|
| ExpeditionChecks | Twenty fresh starts on the standard campaign graph. Signed seed, 7 stations, one world, one listener, one physical unselected model, all 3 pairs, rack depth flag and front/back pixel comparison. [Per-world counts and positions](Phase15/Expeditions.txt). |
| WorldChecks | Deterministic plans from signed 32-bit j × 73856093 − 15 for j starting at 0, 100 small, 50 standard, 10 stress. Traversal exercises relief cells, alternate routes, regeneration and intentional invalid seed-99 profile rejection with recovery. |
| ResidentChecks, seed 7843 | Nine definitions and habitat placement. Scan discovery, input capture and closure, 18 previews with mesh ownership and actor counts checked. Roof, telegraph, descent hit and return. Dormant Bloom, local and remote Hound reports, Pale route, Bloodweaver depletion. Rejected damage, plate break, bounded injury, recovery, three individual weapon rays, one death and disabled colliders. |
| CreatureChecks, SandboxChecks | Acoustic flight, feeding, predator capture and search, territory escalation, flight, deterministic regeneration, four clear weapon traces and five staged encounters in existing rooms 6, 7, 5, 2 and 6. Pale route from 6 to 5. |
| EcosystemChecks | Four-species 7843 control at 600 simulated seconds and four 180-second interventions. Expanded −885, 34917 and 137 each for 180 seconds under fast and balanced profiles. All nine regional accounting identities, food bounds and technical population caps checked. Stress on 34917. |
| CampaignChecks | 7843 → Exodus, −885 → Symbiosis, 34917 → Liminal. Scripted summary intervals 7.05, 7.18, 7.19 seconds using time acceleration and controlled advancement. Save took 12.71, 20.14 and 11.56 ms. Tested earlier version rejection, duplicate equipment, backup, corruption and restore of seed, wear, discoveries, body and stock counts. |
| EvolutionChecks and StartupChecks | 2,048 trait combinations, biological combat, survival, bootstrap, development shortcuts, paused reload, 12 render target combinations and 12 camera captures. |
| Windows QA player | Three scenes with separate test instrumentation. New expedition 7843 and resume from another process. Menu, intro skip, settings, movement, firing, damage, carried slots, locked third weapon, exchange, save and resume. 77 imported clips, duplicate suppression and 4-voice attack limit. |
| Visual inspection | Unity portraits before and after, preview highlights, posed Bloom, arranged group, physical rack front/back, offscreen archive and 640 × 360 player camera captures. The fixture populated archive research to test presentation. |

### Failures encountered and retested

The inspection lens survived one frame until deferred destruction. A floor-only test rejected a roof perch. A legacy identity test could compare one animal to itself. A second Skitter intercepted the sandbox test shot, so the fixture now finds an unobstructed line and asserts the correct recipient. The sandbox obstruction also had to be deactivated before same-frame regeneration. The four-counter clear left stale values in five new census columns. All were corrected and retested. An initial six-run sample produced no scavenging. With the finite starting pocket, feeding was observed on two of three seeds under both profiles. Non-survival remains possible.

### Open gates

The simulation, camera captures and synthetic input are automated. Full human campaigns, long-session balance, 360-degree capsule inspection on foot, low-resolution hit readability, interaction comfort, audio listening and comparison across display systems remain unverified. A complete pellet spread against overlapping moving targets, exhaustive preview GPU lifetime tests and a complete migration from older saves are outside the evidence. Do not promote this candidate based on automated checks alone.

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
