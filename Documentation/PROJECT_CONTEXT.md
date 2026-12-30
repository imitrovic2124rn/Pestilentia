# PESTILENTIA | Project context

## Active | Phase 18, Beta 3 candidate

Read [Phase 18](PHASE_18.md) and the [seed results](Phase18/Seeds.csv). Source targets 0.6.0-beta.3. Local Windows candidate in Builds/Phase18/Player. Unity Hub licensing recovered. Review the isolated runs and manual gates in QA_REPORT.md before promotion. No distribution or further phase.

## Previous | Phase 17, 0.5.0-beta.2

Local Windows Beta 2 in Builds/Phase17/Player. See [the Phase 17 handoff](PHASE_17.md). Fresh games use generation 3 and ten chapters. Existing Beta 1 checkpoints retain the prior world and story. Keep backups. Use Unity 6000.7.1f1 with URP 17.7.0 and isolated test profiles. No automatic distribution or further phase.

## Previous | Phase 16, 0.4.0-beta.1

Windows local beta. Unity 6000.7.1f1, URP 17.7.0. Use Builds/Phase16/Player and [Phase 16 evidence](PHASE_16.md). The beta uses format 3 with generation 2. Archive both Alpha checkpoint files before starting. Keep the QA profile and development fixtures separate. No distribution. Earlier handoffs below are historical.

## Phase 15 | Local validation

Use Unity 6000.7.1f1 and URP 17.7.0. The Windows player command targets Builds/Phase15/Player, version 0.3.0-alpha. Keep the QA probe, development fixtures and historic packaging scripts separate. The current save uses format 3. No distribution or promotion is planned.

**Phase 15 baseline.** See [the nine-species handoff](PHASE_15.md). Back up both previous save files before starting an expedition. See the current handoff below. Read [agent instructions](../AGENTS.md) and the [roadmap](ROADMAP.md) before starting.

## Confirmed direction

An astronaut-scientist wakes after a navigation error strands an escape capsule on a living alien planet. The player is an intruder. Fast first-person combat, observation, evasion and biological trade-offs shape survival. Escape and assimilation are equally valid. Repeated choices should make assimilation emerge through play. The playable opening and closing sequences are documented in [narrative design](NARRATIVE_DESIGN.md).

Build one polished Windows PC slice before expanding. Use finite procedural regions with authored progression, autonomous organisms, low-poly forms, pixel textures, reduced resolution, fog and sparse instrumentation. See [game design](GDD.md) and [visual direction](VISUAL_DIRECTION.md).

## Inspected baseline at Phase 01

- ProjectSettings/ProjectVersion.txt pins Unity 6000.7.1f1. Packages/manifest.json lists URP 17.7.0 and Input System 6.7.0. Use C#.
- Assets/Scenes/SampleScene.unity is the sole enabled build scene. Assets/InputSystem_Actions.inputactions and PC and Mobile renderer assets already exist. Graphics has no default pipeline asset assigned. Quality levels reference pipeline assets. Verify the effective Windows quality and pipeline in the editor before rendering work.
- Existing C# files observed under Assets are tutorial scripts. Preserve the template and user files.

## Phase 02 workflow

Open Pestilentia > Open Test Chamber, then Play. Open Bootstrap Scene exercises startup. F1 toggles diagnostics, F5 reloads even at zero time scale and F6 switches the observation angle. MainMenu contains only a camera and listener.

Use Pestilentia > Validate Project for a read-only check and Test Simulation outside Play Mode for state transitions. Set Up Foundation creates missing assets and restores layer and build configuration without replacing existing scenes. If the Editor was open during external changes, reopen the project to refresh project settings before validation.

For automated startup checks, run the installed Unity executable on a closed test copy with -batchmode -projectPath <absolute-project-path> -executeMethod Pestilentia.Tests.StartupChecks.Run and a writable -logFile path. Omit -quit because the check exits after Play Mode. It runs setup first. For a Windows smoke build select Windows in File > Build Profiles, use the global scene list with Bootstrap first, enable Development Build and build into Builds. Launch and repeat the controls above.

