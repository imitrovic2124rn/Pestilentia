# Pestilentia | The Spore Hollows ecosystem

## Phase 17 | Depth preferences

Depth bands affect production, stock, climate and risk. The first population placement pass favors the species-specific ranges on WorldGenerationProfile. Habitat and clearance checks still apply. Closed links reject new migration requests. [Generation details](WORLD_DEPTH_ARCHITECTURE.md).

## Beta 1 | Observation

The VF-4 reads HabitatState.Pressure from the current region. Above 0.70 displays High, above 0.38 displays Moderate, otherwise Low. This combines capacity load and food supply. It cannot predict an attack. The instrument reads existing animal decisions and wound state without advancing the ecosystem clock. Climate names represent existing archetypes.

### Decomposition sites and measured outcomes

After the initial census a compatible Bloodweaver site without resident predators can receive a fallen Skitter. A clear approach and fit on the ground are required. This uses ordinary population registration, death, biomass and decay. Restore discards the generated remains before recreating saved bodies and stocks. No free replacement meal is supplied during play. Scavengers prefer nearby linked regions containing remains but still need a valid path and local perception.

In the 180-second BALANCED trials the scavengers fed on −885 and 137, while the single scavenger on 34917 disappeared. DEVELOPMENT_FAST lost all scavengers by 180 seconds. The first untuned trial also lost all Lurkers. After reducing the energy demand over time for ambush and stationary residents, all three worlds retained the original Lurker at the sample endpoint. Full starting and ending counts appear in [the simulation log](Phase15/Ecology.txt).

## Phase 15 | Nine species

Region counters, diet tables, relationship rows and the player recognition profile now cover nine residents. Human is the last relation column. The four historical lab residents remain the control group. Standard expeditions vary prey counts, roll for pack presence and the large browser, and distribute scavengers and blooms among compatible sites. A successful pack start requests two to four animals in one region. Available space and the population cap can reduce the group. The first chamber stays clear.

Lurkers need a ceiling anchor and return path. Blooms remain rooted and draw from visible nearby detritus. These two species cannot take ordinary migration links. Bloodweavers compete for finite food. Hounds use local voices and sight, avoid simultaneous commitment and lose confidence around injured allies. Browser travel uses the existing graph and clearance tests. These choices allow local extinction. Review [trial results](PHASE_15.md) before tuning.

## Design and ownership

Every resident has one physical body, a Health component, a CreatureMind and an independent life history. Species can disappear. There is no replacement quota. Regional summaries describe the residents and their food. A reported hunt requires a lethal physical strike on compatible prey. The astronaut can observe, avoid, consume a limited resource or disturb an encounter.

WorldGenerationCoordinator creates Population after the region graph, static clearance, biome and player are ready. Population owns the creatures, meshes, listener lifetime and an Ecosystem. That instance owns the clock, regional snapshots, trial controls and ledger. FoodCycle implements meals and remains. Dispersal evaluates births, territories and movement. The ecosystem panel reads the same state. Regeneration disconnects the old listeners, invalidates meals and clears the old registries. A new generation does not load previous ecological state.

## Time and profiles

One tick is 0.05 simulated seconds. A frame can process up to 12 ticks with at most two seconds of pending time. An overloaded run can advance more slowly than the requested multiplier. Application pause stops scheduling. In F1 pause ecology to step once. This freezes the simulation clock and individual AI. The player, Unity physics and incoming weapon or hazard damage are independent of that debugging freeze. Use the application pause to freeze gameplay.

| Setting in seconds unless noted | DEVELOPMENT_FAST | BALANCED | SLOW_ECOLOGY |
| --- | ---: | ---: | ---: |
| Needs / renewable resources | 0.5 / 2 | 0.5 / 2 | 0.5 / 2 |
| Region survey / history | 2 / 3 | 5 / 10 | 5 / 10 |
| Dispersal / brood checks | 5 / 6 | 12 / 15 | 30 / 35 |
| Maturity / brood cooldown | 28 / 45 | 100 / 135 | 240 / 300 |
| Movement cooldown | 28 | 65 | 120 |
| Hunger multiplier | 1 | 0.65 | 0.32 |
| Starvation grace | 42 | 100 | 210 |
| Decay duration | 32 | 85 | 180 |
| Base growth in units/s | 0.022 | 0.013 | 0.006 |
| Living cap | 112 | 64 | 64 |

