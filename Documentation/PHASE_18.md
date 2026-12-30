# PESTILENTIA | Phase 18

**Windows Beta 3 candidate, 0.6.0-beta.3. Acceptance pending.** Launch Builds/Phase18/Player/PESTILENTIA.exe locally. The three-scene player is separate from the QA probe. The previous Beta 2 directory is unchanged. No distribution. [Seed observations](Phase18/Seeds.csv) · [QA](QA_REPORT.md) · [Performance](PERFORMANCE_REPORT.md) · [Saves](SAVE_SYSTEM.md)

The final isolated campaign run passed EXODUS (7843), SYMBIOSIS (−885) and LIMINAL (34917), followed by Beta 1 and Beta 2 checkpoint restores. Twenty worlds averaged 295.96 ms to generate. The stress fixture measured 0.278 / 0.641 / 1.986 ms per simulation tick at 25 / 50 / 100 residents on reduced fidelity. Nearby combat performance and unaided completion times remain open.

## Instruments

The old settings grid put the longest preset name in one of three small cells. The IMGUI skin combined a four-unit track, asymmetric margins and the default thumb height. A changing number shared the label field. There are no RectTransform anchors in this path.

FieldUI now gives the 408-unit row three equal 132-unit buttons with six-unit gaps, centered single-line text and a dark-on-brass selection. FlightOptions displays **720p / 540p / 360p** and maps those choices to existing stored IDs **2 / 0 / 1**. The default stays 360p. The controls use screen dimensions independently of the retro camera target.

All 15 settings sliders use a shared 31-unit row with fixed label and value columns. One shared bar draws the 10 × 16 handle and four-unit track from the same center. The hit area is 20 units tall. Map zoom, specimen rotation and zoom, movement, simulation, weapon tuning, ecology, biology, fog and region tools use this geometry. The receiver and journal tabs share segmented controls. The gallery accommodates 13 names. F1 has a window size cycle for development players.

Actual camera targets passed for all 15 combinations in the Unity visual fixture. The separate QA player retained the 720p profile across process restarts. Pointer comfort and text clipping need human review. The QA player supports -probe14 -layout18 in a non-batch window to request 45 settings captures across five sizes, three tabs and three image heights. It checks the actual window dimensions. These Windows QA captures show the 1024 × 640 window at 720p internal height. See also [1920 × 1080 at 360p](Phase18/Display1080.png).

| Display | Controls | Audio |
|---|---|---|
| ![Display](Phase18/Display.png) | ![Controls](Phase18/Controls.png) | ![Audio](Phase18/Audio.png) |

## Route choices

The opening and ten chapter labels remain. The active heading follows the selected task. The journal keeps milestone records across changes of direction. RoutePlan expresses each action as one or more sufficient sets of earlier actions. Unlocks also respect the physical gates at R3, R5 and R7. The validator rejects cycles and simulates two orders. After station ray checks, Voyage checks a separate research inventory against the actual generated fragments, colonies and trait definitions. Missing base tissues have deterministic fallback casts. A failed validation surfaces a generation error. The existing world planner retains bounded retries and fallback layout.

| Decision | Available actions |
|---|---|
| Beyond the wreck | Survey, gather or recover cells. Compare a living signal and tissue or two tissue types, then analyze. Observed feeding also supports study. |
| Pressure seal | Use the cells or the study. Cell power remains necessary at the junction. |
| Fold | Scan the vascular contact. Present a study or combine a survey with the navigation vane. |
| Aerial | Collect the oscillator and connect junction power in either order. Use the seeded vane or tuned carrier requirement. |
| Nexus | Scan the convergence fan. EXODUS remains available without integration. SYMBIOSIS adds either a living observation or a fifth analyzed type to its existing research, Repair and assimilation requirements. LIMINAL retains its observation, adaptation and assimilation conditions. |

The route code uses eight deterministic bits for three recovery locations, two locks, one reward and four possible field locations. The optional survey appears in a visited region with a live source. A completed nearby source scan can repair 16 suit points or recover one vascular cast, once, subject to capacity. This is a scanner reward. There is no separate cache model. The existing shaft shelf and a seed-selected branch offer additional fieldwork. M and B allow switching tracked priorities. F1 shows prerequisites, current availability and both example orders and exports campaign-route.txt.

