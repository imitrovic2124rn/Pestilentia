# Pestilentia | Field bestiary

## Phase 18 | New observations

| Species | Field sign | Response | Research tissue |
|---|---|---|---|
| Spindlemaw | Red ducts swell on a raised neck | Cross its line or put rock between you and the thorn | Vessel |
| Ripperback | A plated shoulder drops before the rush | Sidestep, then move during recovery | Muscle |
| Siphon Wraith | A hanging membrane draws in before a dive | Watch above and clear the feeding tube | Membrane |
| Brood Sentinel | Radial plates flare by a feeding fan | Leave the nursery radius | Shell |

Observe live activity for an archive entry. Analyze compatible tissue to inspect anatomy. The [field notes](PHASE_18.md) describe habitat filters and validation limits.

## Beta 1 | Field identification

The lock follows the animal across anatomical colliders. Off-center sight uses the eye. Scanning reports an activity and condition, with ally count for Rift Hounds. Investigate a body region directly after analyzing matching tissue. A displaying Mimic Bloom initially reads as reactive tissue. The existing species archive still requires a living observation.

## Phase 15 | Field identification

| Resident | Sign and behavior | Tissue family |
|---|---|---|
| Skitter | Forked feelers, scutes and alternating legs. Grazes and flees sudden activity. | Filament |
| Hollowstalker | Dark ribbed back, paired fans and low approach before the strike. | Muscle |
| Carapace | Wide mantle and lateral plates lift before a territorial charge. | Shell |
| Veil Drifter | Pulsing bell, lantern organ and hanging feelers. Forages above ground. | Membrane |
| Ceiling Lurker | Inverted hook feet under a vault. Flexes before dropping, then climbs back. | Shell |
| Bloodweaver | Crimson feeding rings and a low gait. Investigates weakened life, consumes carrion and detritus. | Marrow |
| Rift Hound | Teal spines and a three-pronged snout. Hears local reports and angles its approach. | Muscle |
| Mimic Bloom | Rooted valves fold over the central organ and flare during defense. | Membrane |
| Pale Wanderer | High branching crown on elongated supports. Browses and moves through viable links. | Vessel |

The original four remain in the historical lab fixtures. See [anatomy](CREATURE_ANATOMY.md) and [captured models](PHASE_15.md).

Phase 09 implements four local residents. Values below are defaults in Assets/_Pestilentia/Resources/Fauna. A seed and profile reproduce the initial positions and traits. Later events depend on elapsed time, physical encounters and player actions.

| Species | HP | Walk or drift / fast (m/s) | Sight / arc | Near sense | Hearing | Recall | Decision interval |
| --- | ---: | --- | --- | ---: | ---: | ---: | ---: |
| Skitter | 25 | 1.8 / 5 | 10 m / 155° | 1.7 m | 18 m | 4 s | 0.22 s |
| Hollowstalker | 120 | 2.4 / 6.5 | 22 m / 128° | 1.7 m | 27 m | 6 s | 0.16 s |
| Carapace | 260 | 1.3 / 7 | 13 m / 192° | 3.7 m | 15 m | 4 s | 0.22 s |
| Veil Drifter | 40 | 1.5 / 3.8 | 14 m / 155° | 1.7 m | 22 m | 4 s | 0.22 s |

Near sensing relaxes facing within a short distance. Solid cover still blocks it. Hearing is the nominal radius of a unit gameplay sound in open space. Walls attenuate sounds. Free camera removes the astronaut as a visual stimulus. No species requires an audible clip to perceive a sound.

## Skitter

A small detritus gleaner. Alternating scutes protect a low segmented keel. Two pale-tipped sensory filaments flank the head. Six jointed legs alternate in groups of three. Look for them around sheltered fans and dead material. Their broad habitat tolerance lets them forage in all non-landing cover types.

They wander, investigate, approach edible fans, feed, tire, rest and seek refuge. A quiet astronaut can prompt observation. Approaching closely, moving fast or firing can scatter them. They avoid Hollowstalkers and monitor Carapaces. They have no offensive strike. Their toxic resistance is 30%. A preferred refuge is a validated home point and does not guarantee concealment.

## Hollowstalker

An active hunter with a dark rib cage, folded red sensory sails, swept limbs and an open hooked jaw. It patrols narrow passages, protected hollows, root cover, spore margins and elevated folds. It can select Skitters or the astronaut as prey. Carapaces represent danger.

Watch its head turn during observation. Health, hunger, activity, fear, confidence and range affect the delay before engagement. It can sample four flanking positions, stalk at 1.2 m/s and accelerate into pursuit. A short close encounter can skip stalking. It withdraws when hurt or threatened. If contact breaks, it visits the last observed point and samples up to three nearby destinations until memory expires.

The lunge deals 28 impact damage within 1.64 m and a 104° arc. Preparation lasts 0.46 s, the active window 0.27 s and recovery 0.57 s. Cooldown is 2.2 s from commitment. Killing prey reduces hunger. Toxic resistance is 30%. Cover sampling is local, so an unobstructed direct approach is common.

## Carapace

A territorial grazer with a dark underbody, six load-bearing limbs, paired calcified mantles and forward hooks. It feeds around roots, minerals, sheltered growth and spore margins. It tolerates small residents and treats Hollowstalkers and humans as potential intruders. Kinetic resistance is 48% and impact resistance is 42%.

