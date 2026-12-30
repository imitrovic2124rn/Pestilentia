# The Spore Hollows | Beta 1 art and traversal

## How to read a room

Search above the doorway for paired horns, the central luminous spindle and the thin strand across the arch. HollowGeometry assigns the accent to the next main-chain room at depth zero. Side routes retain a plainer rib. This is a static direction of travel. A return objective can lead the other way. The capsule keeps its amber lamp, exposed equipment and supplies. Broken conduits lead the eye away from the metal hull toward the biological forms.

## Geometry and navigation

SpatialLayout produces eleven points per connection including room centers. The intervening span bends sideways and gains a sine profile with fixed endpoints. The remaining grade budget is max(0, 0.39 × horizontal span − absolute rise). Dividing by π bounds the extra slope. Bridges gain up to 2.25 m. Lower paths dip by 54% of the same allowance. Fallback layouts omit this displacement. Walkable surfaces, actor routes and validation consume the same graph. This creates changes in elevation along the route. It does not add stacked navigable floors or require jumping or assimilation.

HollowGeometry varies the shoulders and roof, narrows the upper section of enclosed passages and opens the sides of crossings. LivingStone adds tapered elbows, diagonal tendons, secondary forks, hanging mineral teeth and projecting rock supports. Deck and parapets participate in collision. Fine strands, arch trim, outer fins and edge growth are visual. Keep the center lane free and verify with WorldChecks.Traverse whenever adjusting these dimensions. Check the outer rails with large bodies before widening agents. Habitat anchors and hazard trigger cells still use the procedural placement rules. Population places flowering aerial stock at anchor-relative heights from 1.62 to 2.64 m in four tiers, retaining the prior 1.85 m fallback if the vertical ray is obstructed. Veil Drifters can feed on elevated stock. CanopyRoute continues to probe a real ceiling and landing clearance for each Lurker.

HollowForms adds a second crown layer and trailing vessels, hanging veil ends and calcified cavities. HollowRelief adds damaged capsule detail. The existing weave and colony families share the new surface language. Low, Balanced and High share the critical geometry. Optional colonies, atmospheric particles, local lamp budget and pulse strength vary independently of the route. Biological motion changes visible surfaces without moving collision. Reduced motion suppresses pulses and sky drift.

## Making the surfaces

HollowArtSetup.Pigment maps a 128-square grid back into periodic 64-cell patterns. Trigonometric warps bend the grain. Seed-independent integer noise breaks up palette bands. Shale, Silt and Sediment use seam thresholds. Septum, Bast and Vessel use interrupted fibre bands. The other refreshed maps are Seep, Calcium, Sinew and Carapace. The ten original PNGs are stored under Assets/_Pestilentia/Art/Textures with the H08_ prefix. Point sampling preserves the pixel edges. No third-party textures or additional packages are required. The committed maps are ready to use. Run the broader art setup in an isolated project if changing the recipe and review its other generated assets before copying maps back.

StoneMesh projects UVs along the dominant face axis. GeneratedWorld.Surface clones selected terrain material slots, binds their maps to HollowStrata and varies a world phase using stream 618. A second, transposed sample at a broader scale distorts fine UVs. A world-space modulation crosses triangle boundaries. Vertex color darkens room margins near the ground. Wetness strengthens grazing reflections. The URP shader uses the main light, shadow attenuation, additional lights and fog. HollowPulse adds changing highlights and grain to living surfaces. SporeSky projects a stepped atmosphere, ringed body and moving bands behind the world. This is an artistic sky, with no time-of-day simulation.

## Regional lighting

BiomePresentation maps CalcifiedChamber to Calcified shelf, VeinPassage to Vascular deep, SporeBasin to Spore basin, MembraneGrotto and QuietShelter to Quiet grotto and the remainder to Humid colony. The air color, fog, motes, light placement and ambience follow the local region. The visual transition uses exponential smoothing. Air changes apply across the current view, including distant rooms. The preset budgets allow one, two or three unshadowed accent lights in addition to the capsule, with particle caps of 42, 116 or 210. Directional shadow resolution still follows the existing rendering configuration.

## Inspection and resource ownership

In a development world open F1 and the biome controls. Use the room buttons to visit a habitat. Field gallery uses the live world as its test area. Inspect a site or use Next crossing to move the observation camera. The viewpoints are generated and may need manual adjustment. Compare motion, emission, surface variation and optional dressing. Use Scene view for placement, habitat clearance and grade lines. Use Unity's Physics Debugger to compare decorative and physical silhouettes. The ordinary Windows build excludes the development panel.

The world owns terrain material instances and baked meshes. Static Fine detail releases its CPU mesh copy after baking. Keep that mesh render-only. The biome owns the sky material and regional effects. Review the [measurements](PERFORMANCE_REPORT.md) before adding further geometry. Generation version 2 rejects earlier locations because the heights of valid standing surfaces changed. See [comparison frames and open gates](PHASE_16.md).