Configuration lives in Assets/_Pestilentia/Resources/Ecosystems. Use positive interval multiples of 0.05 s. The clock rounds intervals to ticks. Profiles contain initial counts, biological demands, mass, brood chance, diets and resource transfer coefficients. Creature definitions provide the relationship matrix, senses and attack data. Temporary settings live with the current session.

## Energy and competition

| Resident | Sources | Demand | Brood chance per eligible evaluation |
| --- | --- | ---: | ---: |
| Skitter | Veil, Crown, carrion and detritus | 0.8 | 72% |
| Hollowstalker | Hunted prey or fresh carrion | 1.5 | 24% |
| Carapace | Veil and Crown | 2.1 | 32% |
| Veil Drifter | Elevated colony | 0.75 | 50% |

The [bestiary](CREATURE_BESTIARY.md) lists the nutrition multipliers. Veil fans occupy habitat anchors and growth margins. A feeding site near a Crownspire can provide 1.65 units and recover at 1.35 times the base rate. Other producer sites hold one unit. Aerial points represent separate yields above the ground colony. Ground fan scale follows remaining stock. Only the small growth changes, leaving solid landmarks and routes intact.

Food selection tests room, sight distance, solid occlusion, diet, available fraction, grazer range and other feeders. Lower competition tolerance reduces a crowded site's appeal. Local flight by visible group members can trigger shelter seeking. Hunters remain independent. No invisible transfer of food between mouths occurs. A nearby feeder takes up to 0.22 times demand per second and cannot take more than remains or more than its hunger requires. The human E interaction transfers 0.5 unit to one inventory sample. The footprint counts these harvests separately from preplaced pickups.

A stock below 0.025 unit rests until it reaches 16% capacity. Growth scales with regional productivity and falls with hazard and disturbance. Nutrients can add at most one more base increment each update. Carcasses keep identity, time and region and provide species-specific biomass. A successful hunter eats from that stock immediately. Decomposition removes mass linearly. After 45% of the decay duration or below 45% remaining, detritus becomes Skitter food. Up to 35% of decayed mass enters a two-unit regional pool. Remaining matter and bodies are removed on depletion or overflow beyond 18 at renewal. Drifters retain up to 0.25 unit of dispersal material, deposit a fraction after moving two metres and release the remainder upon changing rooms.

Hunger rises more slowly at rest and increases during fast movement. Fatigue encourages rest. At 99.5% hunger a fasting timer begins. After grace, 1.2 environmental damage per second is applied through Health. Feeding below threshold clears fasting at the next check. Starvation is a damage cause and does not fabricate a threatening attacker. Hunger below 0.37 suppresses predatory targeting. A contact held for over 12 seconds can be excluded for a memory interval. Prey must still be sensed. Danger, visibility and cooldowns govern actual strikes.

## Residents and movement

A region's capacity combines its area, roof, available stock, risk and disturbance. The occupancy measure sums demand. Pressure combines load relative to capacity with the fraction of food missing. Predator pressure compares the number of hunters with the local Skitter count plus one. Capacity gates brood production and influences departures. It never deletes residents.

A parent needs maturity, at least 0.2 consumed units, at least 70% health, hunger under 0.45, fear under 0.3, habitat quality over 0.42, time since last birth, spare capacity and a compatible spawn. Hunters also require multiple local Skitters. A successful parent pays hunger and enters cooldown. A new body starts age zero with its own traits and the species' usual collider. Reproduction is an abstract brood at a habitat anchor. It has no genetics.

