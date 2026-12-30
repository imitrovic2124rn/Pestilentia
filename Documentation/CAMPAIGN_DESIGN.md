# PESTILENTIA | Expedition walkthrough

## Beta 2 route

Follow the [ten-chapter walkthrough](EXPEDITION_PROGRESSION.md). Use M for the [depth chart](NAVIGATION_MAP_DESIGN.md). Completing a Beta 1 save retains the older walkthrough below.

## Entry

Open Bootstrap or MainMenu in Unity 6000.7.1f1 and enter Play. New Expedition accepts a signed integer or a blank seed. Select whether to play the opening and confirm replacement when a slot exists. Hold Space for one second to skip. Continue uses the current valid checkpoint. Previous checkpoint appears when a usable backup exists. Replay opening does not start or overwrite a run. Direct entry to Procedural_World remains a development sandbox.

## Six chapters in one biome

The campaign uses the balanced ecosystem and Standard profile with eight connected main regions. Numbering starts at zero. The existing route and branches carry the campaign. No required component depends on an optional branch or a rare kill. Follow the heading and distance to the next connected room, then look at the device and press E within normal interaction reach. The HUD shows one active instruction. B adds field notes to Biological Analysis. H dismisses the current tip. Navigation hints can be turned off.

| Chapter | How to advance |
| --- | --- |
| I · The Fall | At the landing basin, read the tall flight recorder on the left. Dismiss with Esc. Open the shorter case beside it. Inspect the capsule supplies, then enter the first region beyond the basin. |
| II · Foreign Ground | V raises the scanner. Track a living resident or hold on a growth until the scan completes. Revisit a low Veil fan if a resident moves out of sight. |
| III · The Living System | Scan a low fan or cast before collecting it with E. Analyze matching tissue in B. A recorded feeding observation is accepted in place of analysis. Study grants no mutation automatically. |
| IV · The Cost of Survival | Traverse the intervening rooms to the split vascular column in room 4. Test the link with E. Read the permanent consequences in B before adopting a trait. Keeping the suit and weapons is viable at every stage. |
| V · The Signal | Recover the ribbed amber oscillator near the center of room 5. Avoid the risk pools and territorial defenses. Install it at the aerial in room 6. |
| VI · The Choice | Enter the lower fissure. Inspect the amber uplink below the arch or the converging roots near the center. Step away to explore further. Only a confirmed final action ends play. |

The serial order in Resources/Expedition.json defines dependencies. Journey.Current points at the first incomplete ID. Later records remain hidden until reached. Completed IDs cannot grant a second reward. Earlier observations and specimen records still count. Region entry, research, stock history and actual interaction events supply progress. The discovery registry also records which final stations have been examined.

## Testing each conclusion

1. **Exodus.** Stay human. Scan, gather and analyze a Veil specimen. Follow the chapter route, restore the relay and call the tender at the uplink. Extraction remains available with biological changes.
2. **Symbiosis.** Research casts and fans throughout the route. Reach 60 assimilation, four analyzed materials and at least four adaptations including Symbiotic Regeneration. One tested combination is Chitin, Musculature, Echo, Regeneration and Discharge for 65. Regeneration needs both a nodule and colony biomass. Confirm contact at the Nexus.
3. **Liminal.** Record a living organism, acquire at least one mutation and reach 15 assimilation. For example, combine Chitin and Musculature for 27. At the uplink, transmit and remain. Calling the tender is still possible. At high compatibility all three choices can be available.

## Tools and acceptance

F1 in the development player exposes the campaign section alongside earlier diagnostics. Opening it puts subsequent saves into the isolated preview slot for that expedition. Select an objective and start its chapter, activate or roll back to it, or grant through it. View actual site coordinates, conditions and observations. Preview a finale or replay the opening. F9 skips a running sequence in a development build. Direct development scenes retain ordinary respawn.

Use Pestilentia > Validate Campaign to check the ordered identifiers, required scenes, profile and conclusion data. Runtime placement checks interaction rays after the generated world is ready. Run Pestilentia.Tests.CampaignChecks.Run in a disposable batch project with -fullJourney for real-time sequences. The suite uses the existing motor along the generated links. It drives sample, integration and station interfaces directly and uses an isolated test checkpoint. Compare the uninterrupted state to the restored one before proceeding to the last three stations. See the roadmap for actual runs.

For a hands-on pass, vary seed, window aspect and control settings. Confirm scanner access, route guidance, real encounters, actual pickup reach, time to gather required material, autosave feedback, death and re-entry, each last decision and return to the menu. The proposed 30–60 minutes remains a pacing target. No playtime is inferred from automated traversal.

## Phase 13 | Alpha entry

The non-development build starts at Bootstrap and includes only the menu and generated campaign. Test the three routes above without F1 in this build. A settings toolbar separates image, controls and audio. Esc exits submenus, declines a final station or cancels abandoning the expedition. Explicit Save settings commits changes. Window focus loss during unobstructed campaign control requests pause. See [QA](QA_REPORT.md) for the distinction between scripted integration and remaining human routes.

## Phase 14 | Departure

Choose the primary and secondary weapon during capsule recovery. This choice precedes the first safe save, including after skipping the opening. The player can return to the rack with E. Only a confirmed exchange changes the pair. Each gun retains its loaded rounds and reserve. The three endings, campaign objectives, optional research and original opening remain available.
