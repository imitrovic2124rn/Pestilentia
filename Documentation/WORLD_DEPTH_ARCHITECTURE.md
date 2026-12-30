# The descent | Generation 3

## Elevation, habitat and graph depth

A RegionNode has three distinct measures. Center.y is its physical floor in metres. Depth counts branches from the main spine. Route identifies the spine room where a branch began. Band is the ecological classification, assigned by normalized progress along that spine. It is independent of objective completion. A side chamber can be above its parent and still share its habitat band. The return ascent deliberately breaks a monotone staircase.

For the default Standard profile with no fallback, the eight mandatory floors are approximately 0, −3.96, −7.93, −11.89, −10.11, −15.86, −19.82 and −23.78 m. Pitch adds nine metres of horizontal run to the old grid. Regional relief varies by up to 2.2 m on branches. High-gradient secondary loops are removed. Every branch retains its original attachment. The optional paths are bidirectional. The floor under a character is real mesh collision.

| Band | Environment | Production multiplier | Hazard chance multiplier |
|---|---|---:|---:|
| 0 | Landing zone | 1 | 1 |
| 1 | Outer Hollows | 1.08 | 0.52 |
| 2 | Colony network | 1.29 | 0.86 |
| 3 | Lower basins | 1.13 | 1.08 |
| 4 | Vascular depths | 0.86 | 1.32 |
| 5 | Deep convergence | 0.91 | 1.15 |

DepthBands configures supply, fog and spore multipliers alongside these values. The starting chamber remains protected. Cache and risk placement retain their guaranteed cases. RegionAtmosphere still selects the local microclimate. Depth modifies it within the Spore Hollows. Population applies WorldGenerationProfile.PreferredBands by species on the first unrestricted placement pass. A second pass allows a suitable habitat outside that preference. Cover, capsule fit, ceilings, colony anchors and population limits still apply. Explicit fixture spawns and locally constrained births have their own placement context. The six band rows are code data. Species ranges and route tuning are profile Inspector fields.

## Connection repertoire

| Connection | Gameplay and visual form |
|---|---|
| Tunnel | Descending covered stone, organic ribs, narrowing overhead silhouette |
| Cleft | Minimum profile width, high split walls, sky gap and a clear center |
| Shaft | Flared high chamber, lower lane and a walkable 3.2 m wide pale shelf rising up to 1.82 m above the lane |
| Gallery | Wider lateral span on an uphill return to the assay contact |
| Terrace | Alternating shallower and steeper segments within available grade, continuous walkable faces |
| Bridge | Open, raised crossing with collision rails, supports and a visible drop |

SpatialLayout fixes the first six main crossings in that order to pace the campaign. The longer stress fixture and remaining links use seeded weighted selection. PassageWeights follows Passage enum order. Width, slope, span, source shape and destination role affect eligibility or weight. RepeatPenalty defaults to 0.82. Bridges are excluded from the weighted pool. The main campaign has one planned bridge. This is a bounded graph with one route across each grid edge. It does not support arbitrary overlapping room volumes.

GenerationValidator checks adjacency, floor bounds, slope, clearance, shelf structure, anchors, spacing and required content. WorldChecks drives the normal player motor along the main strip and optional links and walks the raised shelf in both directions. The debug recovery threshold follows the lowest generated floor. CreatureMotor and Dispersal exclude closed links. Airborne residents retain vertical feeding and ceiling routes. Ground migration uses the central lane.

## Reproduction

Use Standard seed 7843 and inspect the third crossing with the biome gallery. In development builds use F1 for grade lines, anchor clearance, habitat details and the campaign diagnostics. Export route diagnostics writes depth-report.json under the current test profile. The debug build can preview the 720 setting from the graphics panel. Use an isolated project and QA storage for route changes. Changing defaults after release can alter saved layout reconstruction and requires a generation review.

Generation 2 retains its original pitch, random heights, bridge predicate, geometry rules and habitat placement during legacy continuation. [Save handling](SAVE_SYSTEM.md) covers the two campaign versions.