## Phase 03 workflow

Open Pestilentia > Open Visual Showcase and enter Play Mode. The initial Transfer Lock view uses PESTILENTIA_DEFAULT. Focus Game and press F6 for Breach and Nursery, then again to return. F1 opens the scrollable Rendering controls. From default, click Next profile three times for CLEAN_REFERENCE and once more for default. Reset profile discards live overrides. F5 still returns to Test_Chamber. Its F6 overview is now a free camera.

Assets/_Pestilentia/Settings contains the four editable profiles. The showcase is last in the global build list. Both world cameras already have RetroView. No setup is required. Validate Rendering checks the two scenes, URP, shader and profile wiring. Set Up Retro Rendering is a recovery command for missing assets. Start from a saved scene. It preserves existing profiles and the existing lab. Test chamber geometry is unchanged.

The batch startup check also tests target changes and generates 12 comparison PNGs in the test project's Logs directory. See [visual direction](VISUAL_DIRECTION.md) for surface names and [architecture](TECHNICAL_ARCHITECTURE.md) for the presentation path.

## Phase 04 | Movement workflow

Open Pestilentia > Open Test Chamber, press Play and focus Game. Bootstrap loads the same course. The scenes, prefab and Human_Default are already wired. Set Up Movement is a recovery tool for saved scenes missing their player assignment. Never add a second Player manually. Reopen the scene if Unity held an older copy during import.

- WASD moves relative to body yaw. Mouse turns and pitches. Hold Left Shift to sprint, Space jumps, Left Ctrl crouches. Hold is the default. Toggle mode is available in F1.
- Escape toggles pause and cursor capture. F1 opens the scrollable developer panel, releases the pointer and blocks gameplay input. The simulation continues until paused. F5 reloads Test_Chamber.
- In the chamber F6 enters free flight from the overview and F6 returns. In the lab F6 visits Breach, Nursery and then the player. Fly with WASD, mouse, Space up and Left Ctrl down. Close F1 to fly.
- Player Movement in F1 shows runtime state, velocities, ground angle, FOV and tuning. Respawn restores the current start. Next spawn cycles the straight lane, jump lane, clearance duct, stairs, ramp, gallery drop, steep slope and reverse lane. Slalom posts are right of the main lane. In the lab Next spawn moves the actual player between three sections.
- Change movement speeds, jump, gravity, air control, sensitivity, vertical FOV, effect intensity, reduced motion, crouch mode, sprint FOV and flight speed live. Reset tuning restores the shared baseline into the instance. Edit Settings/Human_Default.asset outside Play Mode for intentional persistent changes.

## Phase 05 | Range workflow

Open Pestilentia > Open Test Chamber, enter Play, focus Game, then press F1. Under Weapons choose Go to shooting range and press F1 again. The annex sits east of the original course. Next spawn also reaches it after the reverse lane. The player starts with the Warden. The same loadout is available in the visual lab.

| Control | Action |
| --- | --- |
| 1 / 2 / 3 | M-7 Warden / K-12 Breach / S-4 Rupture |
| Mouse wheel | Previous or next slot |
| Left mouse | Press once for Warden or Rupture. Hold for Breach. |
| Right mouse | Hold for focus, reduced spread and lower movement speed |
| R | Reload. Fire with a loaded shell to interrupt the Rupture. |
| F1 | Toggle diagnostics. Expand Telemetry and runtime overrides under Weapons. |
| Escape / F5 / F6 | Pause or resume / reload chamber / debug view |

Aim at the center plate for a short-range test. Set spread to zero to isolate obstruction. The striped wall hides a plate on the right. Move sideways to reveal it. Use the left concrete panel, right tissue panel and moving plate to compare impacts. Reset targets clears their counters. Cyan hit points last two seconds when enabled. Use F1 to refill, enable infinite ammo, reduce flash and tune the current weapon. Close the overlay and release the trigger before resuming.

