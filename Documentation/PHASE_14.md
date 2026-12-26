# PESTILENTIA | Phase 14 handoff

0.2.0-alpha is a local Windows testing build. The existing three-scene campaign and development fixtures stay separate. The opening, six chapters, autonomous ecology, noncombat progress and three conclusions remain intact.

## What changed

**Sound.** Master 80%, music 35%, ambience 40%, weapons 65%, creatures 30%, environment 45%, interface 40%, suit 72% and cinema 90%. Legacy values matching the former defaults move to the new defaults on load. Custom levels are retained. A saved settings revision prevents repeated conversion. The camera-owned transient pool remains at 18 sources and the score uses two. Creature steps and meals share a quiet interval plus independent per-creature delays of 1.2–4 seconds. Repeated calls have individual and group limits. At most two quiet voices, three ordinary voices or four including priority attacks can occupy the creature mix. Attack calls can displace weaker sounds. Concurrent copies of the same creature clip are suppressed. An inverse square-root gain trim limits combined peaks. Changing the audible mix does not change the population's hearing. The original 77 clips remain in use.

**Habitat.** A seeded stream per region selects clusters, veins, basins, contaminated wall growth, broken paths, pockets or spore corridors. Shape, role, local habitat, hazard kind and clearance affect placement. BiomeDefinition exposes permitted patterns and scale. Cloud stalks, drifting motes, wet edges, vents and contact growth distinguish danger. The procedural mesh and convex triggers share a ring of points. No change to per-kind damage rates. See [generation evidence](QA_REPORT.md).

**Equipment.** Confirm two distinct guns at the pod. The third stays on the rack. Aim at the rack and press E for an exchange. The preview uses the original gun meshes. M-7 starts with 12 + 36 rounds, K-12 with 24 + 48 and S-4 with 5 + 10. The single crash supply gives 8, 12 or 3 rounds respectively. [Balance notes](BALANCING_REPORT.md) explain resource assumptions.

**Biology.** Chitin Strike, Predatory Lunge, Vascular Snare and Carapace Guard use the existing two active slots. The hand winds up before contact. Aim and cover matter. Spores communicate the retreat window and retain species-specific fear. [Evolution design](EVOLUTION_DESIGN.md) lists exact costs and effects. The journal shows discoveries, specimens, research, power source, trade-offs, energy, duration, cooldown, permanent confirmation, current assignment and activation binding. The diagrams are stylized indicators of adaptation identity.

**Presentation.** Main menu links sit over the procedural landscape. Replay opening is under New Expedition. Previous checkpoint is under Continue when available. Shared olive, moss and warm gold controls cover settings, pause, recovery, death and ending panels. HUD information is grouped along the bottom. Integration and damage have separate feedback. The existing quality presets remain available. Changes include a second surface texture sample, grazing light, weapon finish and recoil, additional capsule hardware and skyline growth.

**Compatibility.** Back up both checkpoint files before changing versions. Format 1 does not identify which gun to return or how to handle over-capacity ammo. Continue explains that a new expedition is required. No automatic conversion. [Save system](SAVE_SYSTEM.md) covers replacement behavior and the Format 2 fields.

## Verification

[QA and failures](QA_REPORT.md) · [Performance record](PERFORMANCE_REPORT.md) · [Known issues](KNOWN_ISSUES.md)

The same small Editor fixture recorded 12.755 ms per frame in Alpha 1 and 5.979 ms here. Draw calls rose from 295 to 302 and mesh memory increased by about 5.4 MiB. These are separate sessions at 321 × 531, excluding campaign-only presentation. A release frame-rate claim would require hardware measurements at normal play resolution.

## Implementation map

- Campaign/EquipmentRack, Voyage, FlightDisplay, Checkpoint and Weapons/PlayerWeaponController own equipment choice, confirmation and saving.
- Campaign/Soundscape, FlightOptions, FlightDeck and FieldUI own audio and menu presentation.
- Procedural/BiomeDefinition, HollowContent, HollowRelief, Placement and Survival/EnvironmentalHazard own hazard generation and contact.
- Evolution/BiologicalAbilities, EvolutionRig, AnalysisDisplay, the FieldKit asset and four Trait assets own power behavior and explanation.
- HollowPulse and Instrument implement material changes. AlphaBuild and the isolated CampaignChecks, EvolutionChecks, WorldChecks, LandmarkChecks and StandaloneProbe cover builds and regression checks.

## Unity camera captures

These are real Unity renders from the isolated Windows QA player. Menu and crash comparisons use the same internal resolution. They exclude the screen-space interface. The armoury image is the 512-square feed before the surrounding controls. Hazard captures use the QA camera above each field on 7843.

| View | Alpha 1 | Phase 14 |
|---|---|---|
| Landing | ![Earlier crash site](Phase14/Alpha-Warden.png) | ![Revised crash site](Phase14/Current-Warden.png) |
| Menu landscape | ![Earlier landscape](Phase14/Alpha-Menu.png) | ![Revised landscape](Phase14/Current-Menu.png) |

![All three weapon previews after the fit correction](Phase14/Armoury.png)

| Spore corridor | Wall contamination |
|---|---|
| ![Cloud](Phase14/Habitat-1-Cloud.png) | ![Pool along wall](Phase14/Habitat-2-Pool.png) |
| Heat vents | Separated pools |
| ![Heat](Phase14/Habitat-3-Heat.png) | ![Clusters](Phase14/Habitat-4-Pool.png) |

## Release decision

The final build log P14CAlphaBuild reports version 0.2.0-alpha, three scenes, 136,985,824 bytes, 215 warnings and zero errors. Warnings include Unity inference package shader variants and serialization analyzer messages about transient creature references. The local player was copied from the isolated output with the Unity backup directory omitted. Payload hashes matched. No package was distributed.

P14CCampaignChecks and P14CEvolutionChecks passed after the preview correction. The final QA player passed all four new and resume processes at requested 1280 × 720 and 1920 × 1080. This player has the extra probe define and its own persistent data location. The shipping configuration was built separately. Human sign-off remains open for the full interface, focus and input behavior, sustained mixing, combat comfort, ammunition pressure and native-resolution performance. Keep the Alpha 1 build available.
