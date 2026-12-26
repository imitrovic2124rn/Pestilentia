# PESTILENTIA | Campaign checkpoints

## Operating the slot

The desktop player writes expedition.sav under Unity's Application.persistentDataPath. This is outside the project. Settings use the separate flight.settings PlayerPrefs key. The development inspector diverts checkpoints to preview.sav and automated runs use test-campaign.sav. Continue reads the ordinary slot. Previous checkpoint explicitly loads the backup if it validates. An expedition summary leaves the last pre-decision checkpoint available.

Start a new run from MainMenu. If a slot exists, confirm replacement. The existing file stays in place while the opening plays. The first successful checkpoint replaces it. Autosave is requested at awakening and on chapter changes, then deferred until the astronaut is alive and ready. Stand upright on clear ground, finish any dash, dismiss terminals and move away from active hazards and close hostile attention. Use Esc and Save checkpoint for a manual snapshot. Reload checkpoint discards later changes. Death pauses the campaign and offers reload or menu. A load skips the opening.

## Format 1

Archive serializes a bounded JSON payload and stores its SHA-256 checksum on a separate line. This detects accidental corruption. It provides no authentication. The reader checks format, generation version, Standard profile, objective prefix, identities, inventory shape, duplicate IDs and stock ranges. It reports unreadable, missing, damaged and incompatible data. There is no legacy migration. An invalid reconstruction stops behind an error panel with a route to the menu.

A single writer serializes to a neighboring .new file, flushes it and replaces the destination atomically. A valid predecessor becomes .bak. A bad primary cannot replace a healthy backup. Missing primaries use a same-directory move. No local save is required to start the program.

| State | Stored facts |
| --- | --- |
| Journey | Seed, elapsed play, ordered milestones, final station discoveries, visits, dismissed tutorials |
| Astronaut | Position, facing, camera pitch, health, suit, exposure, weapon slot, magazine and reserve per loadout slot |
| Biology | Seven sample counts, sightings, observations, analyses, adaptations, contribution history, stage facts, energy, ability slots and cooldowns |
| Generated world | Standard profile and generation version, consumed supplies and casts in deterministic placement order, unique case and oscillator inferred from milestone IDs |
| Ecology | Simulation ticks, regional ledger and disturbance, population history, resident IDs, species, health, exposure, needs, age, position, home, timing, food stocks and carcass links |

The loader regenerates the mesh and validates available interactions first. It checks the deterministic supply, fragment and food layout and verifies standing clearance. It replaces the starting population before unpausing, restores the ecological clock before constructing minds, reconnects remaining carcasses to dead bodies, applies stock changes and restores the astronaut. It does not call normal death rewards during reconstruction.

## Boundaries

This is a checkpoint, not an exact simulation replay. Perception memory, active paths and migration intent, pending strikes, animation phase, noise, per-agent random stream cursors, carried pollen, sub-tick time, transient ability effects, player velocity and unfinished reloads are reconstructed or cleared. A living animal can make a different next decision. Active contact effects prevent saving. The loadout, enum order and generated placement order belong to this format. Bump versions before incompatible changes. The ordinary slot has one backup and no cloud synchronization.

## Regression procedure

Use CampaignChecks in an isolated Unity project. The runner exercises missing and malformed files, failed version writes, backup access, death recovery, ordinary reloads, reconstructed stock, resident counts, carcasses, health, ammunition, research and mutations. For a separate hands-on check, save on level ground in the Hollows, record a nearby food stock and specimen inventory, restart the player and Continue. Compare the journal, weapon inventory, survivors and consumed supplies. Test recovery on copies of a slot only. Keep release saves separate from preview experiments.

## Phase 13 | Validation and files

The standalone Windows company namespace is Pestilentia Project and product name is PESTILENTIA. Development and player configurations share that location. Use F1 preview slots when experimenting. The isolated probe has a separate company. Existing DefaultCompany data stays in place. No migration or backward-compatibility claim.

Format 1 and generation 1 are retained. The ecology schema uses the layout version plus exact BALANCED profile name and serialized configuration, without a separate invented numeric revision. Changes to profile serialization can reject old data. Validate region arrays, finite state, numeric ranges, food membership and ammunition limits before applying changes. Navigation links are already constructed during deterministic generation. Restore surviving stocks, actors and ledger before movement resumes. Archive reads return no value after failed validation. A lock on .new must leave the valid primary and backup readable. A corrupt primary does not cause automatic overwriting of the backup. Restored perception remains approximate.

## Phase 14 | Format 2 replaces Format 1

Version 0.2.0-alpha requires format 2 for the two equipped stock indices, carried active index, additional abilities, cooldowns and bound time on residents. The generation version remains 1. Format 1 lacks a deliberate weapon pair and its original magazines may exceed the new limits. Continue rejects it with a reason. No automatic migration is performed. Copy expedition.sav and expedition.sav.bak before starting a new game. Keep the original executable if you need to finish an earlier run.

A new game waits for a confirmed loadout before its first safe checkpoint. A swap changes the active pair immediately and takes effect on disk when next saved. Saving waits for strikes, lunges and Guard to finish. Only the unselected gun remains mounted. Restore reconstructs the same gun and its ammunition.
