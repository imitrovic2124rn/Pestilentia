# PESTILENTIA | Development roadmap

## Phase 18 | Validation pending

Review [campaign branching, field threats and settings](PHASE_18.md). The Windows candidate has passed isolated engine, campaign and restart tests. Finish hands-on pacing, combat and UI review before promotion. Keep Beta 2 available until the candidate passes.

## Phase 17 | Beta 2 playtest

Review [the deeper route](PHASE_17.md), chart, environmental gates, observation alternatives, restored equipment and compatibility branch. Human pacing, physical input, first-run guidance and hardware performance remain open. Stop at this phase.

## Phase 16 | Beta 1 review

Validate tracking, line of sight, equipment recovery, research, organic surfaces, landmarks, grade and ecology across seeds. Review the [acceptance record](PHASE_16.md). Human handling, long-session performance and unaided expeditions remain open. Hold further phases.

## Phase 15 | Creatures, combat and procedural worlds

Prior baseline. Validate fresh and repeatable worlds, the physical rack, habitat-driven exposure, nine resident roles, localized injury, discovery-led inspection, campaign restoration and population bounds. See [Phase 15 evidence](PHASE_15.md). Human review of legibility, ecology balance and the complete expedition remains open.

The phase order and focus are confirmed. Deliverables and acceptance tests below form a proposed plan for review at each phase. Phase 01 is complete. Phase 13 has produced a Windows Alpha candidate. See the acceptance evidence and open gates below. Carry one small playable slice forward through the plan. Keep additional regions and weapon families outside this schedule pending approval.

At each handoff, retain a reproducible fixture, record the environment and results, rerun affected earlier checks and report remaining failures. Use stand-ins to test a phase before its dependencies mature. Replace them with integrated checks as systems arrive.

## Phase 01 - Creative Foundation

**Objective.** Establish creative direction, project baseline and development boundaries.

**Deliver.** Five linked design and planning documents plus root agent guidance.

**Accept when** the baseline matches project files, proposals are labeled, all future systems have owners, all phases have checks and the changes are confined to documentation.

## Phase 02 - Unity Project Architecture

**Objective.** Establish an isolated workspace for future features.

**Deliver.** Approved folder and dependency structure, minimal startup fixture, test entry points and Windows build instructions.

**Accept when** Unity compiles, the fixture enters and exits Play Mode twice without duplicate initialization or errors, a smoke test passes and a Windows build launches. Verify the original sample still opens.

**Implementation record.** The project now includes the _Pestilentia layout, Bootstrap, Test_Chamber and MainMenu ahead of the original SampleScene. The 32 by 52 metre chamber has 78 box colliders. The scene entry, asynchronous loader, simulation state, development panel, input asset, layers, URP fallback, Editor menu and focused checks are implemented. See [project context](PROJECT_CONTEXT.md) for commands.

**Verification record.** Unity 6000.7.1f1 compiled the scripts in an isolated copy. SampleScene opened, the setup command ran repeatedly, validation and simulation checks passed, and Bootstrap loaded the chamber. A batch Play Mode test passed with simulated Input System keys for F1 visibility, F6 camera switching and F5 reload from zero time scale. A 960 x 540 URP capture showed the chamber, lighting and shadows without visible shader errors. The batch Editor also logged an exception in UnityEditor.Search.SearchDatabase during indexing. Two separate batch Play Mode runs passed the startup checks. The Windows x64 player built and ran hidden for 45 seconds before the test stopped it. The installed App UI package warned that it created default settings. Manual Game view mouse, cursor restoration and live readout checks remain open. Investigate the Editor indexing exception if it recurs interactively before signing off Phase 02.

## Phase 03 - Retro Rendering Pipeline

**Objective.** Establish a readable pixelated presentation under the effective Windows URP profile.

**Deliver.** Comparison scene, selected resolution and scaling rules, fog and material samples, capture set and performance baseline.

**Accept when** captures at two agreed output sizes preserve aspect, readable silhouettes and stable pixel edges during pans. Verify a standalone build against editor captures and record frame times.