| Seed | Cell / coil / bus | Aerial | Opportunity | Nexus extra |
|---|---|---|---|---|
| 7843 | 2 / 5 / 4 | Vane | R5 cast | Living record |
| −885 | 2 / 3 / 4 | Receiver | R2 sealant | Living record |
| 34917 | 2 / 5 / 4 | Vane | R5 sealant | Fifth analysis |

For example, on 7843 recover the cells, open the seal, read the vane and power the junction before returning to survey. On −885 study the outer habitat, release the seal using research, retrieve the cells and oscillator, then use the tuned receiver without reading the vane. These are dependency traces. Human navigation time and practical difficulty are open.

## Ecology and pressure

| Resident | Attack and avoidance | Food and behavior |
|---|---|---|
| Spindlemaw, 104 HP | Elevated ducts telegraph a fixed line. A pooled thorn moves at 9 m/s with a swept collision check. Close pressure forces withdrawal. | Hunts Skitters and Bloodweavers, consumes carrion and avoids Ripperbacks. |
| Ripperback, 152 HP | A weighted asymmetric shoulder dips for a short rush. A miss leaves a recovery window. | Investigates sound inside its territory, hunts small residents and contests intrusions even when fed. |
| Siphon Wraith, 86 HP | Suspended membrane narrows before a low approach. Contact adds six exposure before protection. Climbs in recovery. | Hunts small ground and airborne residents. Uses elevated food and carrion. Requires room to fly. |
| Brood Sentinel, 192 HP | Radial plates flare during warning and close defense. Leave the nursery to disengage. | Binds its home to a real fan or crown. Feeds on colonies and detritus. Stays with the colony. |

The four models share procedural cuticle texturing, six articulated supports or appendages, damage zones, injury feedback and collapse behavior. Existing sound families use the creature bus, spatial range and voice budget. Warnings during windup get attack priority. Gameplay noise remains independent of volume.

The director requests two to four new residents by default. It reduces selected earlier group sizes, checks depth, habitat, nursery and local pressure, and reports regions above three territorial or predatory residents. It cannot spawn reinforcements during play. Actual placement can reduce the budget. Food web entries govern demand, reproduction, competition, prey and migration. The population ceiling, starting ammunition and weapon damage remain unchanged. Difficulty values are provisional. [Field identification](CREATURE_BESTIARY.md)

## Implementation and remaining gates

- Campaign scripts include RoutePlan, Expedition, Voyage, ExpeditionProgress, Waystation, FlightDisplay, DepthChart, Archive and Checkpoint. UI changes center on FieldUI and FlightOptions.
- EcologicalEncounterDirector, ThreatForms and SpindleVolley work with Population, CreatureMind, CreatureSenses, CreatureCombat, CreatureRig partials, Ecosystem and the ledger. Resources include Fauna, three Ecosystems profiles and Evolution/FieldKit. FieldResearch, Xenobiology and Soundscape integrate discoveries and feedback.
- CampaignChecks, ExpeditionChecks, ResidentChecks, RenderChecks, EcosystemChecks and StandaloneProbe cover the main regression paths. AlphaBuild targets a separate Phase18 folder.
- License access recovered through Unity Hub. The [20 generated worlds](Phase18/Worlds.txt) include actual creature locations, region pressure, objectives, hazards and generation timings. The two order lists are graph solutions. CampaignChecks exercised actual interactions for three separate seeds, using scripted movement, scans, inventory and input. Unaided A–D playtests and a subjective balance review remain open.

## Unity captures

| Spindlemaw | Ripperback |
|---|---|
| ![Spindlemaw](Phase18/Spindlemaw.png) | ![Ripperback](Phase18/Ripperback.png) |
| Siphon Wraith | Brood Sentinel |
| ![Siphon Wraith](Phase18/SiphonWraith.png) | ![Brood Sentinel](Phase18/BroodSentinel.png) |
