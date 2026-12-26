# Production audit | 0.1.0-alpha

Baseline is the local Phase 12 working tree on Unity 6000.7.1f1. Inspected nine scene files, build list, packages, scripts, generated art, profiles, test runners and the design and handoff records. Previous successful integration runs provide historical evidence only.

| Priority | Finding before changes | Gate |
|---|---|---|
| P0 risk | No confirmed blocker at intake. Checkpoint integrity stamp and atomic replacement exist. Missing nested payloads, invalid ecological numbers, interrupted writes and release recovery need tests. | Reject malformed state before applying, preserve last good slot |
| P1 | No imported audio or music. Optional per-actor sources, silent event hooks and volume slider overlap. | Compose original material and route bounded voices separately from AI hearing |
| P1 | Only development builds tested. Build order contains Test Chamber, sample, retro and three labs. Company still DefaultCompany. | Dedicated release scene filter and standalone checks |
| P1 | Normal play duration, live foraging, pause and focus transitions, campaign restarts, sustained memory and hardware performance unverified. | Scripted regression, player test and hands-on follow-up |
| P2 | Quality tiers exist in developer controls. Player presets change resolution only. Silent evacuation, abrupt creature postures and HUD crowding risk. | Connect quality, accessibility, cues and state feedback |
| P3 | Real-time procedural geometry and IMGUI remain visibly early production art. | Further directed art and typography review |

Present in code and previously exercised are the motor, three weapon timelines, damage, movement abilities, research, utility AI, food web, seeded layout, survey, menus, six chapters and three ending conditions. Startup instantiates only one entry and binds the developer panel conditionally. Direct development scenes are fixtures. The world uses runtime meshes and tiered decoration. The render path has its own low-resolution target. The game lacks imported audio assets, recorded performances and measured release budgets. See QA_REPORT, PERFORMANCE_REPORT and KNOWN_ISSUES for disposition.

## Disposition

No confirmed P0 remains in the exercised paths. Invalid food state and incompatible configurations are rejected. Failed writes preserve recovery files. Two Windows configurations and a separately instrumented restart test now exist. Ambience, original score, a capped transient pool, settings, focus handling, reduced motion and conditional diagnostic exports are implemented. The detail controls change optional light and decoration budgets. The same species retain independent AI outside the draw range.

| Priority | Residual work |
|---|---|
| P1 test gates | Verify the unmodified player interactively, with clean saves and representative human routes. Establish hardware budgets and full-session endurance |
| P2 | Investigate fast-lab predator disappearance, visible loading cost, D3D12 shutdown warning, editor search exception and narrow-window layout. Evaluate the synthesized mix |
| P3 | More varied music loops, finer contact animation, condition-specific materials and more precise floor cues |

The ordinary release, Editor runs and probe have different evidence. See [QA](QA_REPORT.md). Do not promote to Alpha Ready or publish on the basis of automated travel alone.