**Implementation record.** Two cameras in separate scenes now use RetroView. The showcase adds three observation stations, 15 textured materials and four render profiles. The F1 panel exposes live settings. See the visual direction and technical architecture for workflow and resource lifetime.

**Verification record.** Unity 6000.7.1f1 compiled and validated the isolated project. Repeated setup preserved both scenes. Phase 02 startup, simulation checks, F1, F6, paused F5 and transition to the lab passed. Play Mode checked 12 aspect and target combinations, stable target reuse, clean bypass and repeated profile changes. Captures cover all 12 station and profile combinations. Toggling only dithering changed 229,916 of 921,600 output pixels in the default Transfer Lock render. Windows player captures include the F1 overlay at Extreme. The batch Editor still logged its existing SearchDatabase indexing exception.

**Performance sample.** Windows development player, RTX 4060 Laptop GPU, DX12, VSync off, Transfer Lock, 30 warm-up frames and 120 measured frames per profile. Mean elapsed milliseconds per frame follow. These short instrumented runs include startup effects and do not establish GPU cost or sustained performance. The capture harness lived only in the isolated test copy.

| Output | Default | Industrial | Biolife | Clean |
| --- | ---: | ---: | ---: | ---: |
| 1280 x 720 | 1.13 | 1.16 | 1.17 | 0.93 |
| 1600 x 1000 | 1.03 | 1.31 | 1.23 | 1.19 |

**Open checks.** Review rapid pans and distant texture shimmer, manual slider and cursor interaction, fullscreen switching and resizing across physical monitors. Ultrawide was tested through target calculations and allocation. The lab remains a visual fixture. Manual traversal and combat are out of scope.

## Phase 04 - First-Person Controller

**Objective.** Make movement and looking responsive in a small traversal course.

**Deliver.** Input bindings, camera, tunable motor and collision fixture.

**Accept when** repeated traversal at two frame caps gives consistent distance and look response within agreed tolerances. Test corners, slopes, overhead clearance and focus loss for clipping or stuck input.

**Implementation record.** SceneEntry now spawns the reusable Player against Human_Default in both test environments. The controller owns input, camera capture and development flight. The motor, look and view components expose independent locomotion, aim and feedback. F1 tuning, movement events, modifiers, eight chamber spawns and three showcase spawns are present. The course includes a crawl duct, slalom, vaults, a steep rejection slope and approach treads that compensate for the deck overlapping the last two original steps. See the project context for controls.

**Verification.** Unity 6000.7.1f1 Play Mode checks ran in an isolated copy against the scene colliders. StartupChecks runs the movement course, simulation, reload, showcase traversal and rendering checks. The batch Editor still emits the existing SearchDatabase indexing exception. The final run exited successfully.

| Simulated motor updates per second | First second from rest | Jump apex above start |
| --- | ---: | ---: |
| 30 | 4.491 m | 1.149 m |
| 60 | 4.491 m | 1.149 m |
| 144 | 4.487 m | 1.150 m |

MovementChecks covered diagonal speed, braking, sprint, jumping, repeated jump rejection, coyote time, buffering, air steering, footsteps, landing, blocked standing, stairs, ramp, steep slope, spawn cycling, look clamp, reduced motion and modifier removal. The visual scene passed movement from all three spawns and 12 render captures.

A Windows development build used an isolated, temporary input probe for sprint, jump, crouch, Escape pause with held movement, yaw, cursor release and recapture, F1, F6 return and F5. An initial diagnostics sample reported a 3.37 second frame. In a later run capped at 90 FPS, three two-second walking samples averaged 89.86 to 90.18 FPS and two open-panel samples averaged 89.88 to 89.96 FPS. The initial stall remains unexplained. These samples do not measure input latency or rule out intermittent jitter.

**Open checks.** Review comfort, wall corners, rapid direction changes, window focus changes, toggle crouch and mouse-driven slider interaction in the Editor. No combat or weapon implementation belongs to this phase.

## Phase 05 - Weapons and Combat

**Objective.** Establish three distinct human weapons against instrumented targets.