A resident can choose a better connected neighbor under hunger, disturbance, predation or competitive pressure. Only compatible non-landing habitats with an anchor and sufficient width qualify. A route is sampled for physical clearance every 0.45 m or closer. Ground and aerial residents traverse the actual path. Drifters use an offset of 1.1 m in transit. An interrupted journey can fail. A 60 s timeout and a movement cooldown bound repeated attempts. Region membership follows physical room entry. A transfer records one emigration and one immigration. A grazer can abandon a shared feeding territory, establish another near food or change home locally after sustained pressure. A suitable site is not always available.

For every region and species the test checks that current count equals initial count plus births, arrivals and development additions, minus deaths, departures and development removals. The hard cap is separate from regional capacity. Death leaves the living count immediately. Corpse disposal does not count as another death.

## Observation and experiments

Open **Pestilentia > Open Ecosystem Lab**, enter Play, then open **F1 > Ecosystem**. In the Windows development player select **F1 > Ecosystem Lab**. The controlled layout uses standard 7843. It starts with 14 bodies including one deliberate death for decomposition. The room buttons visit colony 1, hunt 6, grazing 5, scarcity 4 and decomposition 7. Free observation suppresses ordinary player visibility, movement interference and noise. F6 returns to first person. Use the Creatures panel to focus a specific resident. The older Ecology_Sandbox preserves its individual stations by suppressing automatic breeding and migration on its original fixture.

Select an ecology profile and a trial, then reset. Baseline leaves the fixture alone. PredatorRemoval removes the selected fraction of hunters without generating kill biomass. Scarcity exhausts region 6 and reduces its production to 4%. Disturbance adds a regional pulse and a loud local sound. Pressure attempts eight additional Skitters in region 6. The lab already has a separate poor habitat in region 4. Trial comparisons below are global.

Graphs show sampled counts, renewable stock, carcass stock, cumulative consumption and regeneration, cumulative vital events and selected-region disturbance. The timeline filters by region, species, event text and individual ID. Map layers use gray for low and gold for high. Routes show accumulated arrivals and currently queued paths. Regional values refresh on surveys and population changes. Individual stocks also update between surveys. Gunfire, strikes, hazards, deaths and collection add bounded disturbance. Footprint totals are descriptive and do not classify intent.

The F1 export saves UTF-8 JSON under Application.persistentDataPath/Ecosystem with a unique name. The ledger holds the last 360 samples and 768 events, cumulative counters, seed, layout version, profile configuration, regions and player footprint. Event filters affect display only. A late export can omit older event details. Initial distribution uses separate seeded streams. Later outcomes can diverge with physics scheduling, player intervention and camera-dependent decision frequency. The Play Mode runner advances the real clock in controlled bursts. Unity physics triggers and rendering do not run once per inner tick. These results are simulation experiments, not real-time playthroughs.

## Measurements

See [interactive comparison](../Logs/Phase10/Experiments.html) and the five JSON records beside it. Recorded by EcosystemChecks on DEVELOPMENT_FAST, EXPLORATION_STANDARD 7843. The matched horizon is 180 simulated seconds. Population columns are Skitters, Hollowstalkers, Carapaces and Drifters. Deaths include the starting fixture. Developer removals are separate.

| Run | Living by species | Births | Deaths | Hunts | Transfers | Stock | Consumed | Scavenged |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Baseline | 11 / 2 / 2 / 3 | 12 | 8 | 6 | 39 | 21.14 | 38.38 | 3.52 |
| Predator removal | 27 / 0 / 2 / 3 | 20 | 1 | 0 | 56 | 14.55 | 56.89 | 0.35 |
| Scarcity | 15 / 2 / 2 / 3 | 13 | 5 | 4 | 33 | 15.47 | 37.75 | 2.46 |
| Disturbance | 10 / 2 / 2 / 4 | 14 | 10 | 8 | 35 | 21.47 | 39.98 | 4.50 |
| Pressure | 15 / 1 / 2 / 3 | 8 | 9 | 4 | 45 | 18.37 | 45.67 | 3.04 |

