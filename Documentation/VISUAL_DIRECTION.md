# PESTILENTIA | Visual direction

## Phase 18 | Settings and fauna

Use 720p, 540p and 360p in descending order with a brass selected face. Preserve 360p as the default. The four new forms use the existing point-filtered cuticle, enamel, vein and glow palette. Check silhouette separation, charge poses and projectile visibility at each height before approval.

## Beta 2 | Resolution and elevation

360p remains the default, 540p stays available and Enhanced Retro renders at 720 internal lines. Keep point sampling, faceted silhouettes, the existing grade, restrained dithering and atmospheric contrast. Use tapered walls for clefts and the pale ledge to separate the upper and lower shaft paths. Earlier preset lists are historical. See [captures](PHASE_17.md).

## Beta 1 | Spore Hollows

Read the amber capsule, cool vascular crown and horned forward arch as separate silhouettes. Keep clear ground around pickups. Preserve hard pixel edges as broad geological bands transition to branching fibre and a wet rim. Review [the reference frames](PHASE_16.md) and [material recipe](ENVIRONMENT_OVERHAUL.md).

## Phase 15 | Field silhouettes

Keep the original point-sampled image. Layered scutes and chipped, mottled pigment break up broad surfaces. Vary the crest, receptor size, gait and color within each species. Keep the inverted vault hunter, low scavenger, lateral pack hunter, folded bloom and tall browser distinguishable in profile. Reserve the gold highlight for selected archive regions. A worn mantle darkens and a struck part flashes briefly. Exposure cells follow compressed, rotated outlines with broken wet edges, intermittent mineral lips and localized thermal fissures. See [in-engine comparisons](PHASE_15.md).

## Confirmed art direction

The planet should feel ancient, oppressive and biologically active. Human equipment provides a familiar scale. Alien growth gradually overwhelms it. Build an original retro science-fiction identity through silhouette, texture scale, lighting and motion together.

- **Rendering.** Compose low-poly forms for a reduced internal resolution. Paint low-resolution textures with deliberate pixel clusters and clear material breaks. Preserve crisp pixel presentation during movement. Use atmospheric fog to compress distant values and restrict visibility selectively. Protect the readability of immediate hazards.
- **Environments.** Anchor each approach with a distinct silhouette. Frame near cover, the encounter space and a distant destination in separate value ranges. Keep traversable ground quieter than living surfaces. Reserve high contrast for decisions.
- **Human technology and alien biology.** Manufactured seams, repeated proportions and desaturated metal signal human function. Branching vessels, tension in membranes and uneven layers of calcification suggest growth. Where they meet, show which surface arrived first.
- **Creatures.** Build silhouettes around locomotion, feeding and defense. A change of posture should reveal intent before an attack. Show how an organism survives when undisturbed. Keep important cues legible without color.
- **Weapons.** Use a strong first-person profile, clear muzzle alignment and distinct firing, recovery and reload poses. Keep effects brief and preserve sight of the target. Give human mechanisms a consistent mechanical rhythm.
- **HUD.** Keep health, weapon readiness and urgent danger readable at a glance. Prefer compact suit instrumentation. Avoid persistent labels over organisms that would replace observation.

## Proposed art tests | Approval required

| Palette role | Candidate swatches | Use |
| --- | --- | --- |
| Shadow and steel | #101618 and #778481 | Hull recesses and worn edges |
| Soil and canopy | #574437 and #59683F | Broad fields of low saturation |
| Tissue and bone | #702E32 and #B9AD88 | Torn membranes and calcified ribs |
| Instrument amber | #E9A643 | Human signals and controls |
| Living light | #A3CA76 | Sparse pulses at active organs |

For the proposed basin, frame the straight relay mast between leaning fungal caps. Repeat its amber signal across alternate approaches. Let vent sacs swell before a discharge so the warning survives fog, color loss and missing wildlife.

Compare 320 x 180 and 640 x 360 point-sampled views at 1080p. Test stills and rapid turns, including diagonal edges, distant motion and text. Compare a separately composited HUD for legibility. Choose a resolution, scaling policy and fog distance only after reviewing the Windows build. No render settings are prescribed for Phase 01.

## Phase 03 | Implemented art tests

The Transfer Lock uses repeated rib silhouettes, grating, amber strips and a red-lit pressure door. Breach retains the same sightline for comparison, replacing panels with corrosion, lesions and fungal shelf growth. Nursery trades the rectangular frame for asymmetric calcified spines, vascular ground and luminous gills. These are fixed studies without gameplay, biome generation or narrative commitments.

