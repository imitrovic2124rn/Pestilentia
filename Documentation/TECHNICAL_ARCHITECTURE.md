# PESTILENTIA | Technical architecture

## Phase 18 | Campaign and ecology

RoutePlan derives a dependency graph from a signed seed and stable variant code. Journey keeps completion order and tracking. Voyage checks generated sources against a disposable Progression. EcologicalEncounterDirector chooses initial habitat candidates. Population and Ecosystem still own life cycles and the simulation clock. See [the handoff](PHASE_18.md).

## Phase 17 | Local Beta 2

SpatialLayout and LevelGraph generate versioned terrain. WorldGenerationProfile provides passage weights, repeat penalty, descent and species preferences. Expedition expands the objective table only for the new layout. Voyage owns gates, tuning and projected map controls. Journey persists discoveries and milestones. FieldResearch supplies confirmed observations. See [terrain](WORLD_DEPTH_ARCHITECTURE.md), [chart](NAVIGATION_MAP_DESIGN.md) and [saves](SAVE_SYSTEM.md).

## Phase 16 | Beta

[Scanner ownership and animation](SCANNER_ARCHITECTURE.md) and [terrain rendering](ENVIRONMENT_OVERHAUL.md) describe the runtime changes. LevelGraph version 2 drives both the walkable strip and actor routing. PlayerEvolution owns a private profile clone. World instances own weathered materials and sky resources. AlphaBuild.Player remains the batch entry point for the three-scene beta. ProbeBuild alone sets PESTILENTIA_PLAYER_TEST.

## Phase 15 | Resident model and ownership

FlightDeck holds the confirmed seed across the film. Departure uses the saved journey on restore. EquipmentRack instances select world depth through a renderer property. The inspection lens isolates layer 31. RetroView excludes layer 30 used by Specimen. Each specimen owns its camera, private render target and uncached meshes. Cached meshes and pigment textures belong to Population. Closing the archive or replacing the player releases its preview.

CreatureRig builds both the live and study models. Only live actors bind [anatomical targets](CREATURE_ANATOMY.md). CanopyRoute handles a reversible local climb. HuntCircle reads nearby living peers. FoodCycle debits the existing resource ledger. WorldGenerationCoordinator continues to own the simulation lifecycle and development controls.

## Confirmed constraints

Target Unity, URP, C# and Windows PC. Favor small reusable components, independently testable rules, explicit responsibilities and data-driven tuning. Use ScriptableObjects where useful. Preserve earlier behavior and avoid monolithic managers, excessive singletons, speculative optimization and unnecessary dependencies. See the [baseline](PROJECT_CONTEXT.md).

## Phase 02 implementation

Original assets live in Assets/_Pestilentia. Scripts/Core owns a scene-local SceneEntry, Simulation and SceneLoader. Bootstrap loads Test_Chamber asynchronously in single mode. Opening the chamber directly creates the same local services. A guard rejects duplicate entries and resets at subsystem registration. Teardown restores normal time. Pause preserves the chosen speed, including slider changes while paused.

Scripts/Debugging contains a development-only panel attached when Debug.isDebugBuild is true. It owns a cloned Development action map, restores cursor state on close and samples unscaled timing. DrawSections accepts additional IMGUI contributors. F6 swaps between two fixed observation poses. The serialized Settings/PestilentiaInputActions asset is authoritative for this scene. The template project-wide actions remain intact for existing users. Player and UI maps declare future controls only.

Scripts/Editor provides scene creation, navigation and read-only validation. Set Up Foundation creates missing assets only, fills vacant user layers, supplies the existing PC URP asset as a missing graphics fallback and orders the three scenes ahead of existing build entries. Preserve quality overrides. Re-running setup leaves authored scenes and materials intact. Tests use Editor folders and batch entry points without additional assemblies or dependencies.

### Collision policy

Static chamber cubes use Environment with BoxCollider and no Rigidbody. Leave the existing all-enabled physics matrix unchanged until actors exist. Reserve Player and Creature for solid actors against Environment and each other. Future Projectile queries should include those three layers and exclude the firing owner. Interactable supports targeted use queries. Trigger volumes use overlap callbacks. Pickup uses solid raycast colliders for explicit E collection. The player capsule can contact these objects. Keep loose supplies out of narrow walkways. Verify each pair when implemented before disabling global interactions.

## Future implementation proposals | Approval required

All boundaries below describe future work. Introduce each boundary when its phase needs it.

### Organization and lifetime

Group runtime code by feature under Pestilentia namespaces. Keep editor utilities outside player builds. Add assembly definitions only to enforce a meaningful dependency boundary.

A scene entry component wires serialized references, starts a session and releases subscriptions on teardown. It delegates rules to feature owners. Keep calculations in plain C# where possible. Unity components adapt input, physics, audio and presentation. Create fresh runtime state for each session and separate region lifetime from persistent player state.

### Ownership and relationships

