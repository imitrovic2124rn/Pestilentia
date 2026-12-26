# Sound library | 0.1.0-alpha

No WAV, OGG, MP3, tracker or imported music files were present at intake. All 77 new mono 22,050 Hz 16-bit WAV files are original. Tools/compose.py writes them to Assets/_Pestilentia/Resources/Audio using Python 3 standard library oscillators, frequency sweeps, filtered seeded noise and offset envelopes. No external samples or reference tracks. Run python Tools/compose.py from the root to regenerate. Keep adjacent Unity metadata.

| Files without .wav | Use |
|---|---|
| Metal, Mineral, Chalk, Organic | Footfalls and hit responses. Explicit surface components take precedence. Mixed terrain falls back to habitat, so material is approximate. |
| Gear, Jump, Land | Stance changes, sprint transitions, takeoff and impact. Stride follows grounded displacement. Pitch and gain vary by movement. |
| Warden, Breach, Rupture | Single report with delayed slide, automatic transient and heavy close burst respectively |
| Dry, Cycle, Equip, RemoveMagazine, InsertMagazine, InsertShell | Weapon timeline. Impact throttle 40 ms |
| Heal, Damage, Terminal, Collect, Warning | Suit, records, pickup and exposure. Some notices share Collect |
| Scan, Echo, Dash, Spores, Growth | Probe, powers, integration and metabolic responses |
| Click, Record | Menu selection and progress |
| Survey, Alarm, Evacuation, Launch, Entry, Impact, End | Opening timeline and common closing accent |
| Hull, Pool, Tissue | Sporadic local capsule, hazard and crown sources. Pool is a generic hazard cue |
| Skitter, Hollowstalker, Carapace, VeilDrifter each followed by Step, Alert, Attack, Hurt, Death, Meal | 24 species variants. Voices follow gait, feeding, alert, strike, damage and death. The Drifter uses a high suspended pulse, the hunter a low growl, the grazer a noisy shell knock and the Skitter a short click |
| Cave0 through Cave6 | Nine-second overlapping atmospheric loops in Landing, Crownspire Clearing, Vein Passage, Calcified Chamber, Spore Basin, Quiet Shelter and Membrane Grotto order |
| Voyage, Foreign, Living, Pressure, Assimilation, EXODUS, SYMBIOSIS, LIMINAL | Eight original 24-second circular phrases for menu and opening, quiet exploration, research, direct threat, high adaptation and the three conclusions |

Soundscape owns an 18-voice transient pool and two score sources per campaign camera. BiomePresentation owns a separate pair of ambience sources. Creature events share the pool. Three copies of a clip can coexist and a more important event can preempt a weaker voice. Spatial sounds use adjustable linear range. Simulation noise, hearing and random streams remain separate. Category gains are software controls, with AudioListener master volume. Existing unassigned inspector overrides remain optional. Standalone development labs don't initialize the full expedition mix.

Danger is held for six seconds after a perceived attack or stalk, discoveries for seven seconds and biological events for nine. Final music takes precedence. No dialogue or licensed music. Further work includes mix evaluation on speakers and headphones, more granular surface detection, longer variations, location-specific reverberation and dedicated choreography for every finale.