| Profile | Internal height | Treatment |
| --- | ---: | --- |
| PESTILENTIA_DEFAULT | 360 | 32 levels per channel, restrained Bayer transitions, olive shadows and warm highlights |
| INDUSTRIAL | 540 | 48 levels, cooler steel shadows, amber highlights, lighter fog and no dither |
| BIOLIFE | 270 | 21 levels, stronger dither, teal fog and higher saturation |
| CLEAN_REFERENCE | Native | Direct camera output with authored scene lighting and textures |

### Artist workflow

1. Author tileable albedo in sRGB under Assets/_Pestilentia/Art/Textures. Start with 32 pixels per metre. Use 32 square for small parts, 64 for two-metre repeats, 128 for larger panels and 256 for unique features as needed. Match UV scale across adjacent surfaces.
2. Start with Point, Repeat, uncompressed and mipmaps enabled on receding surfaces. Check a moving oblique view for crawling floor pixels. Adjust anisotropy and simplify high-frequency contrast before removing mips. Use Clamp and padded islands for atlases. For a native HUD sprite use a separate import with point filtering and no mips when displayed at fixed size.
3. Duplicate a URP Lit material in Art/Materials, assign the albedo and tune smoothness. Import normal maps as normals and keep relief subtle. Use a masked emission map for luminous structures. Match luminous elements to sparse local lights. Check clean and default at the same pose before accepting a surface.
4. The P03_ library contains Metal, Rust, Paint, Grate, Concrete, Hazard and Emergency for technology. Flesh, Fungus, Calcite, Membrane and Lumen cover biological surfaces. Corrosion, Invasion and Bloom bridge the two. SurfaceLibrary creates missing 64-square PNGs and materials only during initial scene creation. No global import hooks run.

The prototypes use procedural pixel motifs, shared UVs and reused sculptural forms. Long pipes and narrow supports stretch some detail. Review their UVs before production. Lumen and Emergency reuse albedo as emission. The organic mesh is an open-based visual study without traversal collision.

## Phase 05 | Human weapon presentation

Read the silhouette first at 320 x 180. Warden has a short serrated slide, polymer grip and paired amber sights. Breach uses an olive receiver, enclosed sight bridge, rail and side charging handle. Rupture uses a thick tube, a broad ribbed pump and red shells with brass ends. Amber witness marks repeat the industrial warning language. Identification bars encode the slot. The shared surface maps are original P03 metal and grating tiles at a smaller physical scale.

ArmoryArt builds flat-shaded chamfered sections with separate moving groups. The models are weapon-only. No glove rig is present. The sight picture is a fast focus pose. The reticle is authoritative. Recheck alignment after editing hold offsets, especially at narrow aspect ratios. The display-scale overlay shows slot, weapon, ammunition, progress and an expanding four-part reticle. Impact confirmation briefly adds four amber marks. The lower-right plate deliberately omits health and inventory.

## Phase 07 | Spore Hollows prototype

The landing sightline sets amber machinery and a weathered pale shell against an olive horizon, branching supports and luminous gills. A broken panel, skid scars, asymmetric shielding and an open vestibule give the capsule scale. Low paired bone spires with green tips mark forward connections. Larger silhouettes distinguish the rib field, standing rock cluster, elevated fungal crown and fissure. The gate uses successive bent ribs and a vertical living seam.

Hollow_Loam, Hollow_Shale and Hollow_Crust tint existing pixel materials. Faceted surfaces carry world-scale projections. Hollow_Mist is a separate retro profile with restricted visibility. Pools have luminous rims, contact growth has red spikes, airborne spores fill a raised volume and heat vents show amber cracks. Static motes, shared surface motifs, visibly modular openings and repeated forms are prototype limits. Review legibility, variation and apparent scale before committing to a finished biome.

## Phase 08 | The Spore Hollows

Keep the walking surface broad and low in contrast. Use charcoal shale and warm silt underfoot, cold slate in wet hollows, pale calcium at broken edges and wine-red tissue against dark recesses. Reserve the brightest mint accents for gills, paired forward markers and the living seam. Human equipment uses chipped enamel, rust and an amber signal. Differentiate hazards by silhouette as well as hue.

| Region | Characteristic forms and lighting | Fog multiplier |
| --- | --- | --- |
| Landing | Scored earth, slatted wreck, cable, split crown and amber emergency light | 0.92 |
| Crownspire clearing | Off-centre gilled plates, root buttresses and turquoise light | 1.06 |
| Vein passage | Branching vessel bundles and warm ribbed arches | 1.20 |
| Calcified chamber | Chalk whorls and mineral fans in cool light | 0.84 |
| Spore basin | Dark wet deposits, serrated danger rims and gold dust | 1.58 |
| Quiet shelter | Sparse colonies and subdued green accents | 0.76 |
| Membrane grotto | Pleated hanging septa and pink light, with a luminous seam at the exit | 1.32 |