| System | Owns and exchanges |
| --- | --- |
| Camera and player input | Translate existing action maps into movement, look and action intent. Apply view rotation and presentation effects separately from movement rules. |
| First-person movement | Resolve intent, collision and current capability modifiers into motion. Expose actual velocity and grounding to camera and weapon presentation. |
| Weapons and gunplay | Validate fire intent, cadence and ammunition. Resolve hits through physics and submit damage requests. Publish firing cues for perception. |
| Health and damage | Resolve damage, resistance and death once per transition. Notify visuals, organism behavior and progression of outcomes. |
| Inventory and equipment | Own item counts, equipped slots and consumption. Supply available tools and modifiers to actions. |
| Procedural generation | Convert seed and progression constraints into a finite region plan. Validate connectivity and required placements before spawning. |
| Environmental hazards | Track local conditions and exposure. Send damage requests and environmental signals to perception and adaptation. |
| Autonomous creature AI | Choose goals from needs, sensed evidence and territory. Request movement or attacks through available capabilities. |
| Creature perception | Filter nearby sights, sounds and hazards into time-limited observations. Avoid global knowledge of the player. |
| Predator-prey relationships | Evaluate species diet, threat and competition data against observed candidates. Return ranked opportunities to AI. |
| Behavioral states | Execute feeding, hunting, fleeing, defending and searching. Handle interruption, lost targets and return to rest. |
| Ecosystem simulation | Advance resource availability, population state and environmental pressures independently of player actions. Reconcile distant and active entities. |
| Biological resource collection | Validate a harvest, transfer samples to inventory and deplete the source only on success. |
| Mutations | Define prerequisites, benefits, costs and incompatibilities. Supply modifiers to affected systems. |
| Player evolution and adaptation | Track exposure and sample use. Resolve eligible changes and recompute active capabilities from mutation and equipment state. |
| Assimilation progression | Record consequential adaptations and sustained biological choices. Expose progression facts to narrative rules. |
| Narrative progression | Evaluate discoveries, equipment and assimilation history to unlock milestones, regions and outcomes. |
| Save and load | Serialize versioned snapshots using stable IDs, region seed, generation version, world changes and player history. Restore dependencies before resuming ticks. |
| Development and debugging | Inspect seeds, navigation, perception, state changes and frame costs through read-only diagnostics. Isolate test controls from release builds. |

### Communication and data

Use direct calls for requests requiring a result and scoped C# events for completed facts. The owner validates each change. For example, a harvest first reserves the source, attempts inventory insertion and releases the reservation on failure. Only a successful transfer publishes a collection event. Later consumption may trigger adaptation. UI observers never apply rewards.

Author weapon, species, biome and mutation definitions as shared ScriptableObjects with stable identifiers. Validate duplicate IDs, missing references and invalid ranges in editor checks. Keep ammunition, hunger, exposure and cooldowns in runtime instances. Save IDs and state, avoiding scene references. Test round trips, missing definitions and incompatible generation versions before promising save compatibility.

### Performance and verification

- Keep aiming and motion responsive per frame. Budget perception queries separately, stagger updates and measure close-range reaction delays.
- Profile CPU, GPU, allocations and frame times in a Windows build. Reduced pixel count leaves simulation and draw submission costs to measure independently.
- Test rule transitions with controlled clocks and seeded inputs. Use Play Mode for scene wiring, collision and lifecycle tests. Verify Windows quality overrides before diagnosing URP issues.
- Guard against unreachable seeds with bounded retries and a validated fallback. Test resource depletion and entity identity across activation boundaries to prevent duplicated prey or lost progression items.


## Phase 03 | Rendering implementation

Unity 6000.7.1f1 uses URP 17.7.0 with PC render scale 1 and MSAA 1. The existing renderer and Render Graph configuration remain unchanged. Scripts/Rendering/RetroView owns a single point-filtered ARGB32 world RenderTexture with depth. It derives width from display aspect, rounds to a whole pixel and caps height at the display height. LateUpdate handles window and fullscreen changes. Integer mode centers the largest whole multiple with black borders.

The world camera renders scene geometry once. A display camera with an empty culling mask clears the backbuffer. A low sorting order Screen Space Overlay RawImage draws the target through Art/Shaders/Signal.shader. Its single presentation pass samples internal pixel centers, adjusts exposure and display-space color, tints shadows and highlights, adds optional vignette and static grain, then applies ordered 4 by 4 Bayer thresholds and optional quantization. The four-swatch luminance ramp supersedes per-channel levels. With quantization off, dithering can still add a small independent offset. The pattern is indexed by internal pixel coordinates. There is no motion distortion, temporal jitter or volumetric pass.

URP Lit surfaces receive scene exponential-squared fog. One active world view owns scene fog settings. Keep screen menus and text on overlay canvases above sorting order -30000. Put intentionally pixelated UI in world space. Future weapon rendering must share the world target before presentation. IMGUI diagnostics stay at display scale.

Settings are runtime clones of RetroRenderProfile assets. Profile switching replaces the clone. Bypass releases the target, disables presentation and restores native camera AA and scene fog. Disabling the view also destroys its private material and output hierarchy. A target is reused until the dimensions change or its GPU resource is lost. The shader runs at output resolution, so output fill cost remains even on Extreme. Profile the clear camera, UI overdraw and shader on target hardware before tuning.

Scripts/Editor/RetroSetup owns scene wiring and validation. VisualLab and SurfaceLibrary create authored arrangements and original texture assets in the Editor. Tests/PlayMode/Editor/RenderChecks exercises the camera and presentation shader with explicit offscreen captures. These captures exclude overlay UI. StartupChecks tests scene transitions and Phase 02 controls.

## Phase 04 | Human locomotion

SceneEntry instantiates Prefabs/Player/Player.prefab once after Simulation resumes. It supplies the existing action asset, scene camera, ordered PlayerSpawnPoint array and optional developer panel. Runtime hierarchy is Player > CameraRoot > ViewEffectsRoot > Main Camera > WeaponMount. The camera is scene-owned at authoring time so each scene retains its RetroView profile and station references. The empty mount moves under that camera at startup. There is one CharacterController and no dynamic Rigidbody.