The removal trial had more Skitters and less remaining stock. Both the scarcity and pressure trials ended with 15 Skitters despite different initial numbers. The disturbance pulse decayed and hunting remained active. At 600 s the baseline contained 26 / 0 / 3 / 3 after 29 births, 11 deaths, six hunts and 157 transfers. Hunters disappeared. Long-term persistence of the complete food web is an open balance problem. These are individual trials, not statistical estimates.

Stress runs used seed 34917, 107 sources, combat and reproduction disabled, 20 warm-up updates and 100 timed Editor updates. One physical tick ran per measured update. Memory covers the whole Unity Editor. Motor time is the mean of a smoothed timer.

| Living | Reduced | Editor update | Tick | Motor | Allocated |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 25 | 22 | 4.017 ms | 0.269 ms | 0.140 ms | 747 MiB |
| 50 | 47 | 4.585 ms | 0.617 ms | 0.344 ms | 749 MiB |
| 100 | 97 | 6.805 ms | 2.099 ms | 1.332 ms | 752 MiB |

Movement accounted for most measured tick time at 100. Neighbor checks and clearance tests remain local physical work. Distant residents retain identity and update needs, but sense less frequently and animate less often. Recheck dense near-camera crowds and long accelerated runs before raising limits. No standalone FPS target follows from these timings.

The PlayerRelation hook can modify an individual observer's interpretation of the astronaut. Existing damage, exposure and movement interfaces stay available to future work. No transformation, inheritance or Phase 11 progression is active.

## Phase 11 | Shared specimens and energy

The food ledger now includes player absorption as well as harvesting. A successful extraction consumes 0.5 from the same Meal used for feeding. Carcasses retain species attribution while decaying. Species casts are finite independent finds at initial habitat positions. Harvest, absorption and casts apply different local disturbance values listed in [field biology](EVOLUTION_DESIGN.md). Existing generic sample supplies contribute regenerative matter. No growth comes from a scan.

Veil fans supply metabolic energy. Regeneration additionally permits remains, Tolerance permits crown sap, and Signature exposes elevated Drifter stocks. Bright pods identify these optional high colonies. A full energy reservoir prevents absorption. A full specimen category prevents extraction. The footprint records local disturbance separately from kills and ammunition use. Normal scene replacement regenerates local sources while keeping the player's bounded inventory. Persistent regional depletion is deferred.

## Phase 12 | Expedition continuity

The campaign uses BALANCED on the Standard layout. The expedition summary reports cumulative local disturbance and recorded scientific activity. No morality or kill rank is assigned. Region histories, food stocks, residents, clock and carcasses now have a campaign checkpoint representation. In-flight behavior, path intent and timing details are transient. See [save boundaries](SAVE_SYSTEM.md).

## Phase 13 | Controlled trials

Ecosystem_Lab seed 7843 uses DEVELOPMENT_FAST. The accelerated baseline covered 36,000 fixed steps or 1,800 simulated seconds. Final counts in Skitter, hunter, Carapace and Drifter order were 33 / 0 / 3 / 3. Births 68, deaths 43, hunts 6 and transfers 637. The first retained census is at 723 s and already has no hunters. From then on the retained population range was 28–41. This is an extinction outcome worth investigating with repeated seeds and the slower campaign configuration. It is not evidence of equilibrium. No forced replacement or designer rescue was added.

| Experiment at 180 simulated seconds | Counts | Hunts | Transfers |
|---|---|---:|---:|
| Baseline | 11 / 2 / 2 / 3 | 6 | 40 |
| Predator removal | 27 / 0 / 2 / 3 | 0 | 56 |
| Scarcity | 15 / 2 / 2 / 3 | 4 | 33 |
| Disturbance | 11 / 2 / 2 / 4 | 9 | 35 |
| Pressure | 16 / 2 / 2 / 3 | 5 | 45 |

The coordinated experiments use the same starting layout, different interventions and bounded census and event histories. Counts and migration are sensitive to timing and perception. The accelerated trial is separate from ordinary player pacing.
