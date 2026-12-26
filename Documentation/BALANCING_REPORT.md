# Alpha balance decisions

| Item | Existing tuning retained | Phase 13 change |
|---|---|---|
| M-7 Warden | 28 per hit, 320 rpm, 1.35 s reload | Compact mechanical tail, eased draw and magazine roll |
| K-12 Breach | 18 per hit, 660 rpm, 1.9 s reload | Short alternating noise envelope and bounded impacts |
| S-4 Rupture | 8 × 12 before resistance, 75 rpm, 0.6 s per shell | Longer report and individual shell tilt |
| Human movement | Existing acceleration, coyote window, buffered jump, step and slope limits | Grounded stride feedback, landing intensity, focus handling and restrained viewmodel kick |
| Residents | Skitter 25, Hollowstalker 120, Carapace 260, Veil Drifter 40 health | Ease into warnings and crouches, smooth stride intensity, differentiate idle, weight and wind-up. Skip equivalent local targets under 5 cm |
| Habitat | Keep existing regeneration, births, predation, migration and death rules | Separate graphical cost from population and AI |
| Adaptation | Seven traits and original recipes, research requirements and opportunity costs | Gauntlet posture follows stage and powers. New per-power feedback. Evaluate all 128 ownership masks independently of acquisition prerequisites |

The weapon roles still differ in accuracy, cadence, resource costs and range. No statistical retuning is justified by scripted travel alone. Resource pressure and ammunition use during ordinary pursuit still need player data. The crash basin remains the initial recovery area. No new scripted spawns.

[Field biology](EVOLUTION_DESIGN.md) lists all seven costs and drawbacks. Chitin and Muscle total 27 assimilation. Echo, Repair and Spores bring that build to 65. Dash costs 18 energy for 0.2 s with 2.5 s recovery. Echo costs 15 for 4 s with 10 s recovery. Spores cost 27 for 3 s with 13 s recovery. Keeping the human body avoids metabolic upkeep. No prescribed end-state wins every encounter. See QA_REPORT for executed tests and evidence limits.

## Observed encounters

The sandbox guard observed and warned before the attack prepared, leaving the astronaut at 64 health. A separate hunter captured prey, searched after losing contact and retreated. All four trace targets resolved. The scripted campaign did not model missed shots or scarcity during a prolonged fight. M-7 starts with 12 + 48, K-12 with 30 + 120, S-4 with 6 + 24. Keep these baselines while collecting survival, ammo and route data. The fast lab lost all hunters in the 30-minute run. Repeat it across seeds before deciding on changes to reproduction or migration.

## Phase 14 | Provisional expedition tuning

| Weapon | Loaded | Spare | One wreck cache |
|---|---:|---:|---:|
| M-7 | 12 | 36 | 8 |
| K-12 | 24 | 48 | 12 |
| S-4 | 5 | 10 | 3 |

The cache replenishes the currently held weapon once. The VF-4 case no longer grants extra rounds. Original damage, weapon cadence and creature health remain unchanged. The Breach trades sustained fire for a short reserve, the Rupture favours emergency use and the Warden rewards precision. Check ordinary completion times and ammo expenditure with human testers before further changes.