PlayerController reads the Player map and UI Cancel, controls cursor capture and gates movement during pause, focus loss and flight. PlayerLook owns body yaw and CameraRoot pitch. Use Look.Aim.position and Look.Aim.forward for stable future aim. Mouse sensitivity defaults to 0.1 degrees per delta unit with an 87 degree pitch limit. Inversion and smoothing are optional. PlayerViewEffects applies cosmetic offsets below the aim transform. Vertical FOV blends from 75 to 80 degrees when sprinting. Reduced motion suppresses view offsets, tilt and sprint expansion. Set individual amplitudes to zero to disable bob, breathing, tilt, stair softening and landing compression. Crouch height still follows the capsule.

PlayerMotor subdivides simulation time into steps of at most 1/90 second. It clamps input magnitude, rotates by body yaw, approaches the desired horizontal velocity and integrates gravity with average vertical speed. Launch speed is the square root of twice the absolute gravity times jump height. A fresh downward sphere cast checks support. A short ray distinguishes tread tops from steep contact normals. Snap only extends downward reach when leaving supported ground without jumping. Crouching anchors the capsule base and tests the entire upper extension before growing.

| Human_Default | Baseline |
| --- | --- |
| Standing and crouching capsule | 1.85 and 1.20 m high, radius 0.35 m |
| Standing and crouching eyes | 1.68 and 1.04 m |
| Walk, sprint, crouch | 4.8, 8 and 2.5 m/s |
| Acceleration, braking, air | 35, 40 and 12 m/s² |
| Jump and gravity | 1.15 m and -24 m/s² |
| Coyote and buffer | 0.10 and 0.12 seconds |
| Step, downward snap, slope limit | 0.30 m, 0.25 m and 48 degrees |

Idle, Walking, Sprinting, Crouching, Jumping and Falling describe resolved movement. IsCrouching remains available in air. Subscribe to PlayerMotor.Changed and unsubscribe on teardown. MovementSample reports jump, landing, ground-distance footstep, sprint start/end and crouch entry/exit with position, speed, state, available surface collider and landing impact. No audio or AI is triggered.

Human_Default is cloned per player. SetModifier(source, factor) replaces a source contribution. SetModifier(source, null) removes it. Independent speed, jump, gravity, air, acceleration and impact factors multiply on change. Future adaptation or equipment owners should retain stable keys, remove expired effects and reconstruct persistent factors from saved decisions. Respawning clears locomotion history and preserves tuning and registered factors. Scene reload creates a new instance.

Place spawn transforms just above solid surfaces, yaw facing the course. Assign them to SceneEntry in priority order. Respawn checks a full standing capsule against Default, Environment, Interactable and Creature and skips blocked starts. The recovery threshold defaults to world Y -10 in development. The nursery uses a simple collision bed. Detailed biological growth is decorative. The stair approach adds regular treads over the original steps because the deck covered two risers.

## Phase 05 | Human arsenal

### Composition and authoring

The Player prefab carries PlayerWeaponController. PlayerController supplies the existing Player map and panel after mounting the scene camera. The weapon controller caches actions, creates one WeaponInstance and one inactive model per slot, activates one model and uses scaled simulation time in LateUpdate after movement. The F1 overlay blocks weapon input. Pause and free flight freeze weapon time. Releasing the trigger after pause or overlay use prevents unintended resumed fire. Focus applies a removable speed factor through PlayerMotor and a vertical zoom request through PlayerViewEffects.

To add a weapon, create a Pestilentia/Weapon asset with a unique ID. Configure identity, mode, range, damage per pellet, capacity and reserve limits, RPM, reload timing, equip timing, spread, focus, recoil, sound cues, noise and effect strengths. Use a solid hit mask excluding Player. Supply a camera-local prefab with Frame, Action, Ammo and Muzzle children and an optional inactive Flare under Muzzle. Author mesh pivots relative to the weapon root and place Muzzle at the bore. Add the asset to the prefab loadout in slot order. Bind WeaponN on the Player map for direct selection. Wheel selection uses loadout length. Existing modes are reusable. Additional mechanical behaviors require corresponding simulation and pose rules. ArmoryArt is the Editor mesh builder for the initial designs.

### Rules and presentation

WeaponInstance owns mutable ammunition, tuning and time deadlines. Draw enters Equipping, then Ready. Fire spends one loaded round before resolving any pellets. A held automatic trigger advances absolute deadlines by 60/RPM with a bounded 250 ms catch-up after stalls. Semi and pump modes require a new press. Pump shots transition through Cycling. R during equip or cooldown queues a reload. A magazine transfers the smaller of missing capacity and remaining reserve on completion. Each pump reload interval transfers one shell. A legal shot interrupts a partial shell load without credit for unfinished time. Switching cancels pending reload, holsters the active instance, then draws the latest requested slot. Already committed ammunition stays with its instance. Infinite ammo and refill are explicit development exceptions.

WeaponViewmodel animates the slide, charging handle, pump, detachable magazine and shell using the same progress clock. It inherits the player camera step phase and uses mouse delta for cosmetic lag. Wall proximity lowers the model. Instrument.shader renders the beveled meshes in a reserved near-depth band with perspective preserved. This keeps the models in the same low-resolution target without an extra camera or listener. This shader is for camera-mounted meshes only. Brief mesh flares and a 384-particle world-space buffer bound the effects cost. Reduced motion also reduces flash. No shell rigidbodies or persistent decals are created.