**Deliver.** Weapon definition, firing and reload logic, first-person presentation and hit recorder.

**Accept when** a timed input sequence produces the expected shot count, ammunition balance and hit locations. Empty fire and reload cannot duplicate shots. Verify aim during movement.

**Implementation record.** The Player prefab now carries a three-slot development loadout. Test_Chamber includes a separate ballistics annex and a ninth spawn. M-7 Warden fires one 28-damage round per valid press at up to 320 RPM. K-12 Breach fires 18-damage rounds at 660 RPM. S-4 Rupture cycles at 75 RPM and fires eight independent 12-damage pellets. The viewmodels, impact particles, HUD, focus, recoil and runtime overrides are described in the architecture and visual direction documents.

**Automated verification.** Test Weapon Rules covers trigger gating, magazine and shell accounting, reserve limits, cancellation, switching, isolation and 22 carbine shots in two seconds at simulated 30, 60 and 144 Hz. Play Mode registered eight pellets for 96 damage on the center plate. Both an occluding wall and an obstructed muzzle blocked target damage. The earlier movement, pause, startup, reload and rendering checks also passed. The existing UnityEditor.Search.SearchDatabase exception remains in the batch log.

**Windows evidence.** An isolated development player used scripted Input System events and captured actual rendered frames under Logs/Phase05. A held pistol trigger spent one round. Pausing left the magazine at 11/48 during reload. After completion and switching back it read 12/47. The carbine reached full focus and spent eight rounds during the burst. The shotgun entered Cycling, registered eight hits and then began individual loading. The player build under Builds/Phase05 excludes the temporary capture script. Captures precede the final reticle outline adjustment.

**Open checks.** Human playtesting is still needed for recoil feel, movement accuracy, mouse-wheel switching, repeated rapid switches, wall approach at extreme pitch and manual debug slider interaction. Viewmodels are weapon-only. Audio clip slots remain empty. Phase 06 subsequently added health. Enemies remain deferred.

## Phase 06 - Health, Damage and Interactions

**Objective.** Give combat and exploration persistent consequences within a session.

**Deliver.** Damage receiver, death and restart flow, usable pickup, minimal inventory and equipment feedback.

**Accept when** a recorded hit changes health once, lethal damage triggers one death, rejected pickups remain available and restarting restores the fixture. Replay the weapon checks.