The home range is 3.6 m. Watch the mantle open after about 0.62 s of sustained detection inside 7 m. With continued intrusion beyond 2.3 s inside the 5 m defense radius, or injury during intrusion, the grazer can commit to a straight charge. Withdraw while it warns. Beyond the 9 m leash it prioritizes return. An intruder leaving sight ends the warning and ordinary feeding can resume within home range.

Charge damage is 36 impact within 1.94 m and an 88° arc. Preparation lasts 0.75 s, activity 0.86 s and recovery 1.15 s. Cooldown is 4.6 s. The charge has a fixed heading and can miss. A visible display does not guarantee an unobstructed charge lane.

## Veil Drifter

An airborne colonial feeder. An asymmetric ribbed membrane surrounds a luminous organ and six trailing feeding threads. It inhabits elevated folds, root cover, spore margins and mineral chambers. The bell contracts faster with travel. Individuals seek airborne feeding points above colonies, investigate sounds and gain altitude while escaping danger. They avoid Hollowstalkers and watch approaching humans.

Preferred altitude is 2.15 m above the chamber reference floor. Local steering checks actual clearance, with an operating band from 0.9 to 3.6 m. Flight stays in the home chamber. Toxic resistance is 85%. This species has no attack, spore cloud or long-distance migration.

## Evidence and boundaries

The sandbox recorded independent feeding, movement, a warning followed by a single damaging charge and weapon damage on each species. The procedural test isolated a hunt by holding prey still, then checked loss of contact, search and injury response. These observations establish specific behaviors under controlled conditions. They do not establish consistent capture rates against fleeing prey.

Remains retain identity, location and time of death for the session. Scavenging corpses, reproduction, inheritance, decomposition, nutrient exchange, population balance and player assimilation remain outside Phase 09. Audio slots are empty. The [roadmap](ROADMAP.md#phase-09---autonomous-organisms) records verification scope and unresolved tests.

## Phase 10 | Feeding and life cycles

The Phase 09 observations above describe the original sandbox. The generated world and Ecosystem_Lab add the rules below. A juvenile uses the adult body and clearance. Its age gates reproduction. No inherited attributes or separate juvenile art are in use.

| Resident | Compatible sources and energy per unit | Ecological behavior |
| --- | --- | --- |
| Skitter | Veil 1, Crown 0.85, carrion 1.25, detritus 1.4 | Favors useful remains. Visible flight by nearby fellows can prompt shelter seeking. Pressure and threats favor dispersal. |
| Hollowstalker | Carrion 1 and live prey from the species relationship table | Hunts when sufficiently hungry, takes flesh from a successful kill and can revisit visible fresh remains. Its brood requires local prey. |
| Carapace | Veil 0.54, Crown 0.73 | Heavy grazer with high competition cost. A contested home can move to a local fan or another compatible chamber. Occupancy is shared. |
| Veil Drifter | Elevated growth 1 | Feeds above a colony and carries a small fraction of yield. Travel can deposit it into a bounded nutrient pool. Flight between habitats requires a clear link. |

The colony-feeding values are configured in Resources/Ecosystems. Initial relationship categories remain in Resources/Fauna. Remains pass from fresh to detritus and eventually disappear. Habitat capacity, hunger and cooldowns limit brood production. See [ecosystem design](ECOSYSTEM_DESIGN.md) for tests and current balance.

## Phase 11 | How residents identify the astronaut

Recognition runs after actual sight including range, arc, cover, observation camera and landing refuge restrictions. Separate hearing, injury and memory remain active. F1 creature inspection retains the last sight evaluation, signature strengths, novelty, alarm, core territory, relationship and current utility adjustment. It cannot reveal a player's unseen transformation to a resident.

| Resident | Response to a familiar astronaut | Discharge |
| --- | --- | --- |
| Skitter | Echo filaments improve recognition. A quiet, slow approach can be ignored. Rapid motion, sound or injury can still cause flight | Strong flight response |
| Hollowstalker | Hunger increases the priority of familiar prey. Recognizable plates combined with low hunger or fear can make the astronaut register as danger | Moderate fear, no forced retreat |
| Carapace | Plates improve recognition outside the defended core. The inner zone still permits warning and charge | Resistant |
| Veil Drifter | A familiar stationary astronaut can be ignored. Moderate motion can reduce observation utility | Weak response |

Recognition thresholds in FieldKit follow species order. Familiarity adds the relevant plate or filament cue to the alien signature. A selected target can change Observe, Stalk and Pursue scores. Existing eligibility, competing targets, commitment, fear and territory still determine the winner.

## Phase 12 | Campaign observation

Encounter records come from live scans. A recorded feeding action offers an alternative to the matched-tissue analysis objective. No mandatory objective requires a kill, a specific hunter encounter or a rare migration. A checkpoint reconstructs living residents and linked remains. Perception resumes from local sensory input. The scientist's notes distinguish observations from speculation about the Nexus.

## Phase 13 | Reading behavior

Skitter glances intermittently at rest. The hunter lowers into its stalking posture. Carapace plates lift into the warning and the thorax moves with its stride. The Drifter contracts before discharge. Alert, strike, injury, feeding, footfall and death events have distinct species timbres. Equivalent short single-point goals retain their current path. Physical movement, perception, territorial rules and predation still run when a mesh is culled.