### Hits, feedback and future consumers

The aim ray starts at PlayerLook.Aim. Recovering angular recoil is added independently of mouse orientation. The view follows recoil plus a short cosmetic impulse. The cone uses movement, airborne state, focus and transient bloom. Each pellet samples a separate disk offset. Eye-to-muzzle and muzzle-to-destination casts check intervening solids using a stable gameplay muzzle. Trigger volumes and the player layer are excluded. HitInfo contains point, normal, direction, collider, weapon, damage, source and surface. Each resolved ray calls the nearest parent IDamageable once. PracticeTarget records accepted hit totals and last hit, can disable at a positive threshold and supports reset. ImpactSurface selects metal sparks, concrete dust, organic fragments or generic feedback.

Subscribe to Fired for position, ID, simulation timestamp and gameplay noise, and Impacted for hit data. Future perception may consume these signals independently of playback. Subscribe and unsubscribe with the owner lifetime. AudioCue carries the cue and position. WeaponDefinition provides optional clips for fire, dry fire, magazine removal and insertion, cycling, individual shell insertion, equip and impact. The initial AudioSource plays local one-shots only when assigned. Production still needs original mechanical recordings for all three guns and distinct surface impacts. No audio was synthesized or downloaded.

The native-resolution HUD derives reticle radius from angular spread and vertical FOV, with a minimum visible size. The hitmarker responds to confirmed receivers. The F1 section exposes tuning on the current instance, ammunition cheats, focus, shot time, hit counters, reset, reduced flash and a bounded 32-point hit visualization. The range and its extra spawn are part of Test_Chamber. The movement course remains in place.

## Phase 06 | Survival and use

### Damage ownership

Health is the per-entity IDamageable implementation. Give an organism, plate or destructible a Health and put hit colliders on it or its children. It needs no player, camera, input, suit or weapon. DamageInfo carries amount, type, source object, instigator, point, travel direction, normal, identifier and suit bypass. Each pellet resolves one result after both obstruction tests. Only positive HP loss confirms a hit. Physical impacts can still appear on immune or dead plates. F1 target reset restores the same entities.

1. Reject invalid amounts and categories, disabled receivers, re-entry during processing, dead targets, rejection flags and active timed protection. Timers use scaled time.
2. Find the first authored resistance for the category. Add per-instance contributions keyed by provider, replace repeated keys and clamp the total to [0,1]. Pass null to Modify to remove a key. Full resistance rejects the hit. The seven categories are kinetic, impact, biological, corrosive, thermal, toxic and environmental.
3. Multiply the request by one minus resistance. Optional SuitIntegrity absorbs up to the lesser of remaining damage times category protection times current integrity fraction and integrity divided by wear. Subtract absorbed times wear once. Default wear is 1.5. Intact kinetic, biological, corrosive, thermal and toxic fractions are 20%, 25%, 40%, 30% and 50%. Impact and generic environment have no suit reduction.
4. Clamp loss to available HP. DamageResult reports requested, applied, prevented (request minus actual HP loss, including overkill), absorbed, remaining, rejection and kill. Publish health and damage events, then clear conditions and signal death once. Conventional healing caps at maximum and cannot resurrect. ResetLife starts a new life generation.

Human_Survival_Default stores the tuning and optional clips. Runtime counters live on the instance. Exposure additions multiply by one minus exposure resistance and one minus current suit seal (60% at full integrity). Removal bypasses both. Defaults span 0–100 with elevated, significant and critical bands at 25, 50 and 75. Changes notify the HUD. No decay, automatic mutation or persistent progression occurs.

### Environment and effects

Give EnvironmentalHazard one trigger box and kinematic body, a recipient mask, category, damage type, amounts, optional exposure gate, interval, immediate-entry flag, suit flag and exit cleanup. Align a visible surface with the volume. Enter and stay callbacks share a scaled fixed-time deadline per Health and life. A set tracks child colliders. Independent volumes combine. Only contact callbacks apply ticks. Exit removes the last contact, missed exits age out and disable clears registrations. The cloud adds exposure before checking the 50-point toxic gate. Damage protection does not block exposure.

StatusEffects refreshes duration and intensity for the same condition and source while preserving tick phase. Separate sources coexist. Each entry expires in scaled fixed steps or can be explicitly removed. Corroding, poisoned and exposed are contact markers with pulse events. Only the hazard owns damage, so a pulse never repeats its damage. Death and respawn clear markers. Landing uses the motor's reported downward impact including movement modifiers. Excess above 11 m/s costs 7 HP per m/s capped at 120 before impact resistance.

### Use, presentation and reset

PlayerSurvival samples the view ray up to 2.5 m using the first solid hit, including cover. Interaction.Detect resolves IInteractable up the hierarchy. Prompt checks eligibility and Use revalidates on a press edge. Disabled, distant and occluded objects cannot be used from the camera. SecurityDoor keeps a stationary reader while the collidable leaf moves. A player or creature in the closing volume reverses the leaf. SupplyCase enables authored contents once. ResearchTerminal displays local text and Escape dismisses it. The world continues while reading.

Duplicate a prefab under Prefabs/Interactables, retain a solid Pickup collider and ResourcePickup, set Kind, Amount and Label, fit the collider and build a recognizable silhouette using world materials. The weapon instrument shader reserves near depth and must stay off world models. Each Resource value identifies one supply type. Ammunition resolves M7, K12 and S4 by definition ID. Add any new kind to the receiver, debug prefab list and tests. Any useful transfer consumes the whole item. Zero transfer leaves it. Samples are a session counter.

