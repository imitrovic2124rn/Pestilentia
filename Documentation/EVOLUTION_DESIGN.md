# PESTILENTIA | Field biology

Phase 11 implements one field expedition in the Spore Hollows. The scientist can reach the fissure without accepting an implant. No discovery chooses an ending. Why this tissue can integrate remains unresolved.

## First observation

1. Start Procedural_World or use **Pestilentia > Open Evolution Lab** and enter Play. Leave F1 closed and use first person. V raises the VF-4 and suppresses weapon input. V stows it. No need to hold the trigger.
2. Track the center of a living organism for 2.5 seconds within 8 m. A successful scan records its current action. A different action can provide another record. Scanning a cast, food fan, crown formation or remains takes 2 seconds. Intervening solid geometry, switching targets, range, harm and stowing interrupt acquisition. Time continues during observation.
3. Look down at the small three-pronged casts with bright tips. E recovers material within 2.5 m. Taking a cast is enough to obtain its material. Scan first to identify the source from that cast before it disappears. You can instead scan its living counterpart. Existing supply samples provide regenerative matter.
4. B opens Biological Analysis. A scan identifies the trait. Analyze a matching sample to establish research without using up the sample. Select a candidate, inspect its costs, review, then confirm. Cancel or close with B or Esc to retain the samples. The field device blocks ordinary controls. Creatures and hazards remain active, so choose cover.
5. Select an integrated ability in B to assign it to Q or G, or remove it. Only two can be equipped. A replacement keeps its cooldown and its mutation. F absorbs a compatible source when the prompt is present. E continues to extract specimens. Guns, medical supplies, repairs and ordinary interactions remain usable.

## Evidence and costs

Each specimen type holds eight units. Each listed cost uses one of each named sample, after that material has been scanned and analyzed. Sources include casts at starting habitats, finite carcasses, Veil fans, crown growths and nodules. Scans grant no biomass. A cast increments the sample ledger and adds up to 0.01 regional disturbance. A harvest withdraws 0.5 food units and adds up to 0.08. Absorption costs 0.5 units and adds up to 0.12. Renewal follows the local production rules. Carcasses decay, can be scavenged and never renew. Failed collection leaves stock intact.

| Adaptation | Source and sample | Gain | Cost of living with it | Assimilation |
| --- | --- | --- | --- | ---: |
| Chitin Integration | Carapace chitin | Kinetic +20, impact +15 and biological +10 resistance points | Ground speeds ×0.92, jump height ×0.90, footstep noise ×1.20 | 12 |
| Predatory Musculature | Hollowstalker contractile tissue | Sprint ×1.15, acceleration and jump ×1.20, air control ×1.10, Dash | Sprint costs 2 energy/s and makes 25% more noise. The sprint bonus needs fuel | 15 |
| Echo Perception | Skitter sensory filament | Temporary movement marks | Kinetic resistance −5 points and an activation cost | 10 |
| Symbiotic Regeneration | Veil biomass and regenerative matter from nodules | Recover 1.5 HP/s after six seconds without damage. Biological resistance +10 points. Process remains | Automatic recovery spends 2 energy per HP. Toxic resistance −5 points | 15 |
| Spore Discharge | Veil Drifter membrane | Local deterrent | Exposure resistance −8 points and the largest activation cost | 13 |
| Mycelial Tolerance | Crownspire vascular tissue | Toxic +30, corrosive +22, exposure +35 points. Process crown sources. Combined with Regeneration, absorption yields 25% more | Impact resistance −8 points | 10 |
| Symbiotic Signature | Veil biomass, sensory filament and spore membrane | Familiarity, 10% quieter steps and access to elevated colonies | Hungry predators can favor the astronaut over other prey | 20 |

Signature also requires two distinct living observation records, at least 45 assimilation, Regeneration and one structural adaptation. Chitin plus Musculature produces ×1.058 sprint and ×1.08 jump. The seven definitions allow a combined 95. Conflicts are supported and tested on a clone. No shipped pair is mutually exclusive.

## Energy and responses

The initial reservoir is 100. The HUD appears for energy users. There is no passive refill. All metabolic builds can use Veil fans, each worth 25 energy before synergy and the capacity clamp. Signature unlocks contact with luminous elevated food stocks already shared with the local food web. These upper growths are optional destinations. Main links and the exit require no special reach or mutation.

| Power | Energy | Duration | Cooldown | Limits |
| --- | ---: | ---: | ---: | --- |
| Dash | 18 | 0.2 s | 2.5 s | Ground or air. WASD or forward. 19 m/s, capped at 3.6 m. Motor collisions stop the burst. Standard vertical physics continue |
| Echo | 15 | 4 s | 10 s | Visible moving residents within 13 m and above 0.24 m/s. No persistent tracking or marks through rock |
| Spores | 27 | 3 s | 13 s | A stationary 5 m cloud with a clear path to the resident. Fear floors for Skitter, hunter, Carapace and Drifter are 1, 0.36, 0 and 0.14 |

Cooldowns begin at activation. Pausing stops timers. Biological repair does not mend a suit. Human equipment can absorb residual damage and seal against exposure. Ordinary movement, medicine, evasion and ammunition remain the human alternatives.

## Identity and lifecycle

Exposure is reversible contact. Only an explicitly accepted adaptation advances ordinary assimilation. The state records the ordered adaptations, their contributions and previous stage. Thresholds are Human 0–14, Adaptive 15–34, Hybrid 35–59, Symbiotic 60–84 and Assimilated 85–100. Human and alien signatures are independent. A familiar pattern may ease an encounter while making the astronaut more attractive prey. See the [bestiary](CREATURE_BESTIARY.md).

The serializable expedition is held in memory for one local player. Scene loads, death, respawn and regeneration preserve discoveries, specimens, contributions, equipped powers, remaining fuel and cooldowns. A new body clears ongoing effects, scan progress and pending consent. A regenerated world has fresh local sources. The survival reset in F1 clears inventory. The separate evolution reset clears the expedition. A new Play session or player process starts human. No disk saves, reversal treatment, campaign flags or ending selection are implemented. Future narrative systems can read the decision history without equating exposure with choice.

## Lab and balancing

Use **F1 > EVOLUTION / DEV overrides**. The lab uses Standard seed 7843. A visits living grazers and casts. B returns to the capsule for controlled grants. C visits the corridor with a low barrier and a taller dash stop. D visits the risk region. Try the damage and exposure controls there. E visits mixed species. F visits renewable food and finite material. Controls grant samples, research, requirements or acquisitions separately. The assimilation slider changes identity independently of traits. The full build selects all seven. Reset to human to clear it. Inspect movement, damage, maintenance, equipment and the selected creature's last evaluation. F6 observation blocks abilities. Debug grants can create synthetic records marked DEV.

Tune FieldKit, Sample_* and Trait_* in Resources/Evolution. The [architecture](TECHNICAL_ARCHITECTURE.md) covers evaluation order. The [visual direction](VISUAL_DIRECTION.md) describes the rig. AudioCue exposes Scan, Discovery, Integration, Acquired, Stage, Dash, Echo, Spores, Consumption and Regeneration. Future production should supply a short scanner tick, discovery tone, paired seal and tissue sounds, stage accent, breath burst, resonant click, membrane vent, intake and repair loop onset. No new sound pack or synthesized audio is included.
