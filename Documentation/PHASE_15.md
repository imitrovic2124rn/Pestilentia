# Phase 15 | Creatures and field research

Windows 0.3.0-alpha is a local review candidate. Run Builds/Phase15/Player/PESTILENTIA.exe with its adjacent data files. The three-scene build completed with 215 warnings and zero errors. The QA executables use a separate profile. The ordinary build does not include the probe, editor checks or screenshot helper. See the [QA report](QA_REPORT.md), [performance data](PERFORMANCE_REPORT.md), [known issues](KNOWN_ISSUES.md) and [save policy](SAVE_SYSTEM.md). Keep both old checkpoint files before trying it.

## Expeditions and equipment

The old menu could retain previously typed text. A blank field used the Unity random stream, shared with other systems. The fixed reference seed also remains in development fixtures. Inspection did not establish that every campaign start forced 7843. FlightDeck now chooses an independent signed 32-bit value on entering New Expedition and when Random seed is pressed. It rejects the last launched value. Copy the displayed seed, type a custom one or explicitly replay the last world. Launch captures it before the opening. Restore uses Journey.Seed. A fresh draw is not a permanent history-based uniqueness guarantee.

The weapon prefab was shared between the first-person view and the physical rack. Instrument.shader compressed depth to the near plane even on a stored gun. EquipmentRack now sets the per-renderer world-depth flag. Selection uses layer 31 and a temporary camera. Confirmation deactivates the inspection camera immediately, hides the carried pair at the rack, and leaves the third model on layer 12 with ordinary depth. No new inventory slot or drop mechanic was added.

| Selected pair | Remaining weapon | Front pixels changed | Behind plate |
|---|---|---:|---:|
| Warden, Breach | [Rupture](Phase15/Rack0_-1.png) | 4,509 | [0](Phase15/Rack0_1.png) |
| Breach, Rupture | [Warden](Phase15/Rack1_-1.png) | 2,149 | [0](Phase15/Rack1_1.png) |
| Rupture, Warden | [Breach](Phase15/Rack2_-1.png) | 3,476 | [0](Phase15/Rack2_1.png) |

ExpeditionChecks renders the physical rack from each side with the active model enabled and disabled in the fixture. At 384 × 288 it counts pixels exceeding a summed RGB difference of 8. The first pass caught a still-active lens during deferred destruction. These two viewpoints do not certify every angle or every surface.

## Screens from Unity

The baseline was captured from the Phase 14 code before editing. These are orthographic inspection shots of generated render hierarchies. Normalized framing and a changed individual can affect apparent scale and color. They do not measure animation quality.

| Resident | Earlier | Current |
|---|---|---|
| Skitter | ![Earlier Skitter](Phase15/BeforeSkitter.png) | ![Fork, feet and warm scutes](Phase15/AfterSkitter.png) |
| Hollowstalker | ![Earlier Hollowstalker](Phase15/BeforeHollowstalker.png) | ![Ribbed ambush hunter](Phase15/AfterHollowstalker.png) |
| Carapace | ![Earlier Carapace](Phase15/BeforeCarapace.png) | ![Mantle and shield detail](Phase15/AfterCarapace.png) |
| Veil Drifter | ![Earlier Veil Drifter](Phase15/BeforeVeilDrifter.png) | ![Bell fringe](Phase15/AfterVeilDrifter.png) |

The revised rigs vary scute size, gait, antenna and head movement, display postures, plate movement, gait impairment and death collapse. The [second Skitter](Phase15/VariantSkitter.png) shows the cooler end of the palette. The character shader work uses shared generated textures and renderer properties. The world keeps the point-filtered image.

| Study | In-engine model | Behavior |
|---|---|---|
| Ceiling Lurker | ![Hooks](Phase15/AfterCeilingLurker.png) | Checks vault geometry, warns, drops along a clear path, attacks once and returns. Can shift to an adjacent grip. |
| Bloodweaver | ![Scavenger](Phase15/AfterBloodweaver.png) | Investigates vulnerable life. Competes for finite carrion and detritus. |
| Rift Hound | ![Staged group of three](Phase15/HuntingGroup.png) | [Individual](Phase15/AfterRiftHound.png). Nearby hunters report a position, approach from offsets, wait on committed strikes and react to injury. |
| Mimic Bloom | ![Resting valves](Phase15/StudyMimicBloom0.png) | [Open display with sensor selected](Phase15/StudyMimicBloom1.png). Rooted, defensive and sensitive to sustained close intrusion. |
| Pale Wanderer | ![Crowned browser](Phase15/AfterPaleWanderer.png) | Quiet habitat preference and clearance-checked migration between linked regions. |

The group shot arranges three generated models for comparison. The Bloom images use controlled display poses. See [anatomical rules](CREATURE_ANATOMY.md) for actual modifier values and [highlighted Carapace receptors](Phase15/StudyCarapace1.png).

## Discovery and inspection

![Xenobiology archive](Phase15/Gallery.png)

This offscreen Unity IMGUI capture uses the real ArchiveView at 944 × 524 with scripted living scans and a test fixture that marks tissues analyzed. The game starts with no entries. Scanning records the current behavior, and existing tissue analysis unlocks more detail. Only surveyed species are listed. Drag the model or use the slider, zoom, reset the camera and select a region. Preview meshes have no creature, target, food, navigation or combat component. The camera sees layer 30, which the world camera excludes.

## Exposure and encounter variety

![First-person player view](Phase15/Warden.png)

[Corrosive bed](Phase15/Habitat-2-Pool.png) · [Scattered pools](Phase15/Habitat-1-Pool.png) · [Thermal seams](Phase15/Habitat-3-Heat.png) · [Spore vent](Phase15/Habitat-4-Cloud.png)

HollowContent perturbs the placement direction and offsets in the existing habitat patterns. HollowRelief builds compressed rotated cells with a shared visible perimeter and convex exposure volume, broken lips, intermittent mineral growth, wet margins and lower particle density. Airborne motes and decorative protrusions are visual cues. Exposure still uses stepped volumes. Creature placement varies with compatible anchors, vault coverage, independent species rolls and pack capacity. A sheltered site may start with a single decomposing Skitter. Restores rebuild its finite stock from the save. The [expedition log](Phase15/Expeditions.txt) lists actual starts, populations, rooms and supplies.

## Files and next review

- Campaign rules and presentation live in FlightDeck, Archive, EquipmentRack, FlightDisplay, Soundscape and Instrument.shader.
- Ecology uses CreatureHitZone, CreatureRig, ResidentForms, CanopyRoute, HuntCircle, CreatureMind, CreatureSenses, Dispersal, Population, Ecosystem and the Fauna and Ecosystems assets. FaunaSetup regenerates definitions.
- AnalysisDisplay, Xenobiology, PlayerEvolution, FieldResearch and FieldKit connect observations, samples and inspection. Checkpoint holds format 3. AlphaBuild targets Phase15.
- ExpeditionChecks and ResidentChecks exercise the new paths. The established campaign, world, ecology, evolution and sandbox fixtures remain separate from the player.

Next, run unaided campaigns at both endpoints, inspect the rack from all angles after restoring, review the nine silhouettes in motion at low resolution and listen to crowded encounters. Measure longer food-web runs and scavenger survival before production tuning. No build has been distributed.