SurvivalHud caches vital readouts on events and draws after the retro pass alongside the weapon overlay. Reduced flash or motion suppresses edge tint. Optional audio slots await authorized damage, suit damage, low health, seal failure, healing, collection, exposure escalation, door, terminal and death clips. Silence is intentional when unassigned.

Death gates movement, interaction and weapon simulation and releases capture. Respawn reuses PlayerController, the camera and a clear spawn. It restores posture, view, controls, play state, maximum HP, configured suit and exposure, clears timers and weapon actions and by default restores starting ammunition. Disable RestoreAmmo to keep counts. Samples and consumed supplies persist until scene reload. Reset survival also clears samples. F5 reloads all fixtures.

Future creature definitions can supply natural resistance and consume damage, death and status events without PlayerSurvival. Future assimilation can supply keyed resistance changes, health limits, regeneration, exposure response, movement factors and altered reliance on suit protection. Keep permanent decisions separate from temporary HP, equipment wear, reversible exposure and timed conditions.


## Phase 07 | Spore Hollows

### Data and generation

WorldGenerationCoordinator lives beside SceneEntry in Procedural_World. SceneEntry owns the existing simulation, input actions, panel and player factory. WorldSetup creates the development assets and registers the scene after existing build entries. The scene has one tagged camera using the existing RetroView and its presentation pass. The biome supplies setup-time ambient light, sun and render profile, plus runtime materials, pickup prefabs and allowed hazard categories. World settings live under Assets/_Pestilentia/Settings. No extra packages, global random state, permanent world services or saved previews are required.

| Profile | Default seed | Regions | Main nodes | Maximum branch depth |
| --- | ---: | ---: | ---: | ---: |
| DEVELOPMENT_SMALL | 182 | 6–8 | 5 | 2 |
| EXPLORATION_STANDARD | 7843 | 10–16 | 8 | 3 |
| STRESS_TEST | 34917 | 25–40 | 17 | 4 |

Generation version 1 uses signed 32-bit seeds. Stream mixes seed, attempt, channel and local index with unsigned integer arithmetic. Separate streams handle topology, layout, resources, risk, decorations, habitats, chambers, tunnels and fine geometry. The random seed button picks an integer outside these sequences. Given the same version, profile, biome, seed and runtime, the ordered nodes, links, sites and anchors reproduce. Physics cooking, object instance IDs, frame timings and pixel output are outside this guarantee. Keep the version with any reported seed. Bump it for incompatible rule changes. There is no saved world state.

1. **Topology** creates a main chain first, heading north with optional lateral bends. The first and last links point north. Optional locations grow outward through unused cardinal neighbors. BranchChance biases new roots versus extensions. OptionalChance controls continuation after the minimum. Loops reconnect spatial neighbors without bypassing the start or adding another exit. IDs below Main form the ordered route. Every other node must link back to a lower depth. Traversal never requires consuming a supply.
2. **SpatialLayout** reserves one cell per region with pitch equal to twice the largest radius plus separation. It chooses radii, shape, elevation and connection width. Cardinal neighbors share an exclusive passage strip. Each Link.Path goes from center to mouth, across eight laterally curved segments to the opposite mouth and on to the next center. The main entry, narrow passages, clearings, optional caves and high chambers use different shell and roof rules.
3. **Placement** assigns the recorder, open capsule and two supplies at fixed safe offsets. It reserves a gate in the last chamber. Other sites use bounded quadrant sampling on the flat interior with separation checks against the center lanes, neighboring objects and habitat anchors. Cache supplies are samples or repair cartridges on debris. Medical supplies and pistol rounds stay at the capsule. Risk, clearing and optional locations can take a visible acid pool, cloud, contact growth or heat vent. Each uses the Phase 06 EnvironmentalHazard rules. No forced exposure is budgeted.
4. **HollowGeometry and StoneMesh** generate triangle fans with an irregular perimeter, sloped ground margins, layered walls, open or covered tunnel sections and shared mouth vertices. HollowContent builds the damaged shell, field recorder, rib clusters, fungal landmarks, spires, living seam, warning forms and static motes. Flat normals and world-projected UVs keep the restricted pixel materials legible. Three combined meshes separate terrain, solid formations and noncolliding detail. Two mesh colliders handle static solids. Interactions and triggers retain their own simple colliders.
5. **GenerationValidator** checks profile bounds, IDs, start and exit uniqueness, branch parentage, edge uniqueness, endpoints, separations, passage grade, lanes, supply eligibility and anchor separation. Plan attempts are bounded. The last recovery attempt uses a straight, level, loop-free main route with optional side locations and the same validation. Invalid profile ranges fail immediately. After construction, physics checks use the movement settings, synchronized colliders, floor raycasts and standing capsules sampled at most 0.32 m apart. They cover every link, spawn, supply and terminal approaches, exit and anchors. Hits must meet floor tolerance and slope limits. No jump or crouch is required. A physical failure leaves play disabled and reports the stage and sample for diagnosis.

### Lifetime and inspection

Generation runs synchronously on the main thread. UI requests are deferred to Update and only one request can be pending. The state advances through planning, geometry, content, validation and ready or failed. The old root is disabled immediately and destroyed with its owned meshes. Existing hazard contacts are cleared on disable. A standing player is created only after validation, then reused on later successful generations. Camera, movement and survival reset through the existing respawn path. A failed request retains diagnostics. F1 can retry or F5 can return to the chamber. No background streaming occurs.

