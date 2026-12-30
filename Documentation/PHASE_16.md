# PESTILENTIA | Windows Beta 1

Version **0.4.0-beta.1** targets Windows x64. Start **Builds/Phase16/Player/PESTILENTIA.exe** with the adjacent files intact. Back up both Alpha checkpoint files before confirming a fresh expedition. Try custom seed **7843** for the views below. Follow the flight recorder objective, collect the VF-4 and press V. Aim near a moving resident and watch the gauge. B opens analysis.

[Technical walkthrough of draw, holster, pose math and tracking](SCANNER_ARCHITECTURE.md) · [Environment implementation](ENVIRONMENT_OVERHAUL.md) · [QA](QA_REPORT.md) · [Performance](PERFORMANCE_REPORT.md) · [Known issues](KNOWN_ISSUES.md)

## Before and after

Unity renders from the same Standard 7843 graph locations, camera height, look points, 72° FOV and 640 × 360 target. The comparison camera hides the firearm and uses the starting climate. These captures isolate scene rendering and omit the gameplay HUD. Moving and particle systems can be at different instants.

| Alpha 3 | Beta 1 |
|---|---|
| ![Alpha crash site](Phase16/BeforeRoom0.png) | ![Beta crash site](Phase16/AfterRoom0.png) |
| ![Alpha passage](Phase16/BeforeLink1.png) | ![Raised crossing](Phase16/AfterLink1.png) |
| ![Alpha crown](Phase16/BeforeCrown6.png) | ![Crown and wall relief](Phase16/AfterCrown6.png) |

The raised deck now hides the far floor until the crest. Paired ribs outline the entrance against the atmosphere. The crown carries hanging tissue under its upper silhouette. The crash-site comparison shows finer mineral grain and stronger separation between the amber equipment and green stone. The larger rooms still reveal the underlying straight perimeter.

## Regional studies

The same test explicitly entered each region's lighting and advanced the blend before rendering. The crash site above represents Humid colony.

| Calcified shelf | Vascular deep |
|---|---|
| ![Mineral shelf](Phase16/Climate1.png) | ![Vascular region](Phase16/Climate2.png) |
| Spore basin | Quiet grotto |
| ![Basin](Phase16/Climate3.png) | ![Shelter](Phase16/Climate7.png) |

## Windows instrument view

![VF-4 with human glove in the separate QA player](Phase16/VF4.png)

## Implementation map

- **Fieldwork** uses PlayerEvolution, EvolutionProfile, EvolutionDiagnostics, FieldResearch, EvolutionRig, AnalysisDisplay and PlayerWeaponController. The old narrow ray and immediate loss have been replaced by a parent-aware lock, a visibility check and timed decay. The scanner uses a reversible local transform arc, a rigid glove, live bars and the existing research archive. See the [complete animation report and Unity tuning instructions](SCANNER_ARCHITECTURE.md).
- **World generation** uses LevelGraph, Checkpoint, SpatialLayout, HollowGeometry, LivingStone, HollowForms, HollowRelief and Population. Height changes use generation 2. Checkpoint format remains 3. Older terrain is rejected. Read [save compatibility](SAVE_SYSTEM.md) before switching versions.
- **Rendering** uses HollowArtSetup, ten H08 textures, GeneratedWorld, WorldGenerationCoordinator, BiomePresentation, HollowStrata, SporeSky and HollowPulse. Geometry, palette, shading and lighting work together. The five climate labels group existing habitats. The [art report](ENVIRONMENT_OVERHAUL.md) covers surface construction, lighting, movement and development controls.
- **Verification** uses FieldChecks, ResidentChecks, EvolutionChecks, CampaignChecks and StandaloneProbe alongside earlier suites. See the [run record](Phase16/Runs.txt). FieldChecks records both timings and frames. Rendered stills and automated input do not establish comfort or perceived tracking difficulty.

## Rebuild and review

No prefab wiring, clip import or package upgrade is required. Open a separate project copy with Unity 6000.7.1f1 and Windows Build Support. Let assets import. The normal build command is **Pestilentia → Beta → Windows player**. The historical AlphaBuild.Player class now emits the beta version and restores Editor settings after the build. Bootstrap, MainMenu and Procedural_World are the only ordinary player scenes. Keep the development and QA builds separate.

On the matched Editor run generation rose from 151 to 236 ms, mesh memory from 45.9 to 83.0 MB and draw calls from 322 to 352. This needs testing in a normal full-screen session. No human playthrough was performed. Open gates include unaided navigation and both narrative paths, readability while turning and under attack, repeated equipment changes near walls, motion comfort, audio balance, and extended performance on lower-spec hardware. Vertical variation uses connected grades and aerial habitats. Independently stacked navigable room floors are outside this implementation. The field gallery inspects live sites. Decorative fibres without a biological source do not have individual records. This is a local beta for playtesting. No upload, distribution or next phase is included.