**Implemented.** Shared Health and typed damage replace the temporary receiver. The chamber now has medical, hazard, interaction, target and landing stations. Six pickup prefabs, the default survival profile, runtime diagnostics, modal death and terminal displays, and the native-resolution HUD are wired. See [station walkthrough](PROJECT_CONTEXT.md#phase-06--survival-annex) and [runtime rules](TECHNICAL_ARCHITECTURE.md#phase-06--survival-and-use).

**Reproduction.** Use Unity 6000.7.1f1 with a saved isolated project copy. Run batch mode with -executeMethod Pestilentia.Tests.StartupChecks.Run and a log file. Omit -quit because the test runner enters Play Mode and exits after rendering. The suite deliberately consumes fixture supplies during play. It does not save those changes.

**Unity evidence.** Logs/test69.log records exit 0 in the isolated editor copy. Project and retro validation, simulation, weapon rules, 14 chamber starts, movement, range, survival, Bootstrap, F1, F6, paused F5 reload, three rendering lab starts and 12 rendering combinations passed. SurvivalChecks covers numeric rejection, immunity, timed protection, overkill, healing, suit depletion, exposure bands, refreshed effects, controlled contact timing, multiple colliders, exit, disable, pause, reset, doors including occupancy, cases, logs, range, cover, supplies, four target types and all three drops. The editor again logged an ArgumentOutOfRangeException in UnityEditor.Search.SearchDatabase during startup indexing. No game script appears in that exception.

**Windows evidence.** Logs/window68.log and Logs/Phase06 contain a scripted 1280 × 720 development player run with real rendered frames. A held E on the 30-point console produced 76 HP and 91 integrity once. A terminal blocked gameplay input. Two spore ticks yielded 12.8 exposure. Acid, heat and organic contact then reduced HP to 66.73 and integrity to 76.40. Exposure reached 18.13. After leaving, those values held and the last active condition cleared. Death disabled input and a development respawn returned 100 HP, 100 integrity, zero exposure and active controls. Frame review led to moving the return ramps clear of the hazards and depth testing the signs. Captures use a temporary script excluded from the playable build.

**Remaining checks.** No unscripted human playthrough or exhaustive mouse testing of F1 and modal buttons. Recheck pacing, readability at alternate desktop sizes, accessibility settings and balance by hand. Optional survival sound slots remain empty. Phase 07 subsequently introduced procedural generation.

## Phase 07 - Procedural Level Generation

**Objective.** Vary bounded paths while retaining authored milestones.

**Deliver.** Seeded region planner, connectivity validator, fallback layout and seed inspection tool.

**Accept when** a fixed seed reproduces its plan under the same generator version, different seeds yield distinct layouts and every accepted test seed connects entry, required resources and exit in order. Force an invalid plan and verify bounded recovery.

**Implemented.** Procedural_World and the provisional Spore Hollows share the existing human prefab, retro camera, scene entry and development controls. The generator validates topology and spatial placement, then checks actual floor and capsule clearance before releasing movement. Seed 7843 with EXPLORATION_STANDARD gives crash, exploration, passage, clearing, passage, risk, landmark and exit in order, plus two side branches. The complete graph has 10 nodes, nine links, six supplies, four hazards and 19 potential habitat or crossing anchors.

**Reproduce.** Run Unity 6000.7.1f1 on a saved, closed test copy with -batchmode -executeMethod Pestilentia.Tests.WorldChecks.Run -projectPath <project> -logFile <log>. Omit -quit. For the earlier phases run Pestilentia.Tests.StartupChecks.Run separately. The Play Mode runner deliberately submits one invalid profile. Its warning and disabled player are expected. Windows capture scripts and the build helper live outside the shipped project. The development build orders Procedural_World first for direct play. The project retains Bootstrap first and appends the new scene.

**Verification.** Logs/world78.log records 100 small, 50 standard and 10 stress logical seeds, each repeated and compared with decoration disabled. All passed without using fallback. Corrupt links, endpoints, overlaps and unsafe start content were rejected. Forced excessive grade exercised bounded recovery. The Play Mode suite built 30 valid worlds including 25 additional physics validations and checked a failed request followed by recovery. Five continuous main-route walks used the real motor at 60 steps per second with no jump or damage, including a repeat of 7843. Each optional link was walked separately from its source, 39 checks including the repeat. No duplicate active generated roots, players or primary cameras appeared in the lifecycle checks.

| Editor run | Regions / links | Objects / triangles | Topology ms | Layout ms | Geometry ms | Content ms | Validation and spawn ms | Total ms |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Standard 7843 first | 10 / 9 | 17 / 31,872 | 0.02 | 0.01 | 30.85 | 26.04 | 44.06 | 100.6 |
| Small 182 | 8 / 7 | 17 / 26,316 | 0.03 | 0.01 | 10.52 | 22.33 | 10.07 | 43.0 |
| Standard -885 | 15 / 15 | 21 / 47,142 | 0.06 | 0.01 | 21.18 | 20.42 | 13.11 | 55.5 |
| Stress 34917 | 37 / 40 | 47 / 100,284 | 0.12 | 0.03 | 33.11 | 40.26 | 32.51 | 106.5 |
| Standard 7843 repeat | 10 / 9 | 17 / 31,872 | 0.02 | 0.01 | 13.00 | 18.06 | 7.21 | 38.5 |

Single synchronous measurements include editor overhead and initialization effects. Objects include the generated root and direct children. Triangle counts exclude prefab meshes. Totals also include orchestration and plan validation. This is not a sustained frame-rate benchmark.

**Windows verification.** Logs/window78.log and Logs/Phase07 record a scripted Direct3D 12 development run on the RTX 4060 Laptop GPU at 1280 × 720. Standard 7843 took 103.4 ms on first load. Standard -885 took 42.1 ms, Small 182 took 20.1 ms and Stress 34917 took 85.6 ms on regeneration. Input events opened the flight recorder, collected pistol rounds, fired once and interacted with the fissure on all four layouts. Physical contacts increased exposure in clouds and reduced HP at heat and contact sites. The earlier capture in Logs/window75.log also exercised acid. The capture script repositioned the player for these observations, so its survey times do not measure route length. Motor tests above cover continuous walking.

**Regression.** Logs/regression79.log records exit 0 for project, retro, movement, weapons, survival, Bootstrap, F1, F6, paused F5 and 12 rendering checks. Logs/clean79.log records the successful Windows build without the capture script. Project assets and build scene settings matched the tested copy by hash.

**Limits.** This is a provisional biome. The cardinal placement grid, repeated crest and rock motifs, static airborne flecks and level chamber centers are visible constraints. Generation can hitch for a frame. The angular shapes, fog, pickup discoverability, F1 text editing, pointer controls and pacing still need unscripted human review. Automated sampling cannot guarantee every off-route surface or every integer seed. The earlier UnityEditor.Search.SearchDatabase startup indexing exception remains visible. No additional biome, creatures, progression, save format or cinematic are included.

## Phase 08 - Environmental Design and First Biome

**Objective.** Turn the generated route into a legible place with environmental danger.

**Deliver.** One approved biome kit, landmark, hazard with warning cues, resource placement and a traversal build.

**Accept when** testers can identify the destination, anticipate danger and reach the exit without combat across representative seeds. Verify collision and fog at route boundaries.

**Phase 08 implementation and verification.** The Windows x64 development build is under Builds/Phase08. Seven environments share one seeded biome. See the [visual guide](VISUAL_DIRECTION.md#phase-08--the-spore-hollows), [controls](PROJECT_CONTEXT.md#phase-08--the-spore-hollows) and [performance samples](TECHNICAL_ARCHITECTURE.md#reproduction-and-costs).

- WorldChecks passed 100 small, 50 standard and 10 stress plans with no unforced fallbacks. The Play Mode suite covered 30 generated worlds, including five safe main walks across four distinct seeds and 39 optional link traversals counting repeats. The suite exercised sparse and dense clearance, repeat dressing, graph stability, habitat validation, regenerated roots and a deliberately invalid spatial limit at seed 99 followed by recovery.
- StartupChecks passed movement, range, weapon, survival, Bootstrap, F1, F6, paused F5 and 12 retro camera combinations. Both test processes returned zero. Both also logged an Editor SearchDatabase indexing exception. Logs/biome86.log and Logs/regression87.log retain the traces.
- An instrumented player recorded the terminal, ammo, four hazard responses and exit interactions. Logs/window85.log contains samples and Logs/Phase08 contains actual captures including FogOff and FogOn at the same pose. The Windows build retained fog after enabling it in the saved scene. Logs/clean88.log records a successful rebuild with the capture script removed.
- **Open acceptance check.** Give a new player standard 7843 and -885 without the map or debug jumps. Ask them to name the next opening, identify danger before contact and find the exit without shooting. Review visibility across transitions in motion and check the controls by hand. Scripted routes and posed captures cannot establish unaided human recognition. Ambient audio is unwired to clips. Phase 09 is pending a separate request.

## Phase 09 - Autonomous Organisms

**Objective.** Demonstrate independent decisions through observable behavior.

**Deliver.** A small interacting species set, perception probes, diet and threat definitions, behavior states and debug traces.

**Accept when** prey feed and flee and a predator hunts without player involvement. Break sight, remove a target and introduce competing stimuli. Verify each transition against the trace.

**Phase 09 implementation and verification.** Four species now inhabit Procedural_World. Ecology_Sandbox adds repeatable stations. See the [bestiary](CREATURE_BESTIARY.md), [workflow](PROJECT_CONTEXT.md#phase-09--autonomous-residents) and [architecture](TECHNICAL_ARCHITECTURE.md#phase-09--individual-intelligence).

- CreatureChecks (Logs/fauna110.log) passed bounded state, eligibility, commitment, emergency interruption, finite meals, independent personalities, safe and compatible spawning, autonomous feeding, acoustic escape, a controlled hunt with stationary prey, target loss, retreat, territorial priorities, physical occlusion, flight and repeat regeneration.
- SandboxChecks (Logs/sandbox109.log) passed ten assigned residents, warning, windup, a single 36-point hit and weapon traces on all four species. A prior 2x trial missed a charge. Movement now subdivides long frames. Play Mode camera captures are under Logs/Phase09. The Windows probe (Logs/life99.log) recorded an approach, a weapon firing event, active independent movement, hazard-area encounters, a charge and disengagement. Its hidden display capture was unusable. The delivered images come from the Editor camera.
- WorldChecks (Logs/world111.log) passed 160 logical plans, 30 generated worlds, five main traversals and 39 optional links counting repeats. The seed 99 failure tests invalid input and recovery. StartupChecks (Logs/regress112.log) passed project validation, simulation, movement, weapons, survival, Bootstrap, F1, F6, paused F5 and 12 retro camera checks. Unity's recurring SearchDatabase indexing exception still appears in Editor startup logs.
- The 2x rerun (Logs/sandbox114.log) passed a single charge hit, the four weapon traces and a moving astronaut disappearing behind a solid blind. The predator retained the observed location and entered search. The clean build succeeded (Logs/clean113.log). Windows startup (Logs/player115.log) reached Ready on standard 7843 with 16 living residents in 274.4 ms. Both temporary capture probes were absent from the player assembly.
- **Open checks.** The runs used controlled stimuli and camera placement. They do not replace unaided player review of animation, tactical fairness, every F1 control or long-duration traffic in narrow passages. Validate those before treating current balance and performance as final. No creature audio clips were assigned. Phase 10 has not started.

## Phase 10 - Ecosystem Simulation

**Objective.** Connect local behavior to resource pressure and territory over time.

**Deliver.** Resource replenishment and consumption, population tracking, sample harvesting and an unattended simulation fixture.

**Accept when** a controlled resource change affects competition, harvesting updates inventory and the world exactly once, and an unattended run stays within approved population and frame budgets. Verify leaving and revisiting preserves entity counts and exit access.

**Phase 10 implementation and verification.** The [ecosystem design](ECOSYSTEM_DESIGN.md) explains the clock, profiles, resource accounting, field controls, experiments and limitations. The main Windows build starts in the balanced procedural world. The dedicated Ecosystem_Lab and previous Ecology_Sandbox are both available.

- Logs/eco128.log records checks for finite meals, harvesting, gunfire disturbance, recovery, clock pause, single stepping, bounded catch-up, maturation, cooldowns, birth, death, scavenging, cleanup, hunger damage, repeat initialization, the 112-resident development limit and per-species regional balance. A Skitter traversed 1 to 2 and a Drifter flew 7 to 6. The runner checked history against living counts and read JSON back. The five recorded trials and interactive report are in Logs/Phase10.
- Logs/sandbox124.log and creature125.log record the guard sequence, four weapon traces, lost-contact search, feeding, escape, hunting and regeneration. Logs/world126.log and startup127.log cover 160 plans, 30 physical worlds, five main walks, 39 optional links, project validation, simulation, movement, weapons, survival, scene loading and retro checks. The invalid seed 99 scenario deliberately exercises failure recovery. Unity's recurring Editor SearchDatabase exception is still visible. These regression runs preceded the last local Drifter deposit and avoidance-cost adjustments.
- Logs/build129.log and player130.log record a successful Windows development build and startup with 16 residents. The published measurements are Editor simulation timings. No arbitrary frame or persistence gate has been declared passed.
- **Open acceptance work.** The 600-second baseline lost its predators. Repeat across more seeds and measure sustained crowding with the camera nearby. Verify the live F1 controls and harvest prompt in an unaided playthrough. Automated checks exercise the underlying transactions. No human sign-off or full real-time soak is implied. Phase 11 remains deferred.

## Phase 11 - Evolution and Assimilation

**Objective.** Make adaptation a consequential survival strategy.

**Deliver.** One complete mutation trade-off, equipment alternative, exposure tracking and assimilation history.

**Accept when** paired runs demonstrate both the benefit and cost, repeated biological choices alter progression facts and the unmodified player retains a viable route. Verify modifiers do not stack accidentally on re-entry.

**Implementation record.** [Field biology](EVOLUTION_DESIGN.md) covers the scanner, seven specimens and seven adaptations, explicit confirmation, two ability slots, suitability for elevated colonies, identity, development tools and the six lab stations. Both paths keep the original equipment. Phase 12 remains deferred.

**Unity evidence.** In the isolated 6000.7.1f1 project, Logs/Evolution20.log records passing Edit and Play Mode checks. Automated motor runs reached and used the exit at 0 and 95 assimilation in both Evolution_Lab and Procedural_World. These are accelerated route checks with motor substeps. They do not measure real-time combat difficulty. With Chitin alone, a 20 point unsuited kinetic hit left 84 HP and movement scaled to 92%. The combined sprint scale was 1.058. A separate source transaction test collected 2/2/8/3/4/4/5 units in Tissue order, analyzed every category and reached 95 with no player kills on the default world. It calls the target interfaces directly. It does not prove a continuous unassisted collection route.

The runner tests missing research, unavailable samples, explicit consent, rejection without loss, cloned conflicts, stage boundaries, order independence, pause, death, energy and cooldown gates, collision, occluded sensing, selective spore fear, paid healing, corpse exhaustion, weapon use, regeneration and scene carry. It injects B, V, Q, G, E and F through the Input System. An isolated fan verified specimen withdrawal and 31.25 energy recovery with synergy. A Skitter changed from ignoring a familiar astronaut to watching a human only after the intervening wall was removed. The confirmation state and several interactions are exercised programmatically. Logs/Phase11 contains inspected 960 × 540 camera renders of the human, Chitin, full rig and scanner. HUD layout, mouse-only confirmation, feel, accessibility and long-session balance still need hands-on evaluation.

**Regressions.** Logs/Startup19.log, World19.log, Ecosystem19.log, Creature14.log and Sandbox14.log record passing startup, rendering, movement, range, survival, world, ecosystem, creature and sandbox suites during implementation. Seed 99 deliberately exercises invalid generation settings. The known batch editor UnityEditor.Search.SearchDatabase indexing exception recurred. Earlier development failures include a spore mesh rejected by the terrain triangle threshold, corrected with a local minimum for the rig. Two test sequencer errors skipped a V event or repeated a Q/G test after scene load. The corrected runner passed.

**Windows evidence.** Logs/build19.log records a successful 64-bit Windows development build. Logs/player19.log records EXPLORATION_STANDARD seed 7843 ready with 10 regions, 9 links, 16 residents and no fallback. This was a hidden startup check. The existing Direct3D info queue diagnostic and App UI default settings warning appeared. The four new script metadata differences identified during handoff were reconciled to the generated asset references. No previous phase GUIDs were changed.

## Phase 12 - Narrative Progression

**Objective.** Connect accumulated actions to distinct escape and assimilation trajectories.

**Deliver.** Discovery and milestone rules, two representative outcome states, versioned save and restore, and a complete slice walkthrough.

**Accept when** different play histories reach their intended outcomes without a final choice overriding prior actions. Compare uninterrupted and restored runs for inventory, organism state, adaptations and unlocks. Check incompatible saves fail safely.

**Implementation record.** The [expedition guide](CAMPAIGN_DESIGN.md) covers six chapters across the Standard Hollows, research, the oscillator, the relay and three confirmed decisions. See [narrative design](NARRATIVE_DESIGN.md) for the camera sequences and [checkpoint format](SAVE_SYSTEM.md) for restore guarantees. Human extraction stays available after adaptation. Prior study and permanent changes unlock the other outcomes.

**Automated journeys.** Unity 6000.7.1f1 in the isolated Windows project traversed generated links using the player motor, checked actual interaction rays, refused an early relay, restored checkpoints, resolved each choice once and returned from the summary to the menu. Seed 7843 recovered from death, paused and resumed, and reached Exodus at 0 assimilation. Seed -885 reached Symbiosis at 65 and seed 34917 reached Liminal at 27. The harness drives research and inventory interfaces and advances travel directly. These are scripted integration tests. The real-time run logged 66.99 seconds of opening and two held skips. A cleanup exception after that run led to a lifetime guard for the scene root. The accelerated repeat passed with late-frame assertions for all three finales and no repeat of that exception. Logs are journeyC and Campaign12X. Camera captures in Logs/Phase12 exclude GUI overlays.

**Windows.** The development build succeeded in the isolated project. After a short first launch check stopped during assembly loading, a second standalone run reached Expedition menu ready in menu12B.log. The editor sometimes reports an index exception inside UnityEditor.Search.SearchDatabase on startup. The Windows log includes a Direct3D debug queue diagnostic.

**Regression results.** World12X passed 100 small, 50 Standard and 10 stress plans with zero fallbacks, the deliberate invalid-limits rejection and traversal. Evolution12X passed Edit and Play checks. Ecosystem12X passed lifecycle and migration checks and matched all five 180-second scenarios. Startup12X timed out after the simulated F1 key registered false. Startup12Y queued events across frames and passed movement, weapon rules, range physics, survival, simulation, F1, F6, paused F5 reload and 12 retro combinations. The startup change affects only the Editor harness.

**Open gates.** Complete human playthroughs with normal foraging, combat, noncombat routing and presentation timing remain due. Manually exercise menu buttons, settings persistence across launches, development controls and input focus at different aspect ratios. Test an installed player restart with a saved expedition. Cinematic sound is pending. No production performance or release sign-off.

## Phase 13 - Polish and Optimization

**Objective.** Stabilize the slice before expanding content.

**Deliver.** Windows candidate build, performance captures, tuned feedback, regression report and prioritized remaining issues.

**Accept when** clean-install runs complete both trajectories, combat and avoidance remain viable, representative stress scenes meet approved hardware budgets and no known progress blocker remains. Record the expansion decision separately.

### Phase 13 handoff

**Alpha candidate for controlled testing.** The [audit](PRODUCTION_AUDIT.md), [QA](QA_REPORT.md), [performance report](PERFORMANCE_REPORT.md), [audio library](AUDIO_ASSET_MANIFEST.md) and [known issues](KNOWN_ISSUES.md) cover the evidence and open items. Non-development and development builds succeeded with warnings. All three scripted endings passed, 20 additional campaign layouts were walked, 25 regeneration checks were repeated with cleanup frames, 160 logical plans passed and a separate Windows probe restored an expedition after restart. The player ZIP is at Builds/Alpha/PESTILENTIA-0.1.0-alpha-Windows.zip. Builds are ignored and remain local.

**Still required for promotion.** Human routes on clean hardware, focus and window cycling, all menu controls, hardware budgets, practical endurance and mixed audio playback remain open. Investigate the Direct3D teardown warning and long-term loss of the hunter on the fast lab profile. Review [third-party notices](THIRD_PARTY_NOTICES.md) before external distribution.

### Post-Alpha recommendations

1. Recruit first-time testers for both biological and human choices and measure resource pressure, navigation failures and real expedition length.
2. Profile release builds on target hardware. Check storage latency, graphics resource cleanup and sustained population cost. Collect multi-seed ecological histories before tuning predators.
3. Improve menu readability, input remapping, ambient variation, sound mix, limb contact and technical art where playtests show problems.
4. Consider additional studies, species and habitat variation only after a separate expansion decision. No further phase has started.

## Phase 14 | Post-Alpha gameplay and presentation

Active refinement phase. The [handoff](PHASE_14.md) records the two-slot campaign, biological combat, creature mix, hazard distribution, revised field instruments and verification limits. Require representative human listening and play, control review at multiple window sizes and visual confirmation before promotion. Keep the original Alpha package and development fixtures. No next phase is authorized.