RegionTracker maps position to the nearest horizontal region center, keeping the current choice until a competitor is 1.6 m closer. This splits passages near their midpoint with hysteresis. Entered and Exited publish actual node transitions. RegionNode exposes identity, shape, spatial envelope, neighbors, content sites and potential habitat positions. Crossing anchors mark mouths. Small, large, nest, shelter and resource sites are clearance-tested opportunities only. Bounds are coarse planning envelopes. Link polylines are validated walk samples, not a navigation mesh. Future navigation must account for different body sizes and access policies.

RegionExit consumes the existing E action at the lower fissure. It records scaled elapsed time once per generated session and displays local survey feedback. Pausing stops the timer. Debug jumps do not prove completion by walking. F1 can repeat the same world, generate another, validate, copy diagnostics, jump between regions or draw the live graph. The graph projects real positions and paths with no extra camera. Scene gizmos include the spawn, endpoints, bounds, anchor and hazard radii, and any failed physical sample. Performance figures include placement planning in the content column. Object counts cover the generated root and direct children, excluding pickup model descendants, player, scene services and camera. Triangle counts cover generated mesh batches only.

## Phase 08 | Biome presentation and habitat data

The version 1 layout remains authoritative. BiomeDefinition in Settings/Spore_Hollows stores the shared palette, cluster density, environment tier, ordered RegionAtmosphere entries and optional ambience. GenerationValidator checks palette and zone assignments. RegionAtmosphere.For resolves role and sites to an archetype. WorldGenerationCoordinator ties BiomePresentation to the generated session and its RegionTracker. The presentation releases its region subscription on teardown.

HollowGeometry records inward-facing wall supports during construction. HollowForms and HollowRelief build faceted geometry for crowns, colonies, mineral structures, arches, septa, wreckage and hazard outlines. StoneMesh combines surfaces by material. Solid formations and terrain retain mesh collision. Small optional sheets and dust have no colliders. HollowDressing uses independent streams 86 for wall supports and 87 for floor satellites. It filters by normal and height, applies zone colony bias, avoids central axes and rejects conflicts with other sites and habitat reservations. Optional density changes replace the decorative mesh without rerolling anchors, sites, topology or physics. The generated root owns runtime meshes. Shared material assets survive regeneration.

The procedural scene serializes exponential squared fog to retain player shader variants. RetroView applies smoothed regional tint and density on top of Hollow_Mist (base 0.048). The region multiplier includes a seeded factor of 0.94 to 1.06. Shader property blocks control pulse motion and light emission. One world-space dust emitter follows the view. Performance, Balanced and Atmospheric allow up to 42, 116 and 210 motes and one, two and three unshadowed regional accent lights respectively, in addition to the capsule light. Hazard warning geometry remains independent of this budget. Two looping sources can crossfade resonance, organic, weave, release, membrane, pool and machinery beds. All seven clip references are empty. No sound assets are required to play.

For later organism work read BiomePresentation.Zone(node).Cover together with node bounds, adjacent links, resource and hazard sites, and validated anchor category, world position and clearance radius. Cover describes intended environmental character. Check actual line of sight and per-body clearance at use time. Anchors reserve space and do not establish occupancy or a navigation mesh. Discard references when replacing a generated session.

### Reproduction and costs

Run Unity 6000.7.1f1 in batch mode against a closed copy with -executeMethod Pestilentia.Tests.WorldChecks.Run, then Pestilentia.Tests.StartupChecks.Run in a separate invocation. Let each runner exit after Play Mode. Do not add -quit to these asynchronous checks. Use the development player for visual review. The test build starts Procedural_World before other enabled scenes.

Windows development player, Direct3D 12, RTX 4060 Laptop, 1280 × 720 output and 480 × 270 internal, VSync off. Each stationary Crownspire sample used 40 warm-up frames and 150 timed frames in an instrumented build. Triangle counts cover generated meshes across the level. They are independent of how many are visible.

| Profile and seed | Tier | Clusters | Triangles | Mean frame time |
| --- | --- | ---: | ---: | ---: |
| Standard 7843 | Performance | 74 | 137745 | 1.13 ms |
| Standard 7843 | Balanced | 213 | 165961 | 1.29 ms |
| Standard 7843 | Atmospheric | 366 | 202143 | 1.32 ms |
| Stress 34917 | Performance | 214 | 494007 | 1.37 ms |
| Stress 34917 | Balanced | 696 | 595835 | 1.34 ms |
| Stress 34917 | Atmospheric | 1226 | 710561 | 1.35 ms |

Balanced generation took 61.7 ms for small 182, 173.1 ms for standard 7843, 125.3 ms for standard -885 and 335.1 ms for stress 34917. Generation is synchronous and can visibly pause play. These short samples cannot establish worst-case traversal performance, a reliable ranking of tiers or low-end hardware targets.

## Phase 09 | Individual intelligence

### Construction and lifetime

WorldGenerationCoordinator creates Population after static validation, player initialization and biome presentation. It disposes subscriptions before deactivating the old root. CreatureDefinition assets in Resources/Fauna provide the shared defaults. Stream 102 picks spawn candidates, 101 assigns individual boldness and curiosity, and 105 drives local movement. Identifiers are session-local and assigned in deterministic spawn order. Changing a species definition or layout can change assignments. The ordinary target is eight Skitters, two hunters, two grazers and four Drifters. A bounded search can leave slots empty. Failed candidates never fall back to the landing.