The prefab, definitions, binding asset and scene are already wired. Set Up Armory is a recovery tool for a saved project. Test Weapon Rules runs independent ammunition and timing checks. The existing batch StartupChecks also tests the range and prior phases.

## Phase 06 | Survival annex

Open Bootstrap or Test_Chamber and press Play. All assets are wired. No installation menu is needed. Expand Survival in F1, choose a station and close F1. Use E once per interaction. F5 restores all fixtures.

| Station | Walkthrough |
| --- | --- |
| Medical | Use the striped left console. Check HP and suit loss. Collect both kits on the bench or restore HP at the right scanner. A full resource leaves its kit in place. |
| Hazards | Use the center aisle. The front pair is acid and spores, the rear pair heat and living tissue. Cross a rim, wait for two ticks, pause with Escape, resume, then leave. Watch the F1 contact list and BIO. |
| Interaction | Read either screen and dismiss with Escape. Cycle the left door with its leaf or side reader, stand in the opening and try closing. Check the right lock. Open cases beyond the doors. Turn around at spawn for ammunition and a sample. Approach the specimen behind the right blind panel from both sides. |
| Targets | Fire at standard, 60% resistant, 500 HP and kinetic-immune plates. Compare applied totals under Weapons. Dead or immune plates give no confirmation. Reset targets in weapon diagnostics. |
| Falls | Walk forward from the high platform. Return by the ramps around the sides. Compare the 1.5, 5 and 11 metre drops with normal jumps. Repeat with fall damage disabled. |

Under Survival, change damage type, test protection and poison, adjust exposure, repair or refill, spawn a pickup, then force a lethal hit after protection ends. Check that shooting and movement stop. Respawn and verify standing posture, input, maximum HP, starting suit, clean status list, zero default exposure and starting ammunition. Existing samples remain until survival reset or chamber reload. Repeat with reduced motion and reduced flash and check the lowest retro resolution. The architecture describes the tuning and event contracts.

## Phase 07 | Procedural World

Open **Pestilentia > Open Procedural World** and press Play. The empty scene in Edit Mode is intentional. From Test_Chamber use **F1 > Explore Spore Hollows**. The Windows development build under Builds/Phase07 starts directly at the capsule. Bootstrap still loads the chamber. F5 returns to the chamber even from a generated world.

1. Inspect the amber recorder on the left with E. Dismiss with Escape. Look down to the right for emergency supplies. A full health meter leaves the medical kit in place.
2. Head through the opening flanked by paired luminous tips. These mark the next main link when viewed from inside a region. Unmarked openings can lead to side sites or back through the world. The center of each connection supports standing movement. Avoid the colored pools, vents and spore clusters.
3. Find the tall fungal crown before the last connection. Approach the ribbed fissure and use E to finish this survey. Dismiss the report with Escape and open F1 for a repeat or new seed.
4. In **World Generation**, select a profile, edit the signed integer or use **Randomize seed**, then press **Generate selected profile and seed**. **Repeat current seed** ignores unsubmitted edits. Generation replaces the prior session's geometry, pickups, hazards and samples. Close F1 to recapture input. Use Copy seed and diagnostics for reports.
5. Enable Top-down graph in F1. Gold segments trace the main route. Grey links are optional. Look for green landing, pink exit, gold landmark, cyan caches, red hazards and blue player. Bounds, connections and anchor toggles also apply to Scene view Gizmos. Jump to a numbered region using the slider and Go button. Development jumps use respawn semantics. Do not use their timings as playthrough evidence.

The scene entry has a profile list, index, seed and Use Default Seed flag. Keep the flag on for the selected profile's default. Uncheck it to author a specific scene seed. Use the generation profile and seed validation menus in Edit Mode. Validate Current Layout requires a running world. See the [architecture](TECHNICAL_ARCHITECTURE.md#phase-07--spore-hollows) for limits and the [roadmap](ROADMAP.md#phase-07---procedural-level-generation) for the test protocol. No preview geometry is saved in the scene.

