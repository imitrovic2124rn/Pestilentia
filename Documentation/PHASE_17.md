# PESTILENTIA | Phase 17 · Windows Beta 2

Run **Builds/Phase17/Player/PESTILENTIA.exe** with its companion folders intact. Choose New Expedition for the new descent. Seed 7843 reproduces the reference route. Continue keeps a Beta 1 checkpoint on the original world and campaign. Back up both checkpoint files.

[Campaign walkthrough](EXPEDITION_PROGRESSION.md) · [Terrain and ecology](WORLD_DEPTH_ARCHITECTURE.md) · [Navigation guide](NAVIGATION_MAP_DESIGN.md) · [Save behavior](SAVE_SYSTEM.md) · [QA](QA_REPORT.md) · [Measurements](PERFORMANCE_REPORT.md)

## What changed

The standard campaign has ten chapters and eighteen steps. The VF-4 supplies readings to the journal and the M chart. A pressure manifold, responsive tissue and a relay control physical passages. A damaged receiver needs a tuned carrier. Optional shaft and side-chamber investigations grant additional field records. Equipment, research, signals and unlocked gates persist. No mandatory mutation or new firearm was added.

Chitin Integration stays passive. Carapace Guard is removed. Its source definition and GUID are archived under Phase17/Retired outside Assets. Its acquisition spent no samples. Legacy continuation clears the power slot, removes the paired contribution and recomputes assimilation.

## Visual evidence

Same Standard seed, link IDs, relative camera placement and 640 × 360 optics. The camera looks from the entrance toward the far end. Generation changed both world positions and grades. These inspection frames omit the HUD. The shaft replaces a ribbed passage with two reachable elevations. One crossing retains the pale rail and bridge silhouette.

| Beta 1 | Beta 2 |
|---|---|
| ![First link before](Phase17/BeforeLink1.png) | ![First link after](Phase17/AfterLink1.png) |
| ![Third link before](Phase17/BeforeLink3.png) | ![Third link after](Phase17/AfterLink3.png) |
| ![Fifth link before](Phase17/BeforeLink5.png) | ![Fifth link after](Phase17/AfterLink5.png) |
| ![Sixth link before](Phase17/BeforeLink6.png) | ![Sixth link after](Phase17/AfterLink6.png) |

![Shelf at the side of the descending chamber](Phase17/Shaft3.png)

### Enhanced Retro

The render target uses the selected internal height multiplied by output aspect for width. A 16:9 display gets 1280 × 720 at the highest setting. Point filtering, grade, dithering and original textures remain. Old 180p and 270p preferences map to 360p. 540p remains selectable.

Compare the same pilot camera after grading at a fixed 1280 × 720 output. [360p](Phase17/Optics360.png) · [540p](Phase17/Optics540.png) · [720p](Phase17/Optics720.png)

![Enhanced Retro](Phase17/Optics720.png)

### Navigation

Press M to pause and inspect a projected chart of the discovered world. Drag to pan, right-drag to orbit, scroll to zoom and choose a room or depth. Actual coordinates drive the projection. The vertical lines show offsets from the landing plane. The following image is an offscreen Editor render of the actual chart after scripted traversal.

![Map with eight discovered rooms](Phase17/Chart7843.png)

## Implementation and handoff

- Rendering and options use RetroRenderProfile, RetroView, FlightOptions, RetroSetup, BIOLIFE and DevelopmentPanel.
- Evolution changes span FieldKit, EvolutionSetup, MutationDefinition, Progression, BiologicalAbilities, EvolutionRig, FieldResearch and AnalysisDisplay.
- Spatial changes span LevelGraph, SpatialLayout, WorldGenerationProfile, WorldPlanner, GenerationValidator, WorldGenerationCoordinator, HollowGeometry, Placement, BiomePresentation and DepthBands. Population, CreatureMotor, Dispersal and Ecosystem apply the habitat and gate rules.
- Campaign and save changes span Expedition, ExpeditionProgress, DepthChart, Voyage, Waystation, FlightDisplay, FlightDeck, Archive and Checkpoint. AlphaBuild remains the batch entry point. Check the [run ledger](Phase17/Runs.txt) for regression suites, warnings and failed attempts.
- No Editor setup, new packages or new scenes are required. Rebuild from an isolated project under Unity 6000.7.1f1 with Windows Build Support using Pestilentia → Beta → Windows player.

**Verified by automation** includes scripted endings, old-world continuation, late-game gate and chart restoration, terrain traversal, scanner handoffs, migration checks and Windows QA restart. **Implemented with limited coverage** includes manual chart controls, side-habitat rewards, optional loops and user-facing recovery. **Open** items include first-time completion length, independent human playtesting, accessibility, long-session stability and hardware performance. The 90–150 minute target is unverified. No further phase or public distribution was started.