Each room supplies a cover type and non-crossing habitat anchor. Two distribution passes prefer separate rooms before sharing one. Reject unsuitable cover, center lanes, nearby sites, occupied volumes and invalid ground or flight clearance. The sandbox fixes five room assignments on standard 7843 and adds off-axis mineral blinds to break sight. Other seeds use ordinary habitat placement. There is one registry per generated world. Its 48-entry ceiling includes corpses and development spawns. Session disposal releases generated meshes, listeners, navigation queues and the root hierarchy. Generated rigs reuse meshes and materials by species and joint index.

### Decision cycle

CreatureMind keeps per-body needs and expiring position samples. Hunger rises 0.013 per second and active fatigue rises 0.017 per second by default. Rest recovers 0.14 per second. Fear dissipates at 0.13 per second. Alarm, perceived danger and injury raise it. Aggression moves toward its species baseline and rises with intrusion or prey contact. Traits scale fear and curiosity within narrow seeded bounds. Each decision compares eligible utilities with a 0.09 current-action bonus. For example feeding starts at 0.24 plus 0.91 times hunger. Fleeing starts at 3 plus fear. Ordinary choices respect a 0.8 s commitment while emergencies and invalidated actions can interrupt. A committed attack has a separate lock and retreat or leash return can override it. The inspector reads the actual score array and rejection strings. A locked action can differ from the top score.

CreatureSenses checks relationships, field angle, range, near sense and line of sight. Each observation updates a snapshot. Search uses the snapshot and three bounded offsets. The previous body transform does not supply a live pursuit point after contact breaks. PlayerMotor.Changed, Fired and Impacted events and local movement and attacks supply sound events. Strength falls with distance divided by hearing range. Occlusion attenuates it. Loud stimuli and damage request a decision on the next simulation update. All voices are optional. Aerial and ground feeding points reference local fan colonies. A meal starts at one unit, recovers 0.009 per second and transfers at most 0.19 per second to a nearby compatible feeder. Consumption clamps to the remaining amount.

### Movement, damage and cost

The package manifest has no AI Navigation dependency. Ground actors queue the existing validated link samples for inter-room exploration or patrol, checking portal width against diameter. Direct local goals use terrain rays, clearance probes and bounded alternative headings. Flights use a separate three-dimensional steering branch with height limits, a chamber boundary and vertical alternatives. Both avoid nearby agents and hazards. Movement subdivides long frames for collision checks. A blocked goal triggers a local retry without teleportation. This is local steering with a connected passage graph. It cannot guarantee a globally optimal path or find an arbitrary route around every concavity.

Each body has one Creature-layer capsule, Health, BiologicalExposure and status processing. The capsule receives existing weapon hits and environmental triggers. Physics.IgnoreCollision on each player pair prevents a creature from permanently sealing a route. Local steering yields to the player. Static route checks exclude moving bodies while weapon and interaction queries retain Creature. A timed strike stores a target, heading and cooldown. Its active window checks distance, arc, life and solid cover and spends at most one hit through DamageInfo. Death cancels combat, disables the collider and preserves the rig, identity, death time and position. No damage-zone multiplication or ragdoll simulation is used.

Population staggers decisions by seed, doubles intervals past 35 m from the camera and updates distant poses at roughly 10 Hz. Navigation and needs continue. The F1 elapsed-time average covers the population tick and excludes rendering, independent physics callbacks and world generation. The initial instrumented Windows sandbox reported about 0.067 ms at one sample with ten residents on an RTX 4060 Laptop system. The hidden window did not provide a usable display frame. Treat this as a CPU timing sample only. Neither a frame-rate guarantee nor a population budget has been established.

### Verification

For each runner use a fresh batch invocation with -executeMethod Pestilentia.Tests.NAME.Run, substituting CreatureChecks, SandboxChecks, WorldChecks or StartupChecks for NAME. Omit -quit and let the runner exit. SandboxChecks writes camera readings under Logs/Residents in its test project. The development build command is Pestilentia.Editor.FaunaSetup.Build. No generative art or audio service and no additional Unity package is needed.

## Phase 10 | Ecosystem integration

The [ecosystem design](ECOSYSTEM_DESIGN.md) describes the simulation, history and controls. Population owns one Ecosystem per generated session. FoodCycle and Dispersal implement its resource and movement operations. Creature remains the owner of health and physical motion. EcosystemProfile holds the regional and dietary defaults, while CreatureDefinition supplies the relation table and phenotype. EcosystemSetup registers the lab, creates absent profiles and provides the Windows build menu.

Use EcologyClock for simulated elapsed time, the existing simulation pause for application pause and Time.realtimeSinceStartupAsDouble for instrumentation. The clock runs bounded fixed increments, including individual steering and combat. Independent Unity trigger callbacks follow Unity physics time. No second population represents unseen regions. Static geometry validation remains separate from live traffic.

Use Pestilentia.Tests.EcosystemChecks.Run in a fresh batch-mode Editor process without -quit. Run CreatureChecks, SandboxChecks, WorldChecks and StartupChecks in separate instances as in Phase 09. Test exports are written to Logs/Ecosystem inside the test copy. F1 exports use Application.persistentDataPath. The live controls operate on session data and leave ScriptableObject assets intact. Profile selection is applied on regeneration.