Tower, split and fallen crowns share a tapered segmented stalk and irregular plates. Decomposer veils collect on fallen material. Smaller colonies follow inward-facing rock and group around parent growths. The negative space down the centre of a passage is part of the composition. Keep it clear when extending the kit.

HollowArtSetup writes 21 original 64 × 64 H08 textures and matching shared materials under Art. Periodic strata, stretched fibres, cellular ridges, fracture lines and wear masks pick from five tones per surface. Import with point filtering, mipmaps, repeat wrap and no compression. The existing emergency material supplies the 22nd slot. HollowPulse uses opaque double-sided surfaces with restrained displacement and emission. Keep danger silhouettes legible with motion, emission and ambient motes switched off.

Review the same view at 480 × 270 and 320 × 180. Compare the foreground gills, near guide tips and far passage with fog on and off. The Windows reference captures live under Logs/Phase08. Check that reduced detail preserves pickups, hazard rims and the exit.

## Phase 09 | Resident silhouettes

Read the body before reading an instrument. A Skitter has pale overlapping scutes, three alternating limb pairs and forked feelers. A Hollowstalker drops its narrow charcoal keel between high angled knees. A split jaw, exposed red ribs and swept sensory sails interrupt that dark profile. A Carapace carries two rows of chipped mineral plates. They fan apart during warning and settle for the charge. A Veil Drifter hangs six feeding threads from a contracting, asymmetric violet bell. Mint light stays on a few bell ribs and the internal organ.

CreatureRig builds original jointed meshes from tapered faceted segments and membrane triangles. Each part shares the Hollows point-filtered H08 surface library. Use the same calcium, enamel, charred tissue, vein, lantern and septum values as nearby growth. No default floating UI identifies residents. Keep threat preparation readable through stance. Stride phase advances with travel speed, feeding nods the head, injury pitches the body and death folds or rolls it. A dead Drifter settles to the floor. Animation is procedural and has no planted-foot IK.

Review the actual Play Mode camera captures under Logs/Phase09. The captures use a 640 × 360 world target before the final display pass. They are useful for silhouette and material review. Check warning timing, contact, motion and reduced-resolution legibility while walking as well.

## Phase 11 | VF-4 probe and telemetry glove

The off-hand rig uses original camera-space meshes and the Spore Hollows material palette. A forked receiver with a five-bar mint display rises on V. Chitin adds overlapping ochre plates. Muscle cords, sensory branches, vascular filaments, membrane buds and tapered symbiotic spines appear on the glove as their traits integrate. Higher stages add dorsal markings and limited luminous strands. The gun keeps its own mount. Idle movement respects reduced motion. No full-screen flash is added.

A stationary discharge uses a single mesh of 64 motes. Echo uses paired ticks on moving unobstructed subjects. The dark field instrument separates mint research and amber costs. Biological energy occupies the upper left only when relevant. Exposure stays with suit and vital signs. F1 can hide the transformation for comparison. Camera captures omit the immediate-mode HUD.

## Phase 12 | Expedition presentation

The title scene uses the same Crownspire and Veil geometry, moving spores, fog, low resolution and limited palette as the expedition. Laboratory and capsule assets are made of faceted equipment housings, survey jars, amber strips, twelve-sided pressure rings, restraints and a live TextMesh terminal. The star field, vessel, separating pod, rotating mineral body and canopy are original 3D meshes. The camera uses the menu's retro presentation path.

One-second hold skipping, reduced roll, restrained warning lighting and an impact fade protect the handoff. Amber instruments indicate the recovery channel. A branching tissue column connects the choices at the fissure. The departure sequence cuts from the enclosed pickup location to a separate above-canopy view. See [shot list and audio handoff](NARRATIVE_DESIGN.md).

## Phase 13 | Presentation and visibility

Low, Balanced and High connect to Performance, Balanced and Atmospheric decoration tiers. Particle capacities are 42, 116 and 210. The light budget varies from one to three optional local lights. Internal height remains independently selectable at 180, 270, 360 or 540 pixels. The renderer can omit distant creature meshes past dense exponential fog. The model is still simulated. Reduced motion dampens weapon kick displacement and disables extra gauntlet roll. The pulse augments the distinct shapes for chitin, muscular fibres, sensory buds and membrane structures. Use a landscape display for the current HUD.

## Phase 14 | Field instruments

Use dark olive surfaces, ivory type and muted gold for a focused control. Moss green marks research and red signals danger. The Windows font chain starts with Bahnschrift. Fonts come from the OS. The camera renders a living landscape behind the expedition links. Distant features keep the existing fog. Surface normals, a second sample of the existing tile, grazing highlights and mineral colour variation separate planes on moving tissue. The HUD keeps health and suit at left, firearm at right and unlocked powers between them. Exposure appears contextually. Detailed field notes live in the journal.
