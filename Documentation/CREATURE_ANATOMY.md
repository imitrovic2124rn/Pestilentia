# PESTILENTIA | Creature anatomy

## One impact, one health record

A live Creature owns Health and a core capsule. CreatureRig places a CreatureHitZone and a box on each articulated target. The root is the fallback body. WeaponHitResolver traces the sightline, checks the barrel segment for cover and resolves the first collider. A pellet makes one delivery to the nearest IDamageable in that collider's ancestry. The same interface handles biological directional hits. Area effects, environmental exposure and starvation can still reach the shared body directly.

A zone chooses a factor from CreatureDefinition. It forwards one adjusted DamageInfo, retaining source, type, direction and ID. Health applies ordinary resistance and reports the result. A rejected delivery leaves no wound. Health drives hurt, death and food accounting. The zone then records the accepted injury and direction for the rig and inspector. Death cancels strikes, disables target colliders, changes posture and registers a finite resource. A dead airborne organism falls toward the floor.

## Tissue responses

| Species | Plate | Support | Sensor | Distinguishing region |
|---|---:|---:|---:|---|
| Skitter | 0.72 | 0.75 | 1.22 | Small fork and raised scutes |
| Hollowstalker | 0.62 | 0.85 | 1.42 | Rib plates, sensory fans |
| Carapace | 0.42 | 1.16 | 1.32 | Articulated lateral shield and exposed front |
| Veil Drifter | 0.52 | 0.92 | 1.55 | Bell, hanging structures, lantern |
| Ceiling Lurker | 0.61 | 0.89 | 1.40 | Ventral armor, hooks, feeding prongs |
| Bloodweaver | 0.84 | 0.73 | 1.21 | Dorsal cover, mouth ring |
| Rift Hound | 0.71 | 0.91 | 1.35 | Dorsal spines and prongs |
| Mimic Bloom | 0.42 | — | 1.60 | Petals and retractile core. Closed core uses 0.42. |
| Pale Wanderer | 0.79 | 0.86 | 1.12 | Crown and long supports |

Body factor is 1. All factors precede normal resistance. An accepted plate strike adds raw damage divided by BreakAt, bounded at 1. BreakAt is the greater of 18 and 36% of species vitality. Wear darkens the mantle past 45%. Full wear changes plate response to 1.12. Adjacent plates share wear. There is no per-plate destruction or regrowth.

Support and sensory damage add three times applied damage divided by species vitality, clamped to one. Limp decreases by 0.022 per simulated second and impairs travel and gait. Blind decreases by 0.04 per second and reduces detection range and ordinary strike strength. Damage also raises fear and triggers injury reactions. The canopy attack has its own damage and movement rules. Injuries persist across format 3 checkpoints. Disabling individual legs and permanently blinding a creature are outside this implementation.

## Variation and inspection

Stable world seed, species index and actor ID drive the pattern, scale and movement variation. Behavior varies in boldness and curiosity. Generated geometry and point-filtered surfaces are shared per population. Transform differences and property blocks are per instance. The archive uses a representative individual and inspection lighting.

In Ecology_Sandbox open F1 and expand Creatures. Inspect model cycles two pixel widths and morph extremes. Use the live anatomical collider gizmos in Scene view, pause an actor, apply a regional impact, restore anatomy, or observe it from a free camera. Staging buttons use validated generated rooms and the population cap. Regenerate the fixture between scenarios. These rooms use the existing Hollows geometry.

## Limits

Boxes approximate animated surfaces. Very small targets can be partly hidden by the body or another plate. Armor and injury are shared by functional group, so a later hit on the opposite side inherits previous wear. Check the close-range silhouette with every weapon and with biological attacks at normal player resolution. Mixed populations can exhaust local food and disappear even when another region has surplus.