## Phase 11 | One expedition, replaceable bodies

PlayerController initializes PlayerEvolution after PlayerSurvival and before Population seeds its sites. The existing Player action map owns five new actions. PlayerController remains responsible for capture, pause and movement. Analysis uses its modal gate. The weapon controller suppresses input during scanning. Health and the motor remain authoritative.

Resources/Evolution/FieldKit references separate MutationDefinition and BiologicalSample assets. Progression owns serializable quantities, scan and analysis flags, observed species/action pairs, ordered contributions, stage history, fuel, slots and cooldowns. A subsystem-registration reset bounds the single local expedition to a session. It holds no scene objects. Rebind reapplies the same modifier keys and clears the local scan, dash, echo and spore field. Disposal releases event subscriptions and generated meshes. This design assumes one local astronaut and stable enum ordinals. A future disk format would need explicit IDs and migration.

FieldResearch reads current residents, formations, cast transforms and Meal stocks, with range, aim and solid line tests. Integration checks research, quantities including repeated ingredients, thresholds, categories, prerequisites, bidirectional exclusions, valid gameplay state and consent before writing. The developer loadout is a separate path. The profile order controls floating point evaluation. Health, capacity, resistances and affinity sum. Movement, impact scaling, noise and recovery multiply. Conditional synergies enter the same pass. Scale factors clamp to 0.5–1.65, adaptation resistance to −0.35–0.65, and invalid numbers fall back to neutral. Health combines keyed resistance with base protection before suit processing. Negative resistance permits a bounded vulnerability. Exposure applies its separate modifier before suit sealing. Weapon focus and other temporary motor entries retain their own keys.

BiologicalAbilities drives scaled timers and healing. Dash substitutes a capped horizontal displacement inside existing CharacterController substeps. It preserves gravity and never stores burst velocity in the walking drive. Echo projects only moving, visible contacts. One bounded cloud tests local distance and cover. EcologicalIdentity contributes only after the normal sight test. See [evolution design](EVOLUTION_DESIGN.md) for parameters and test controls.

EvolutionSetup.Open and Build use the shipped scene and assets. Install is a developer authoring method for regenerating defaults, which overwrites tuning. Do not run it on ordinary imports. EvolutionChecks.Run runs edit assertions and Play Mode integration in an isolated editor. The paired exit check uses WorldChecks.Traverse.

## Phase 12 | Campaign ownership

Bootstrap now requests MainMenu. FlightDeck reuses one camera, one listener and RetroView for the live background and opening. Departure is a one-shot handoff of seed or validated checkpoint into Procedural_World. SceneEntry initializes the existing controller and balanced generator. Voyage binds the resulting body, scientific state, survival, pause service and diagnostics. A normal direct launch of a development scene has no handoff and retains previous behavior.

Resources/Expedition.json defines the ordered chapters, tasks, records, endings and sequence timings. Expedition validates the fixed event vocabulary and order, and Journey records accepted events. Waystation binds the capsule and gate and authors additional meshes inside the deterministic world root. Entry validates sight and reach from known standing approaches. The stable console and gate retain their development behavior outside a voyage. Campaign regeneration uses reload to avoid stale objective references.

Sequence samples the unscaled clock and updates StageArt meshes, lights, cockpit text and existing camera transforms. No Timeline package, additional listener or persistent manager is required. Archive is responsible for disk operations. Checkpoint performs reconstruction only after the baseline has generated. See [campaign design](CAMPAIGN_DESIGN.md) and [save system](SAVE_SYSTEM.md).

## Phase 13 | Runtime and build boundaries

AlphaBuild temporarily sets company, product and version for each Windows x64 build and restores the Editor values in a finally block. Standard player scenes are Bootstrap, MainMenu and Procedural_World. Development keeps enabled fixtures. No backend, stripping or dependency changes. The probe uses a separate scripting define, company, batch-only entry and build path. It is absent from the ordinary runtime.

Soundscape subscribes at the menu or Voyage camera. Actor feedback routes through the owning world and is never fed back to ecological noise. Software gains combine with AudioListener master volume. See [sound inventory](AUDIO_ASSET_MANIFEST.md) and [performance](PERFORMANCE_REPORT.md). F1 owns two optional recorder handles and frees them on teardown. Camera layer distances are restored on environment disposal. Focus loss during normal campaign play pauses the simulation and clears pending mouse look.

## Phase 14 | Runtime ownership

Voyage owns a capsule rack and starts paused. Its inspection camera draws the three weapon prefabs on layer 31 into a temporary 512-square point-filtered texture. Closing the rack releases both. PlayerWeaponController owns three per-instance stock records. In campaign, Carried maps two ordered slots to these records. The physical return location is fixed, so inventory exchanges require no loose object serialization. Fixture controllers retain their original definition assets.

Format 2 stores the slot map, active slot, three ammo pairs in the established M7/K12/S4 order, eight cooldown entries including None, and remaining snare time per resident. A checkpoint requires a safe moment outside attack and guard. Format 1 is rejected with an explanation. A new expedition can replace the primary on first save. Keep the previous checkpoint files separately for use with the earlier build.

HollowContent uses random stream 120 per room, checks other sites, anchors and the reserved lanes, and combines up to seven cells on one kinematic body. Each visible boundary supplies its own convex extrusion. One EnvironmentalHazard clock per affected life prevents overlapping cells from multiplying damage. Contact expires when fixed-step observations stop. Fixture box triggers retain immediate exit. See [QA](QA_REPORT.md).