## Phase 08 | The Spore Hollows

Launch Builds/Phase08/Pestilentia.exe with its data directory alongside it. For Editor play use the Phase 07 entry above. Start with EXPLORATION_STANDARD 7843 on Balanced. Compare -885 on the same profile, DEVELOPMENT_SMALL 182 and STRESS_TEST 34917. Record both profile and seed. Changing the rendering preset changes how the scene is drawn, while environment quality controls decorative density, lights and motes.

Open F1 and expand **Biome and Environment**. Review the current archetype, habitat cover, fog, active lights, motes and generated mesh counts. Toggle surface clusters, biological motion, emission or ambient motes. Adjust regional fog between 0.35 and 1.6 times normal. Rebuild optional dressing to compare the same layout. Use numbered locations for in-world art review. Jumps reset player state. Enable Scene view Gizmos with placement sites or habitat clearance to inspect attachments and reservations.

No manual art setup is required. **Pestilentia > Rebuild Spore Hollows art** regenerates the shared art and defaults from HollowArtSetup. Preserve any local palette or zone edits before using it. For a Windows x64 development build put Procedural_World first in the build-specific scene list and retain all enabled scenes. Leave the normal Bootstrap order intact. See [Phase 08 verification](ROADMAP.md#phase-08---environmental-design-and-first-biome).

## Phase 09 | Autonomous residents

The developer manually tested the earlier phases and approved their direction. Start Builds/Phase09/Pestilentia.exe for the populated procedural region. In Unity 6000.7.1f1 choose **Pestilentia > Open Ecology Sandbox** and press Play. No manual setup or additional package is required. The dedicated test scene uses the procedural scene foundation and generates its five stations on Play. **Pestilentia > Build Phase 09 Windows** orders Procedural_World first for this player while retaining the normal Bootstrap order in Editor settings. Close any running copy before rebuilding.

1. In a development player select **F1 > Ecology Sandbox**. The station layout uses EXPLORATION_STANDARD 7843. Changing seed or profile gives ordinary procedural spawning. Return to that profile and seed for the controlled stations.
2. Open **F1 > Creatures** and select Visit Skitter, Hollowstalker, Carapace, Veil Drifter or Mixed observation. These jumps use respawn semantics. Close F1 to move. From a safe position watch feeding and flight, then approach slowly or fire into the ground. The E prompt shows a short field identification near a live body.
3. Select an individual by name and number. **Observe with free camera** places the view near that body. Close F1 to steer and use F6 to return. During free flight the player drops out of visual detection. AI continues until game pause. In a physical encounter use solid cover and check the last known point before it expires.
4. Expand **Decision inspector**. Compare the top score with the committed behavior, transition, sensory event and rejection reasons. Change hunger, fear or aggression and wait for a decision. Try the test disturbance, health restore, individual pause, removal, lethal damage and perception or combat toggles. Spawn uses the next valid compatible habitat. Reset regenerates the entire session including the player, supplies and hazards.
5. For spatial overlays keep a creature selected, enable individual overlays and turn on Scene view Gizmos in Unity. Cyan shows the queued route, yellow the visual field, blue sound, magenta remembered contact, red danger and strike arc, green home. Territory rings mark warning, defense and leash. New generation clears selection.
6. **Explore Spore Hollows** returns from the sandbox to the normal world. F5 still returns to the chamber.

Read the [field bestiary](CREATURE_BESTIARY.md), [architecture](TECHNICAL_ARCHITECTURE.md#phase-09--individual-intelligence) and [test record](ROADMAP.md#phase-09---autonomous-organisms). The four species are implemented. Phase 10 adds life cycles and population pressure to the generated world.

## Phase 10 | Dynamic ecosystem

Launch Builds/Phase10/Pestilentia.exe for the populated world with BALANCED ecology. Keep the data folder beside the executable. Use **F1 > Ecosystem Lab** or **Pestilentia > Open Ecosystem Lab** in Unity 6000.7.1f1 and press Play. The lab uses the real world generator with EXPLORATION_STANDARD 7843 and DEVELOPMENT_FAST. It starts in neutral observation. No additional package or manual scene wiring is required.

1. Open **F1 > Ecosystem**. Use a View button to visit an experimental habitat. Close F1 to steer the free camera. F6 or Neutral observer toggles the player back into the interaction loop. Observe nests without generating ordinary visual or acoustic cues in free flight.
2. Select a profile and trial. Choose **Reset world and apply trial**. This resets the whole generated session. Adjust ecological speed, pause ecology or step 0.05 seconds. Resume the application itself before stepping. The application pause takes precedence.
3. Select a region for local stock, resource controls and disturbance. Choose a map layer, a history graph, Food web or Event timeline. Use the Creatures section for individual selection, spawning, removal and decision scores.
4. Use **Export full JSON record**. The path is echoed in the panel and log. On a default Windows installation look under %USERPROFILE%/AppData/LocalLow/DefaultCompany/Pestilentia/Ecosystem. Each file has a unique suffix.
5. In first person, look down at an edible ground fan and press E when the sample prompt appears. The interaction draws from the same finite stock used by residents. F5 returns to Test_Chamber.

Use **Pestilentia > Build Phase 10 Windows** to rebuild the development player. See [ecosystem design](ECOSYSTEM_DESIGN.md) for configuration, experiment results and limitations. Phase 11 extends the same food ledger.

## Phase 11 | Field biology

Start **Pestilentia > Open Evolution Lab** in Unity 6000.7.1f1 and enter Play, or select **Evolution Lab** in F1. Use V to track living targets and cast material, E to sample, B for analysis and permanent confirmation, Q and G for equipped abilities and F for compatible food. See [evolution design](EVOLUTION_DESIGN.md) for recipes, controls, stage thresholds, interaction rules and lifecycle.

Use **Pestilentia > Build Phase 11 Windows** to create a development player starting in Procedural_World. The standard editor build order still starts at Bootstrap. F1 includes a human reset and an assimilated test build. The expedition persists across scene changes and development respawns within one session. Direct lab entry retains the session-only workflow.

## Phase 12 expedition

Use Bootstrap or MainMenu. Choose New Expedition or Continue. See [campaign guide](CAMPAIGN_DESIGN.md) for six chapters, controls and ending requirements, [checkpoints](SAVE_SYSTEM.md) for snapshot boundaries and [roadmap](ROADMAP.md) for test results. Pestilentia > Validate Campaign checks scene and definition wiring. Pestilentia > Build Phase 12 Windows produces the menu-first development player. F1 switches the run to preview saves.

The [architecture](TECHNICAL_ARCHITECTURE.md) separates implemented services from future ownership proposals. The cause of the catastrophe and the nature of the Nexus response are unresolved. Human playtesting, final sound, profiling and release preparation remain open.

## Phase 13 | Windows Alpha candidate

Start with [release notes](RELEASE_NOTES.md), [QA](QA_REPORT.md) and [known issues](KNOWN_ISSUES.md). Use Pestilentia > Alpha > Windows player for the three-scene non-development build and Windows development for lab access. Output is Builds/Alpha/Player or Builds/Alpha/Development. The tested isolated copy writes the same paths beneath Builds/Phase02Check. Use Tools/PackageAlpha.ps1 from the repository root to assemble an unused output directory. No package changes. The ordinary Editor play environment retains its prior company and save location. Player builds use Pestilentia Project / PESTILENTIA. No new phase is scheduled.


## Phase 14 | Historical handoff

The maintained Windows build command targets Builds/Phase14/Player at version 0.2.0-alpha. The historical Alpha package and packaging script refer to 0.1.0. Keep these separate. The post-Alpha project uses the same Unity, URP and Input System versions. See [Phase 14](PHASE_14.md) and [QA](QA_REPORT.md) for remaining validation. No public release or distribution is authorized.
