# Community sources for findings and deviations

Where the community (BoardGameGeek, the designer's answers there, the publisher's patch notes) has discussed a finding
or a recorded deviation. Collected 18 December 2026. Designer: T.C. Petty III, BGG user `TheCrippledWerewolf`;
publisher Renegade Game Studios (`danbojo`).

Sources used:

- Renegade's official app patch notes: <https://renegadegamestudios.com/mfw-patch-notes> (last update submitted
  17 Oct 2022; also BGG thread [2941909 MFW App Patch Notes](https://boardgamegeek.com/thread/2941909) and
  [2943655 Reported bugs - Starting 09/30/22](https://boardgamegeek.com/thread/2943655)).
- Renegade, "My Father's Work App Update & Community Resources" (status 24 Jun 2026: Renegade stops maintaining the
  app, releases the developer files <https://bit.ly/44uyhxX>, community Discord <https://discord.com/invite/QvGD44Ck44>):
  <https://heroscape.renegadegamestudios.com/blog/my-fathers-work-app-update-community-resources/>, BGG
  [3728075](https://boardgamegeek.com/thread/3728075).
- RulesPal FAQ (189 questions, each answer links the BGG posts it rests on): <https://rulespal.com/my-fathers-work/faq>.
  RulesPal rulebook transcription: <https://rulespal.com/my-fathers-work/rulebook>.
- BoardGameGeek forums of the game (id 328866): the thread list (400 threads) came from
  `api.geekdo.com/api/forums/threads?objectid=328866&objecttype=thing`; the threads were read in Chrome (the built-in
  browser stops at BGG's Cloudflare check). Threads marked *(not read)* are known by title only.
- There is no official errata list (searched). The community's [3109255 Rules Errata
  Compilation](https://boardgamegeek.com/thread/3109255) (Jun 2023) has three items: money, Knowledge and Ingredients
  are all Resources; a $ plot is paid once (tip: flip a lost Upgrade over to remember the plot is paid); the Angry Mob
  cannot move onto the unnumbered start space of the Creepy Track (designer errata, Sep 2022, see
  [2927129](https://boardgamegeek.com/thread/2927129)). All three are in Help > Rules FAQ.

**Version note:** app versions seen on BGG: 1.2 (iOS, Sep 2022), 1.3 (Oct 2022, the A Time of War Generation I fix),
1.4 (Android, Sep 2022), 1.5 (Nov 2022), 1.6 (Feb 2023). Renegade's released developer files
(`my-fathers-work-master-4-20260622T163118Z-3-001.zip`, linked from the June 2026 post) are the same archive as our
`UnityOriginalApp/` copy, whose `bundleVersion` says 1.3; it only holds Cost of Disease story code. Several bugs the
patch notes list as fixed are still in our decompiled `source/*.txt` (B9, B16, B18, the Barracks and Outpost items),
so that source probably predates the October 2022 patch (inferred; we do not know which build it came from). Players
still reported the Barracks not burning down in 1.5 and 1.6 ([2910460](https://boardgamegeek.com/thread/2910460)).

## Play test December 2026 (A Time of War)

| Finding | Community source | What it says | Our change |
|---|---|---|---|
| Military Demands: not required, penalty | BGG [3639818 PSA regarding the word "must" (Read before playing)](https://boardgamegeek.com/thread/3639818) (Jan 2026, 18 thumbs); designer in [3031389 Military Demands](https://boardgamegeek.com/thread/3031389) (20 Feb 2023); designer in [2913871](https://boardgamegeek.com/thread/2913871/article/40591675#40591675) (9 Aug 2022, via [RulesPal](https://rulespal.com/my-fathers-work/faq/military-demands-barracks-coin)) | PSA: where the app says players "must" do something this round, they may ignore it and take the penalty. Designer: Military Demands means placing a piece on the Barracks for no benefit, or a penalty at the end of the Generation; the app checks whether your Caretaker is still there. The Barracks has no exception to the $1 fee. | Both texts say obeying is not forced and give the 5VP penalty; the FAQ covers the $1. |
| Paradox tokens counted after they were moved | RulesPal [paradox-tokens-time-of-war](https://rulespal.com/my-fathers-work/faq/paradox-tokens-time-of-war) (designer, [16 Jan 2023](https://boardgamegeek.com/thread/3007011/article/41529690#41529690)) | Completed Paradox tokens go back to the box; Time Paradox cards only for Experiments that still hold a token. Nothing found on the order problem itself. | Count before the End of Generation popup. |
| Time Machine Repairs did not matter | Nothing found. | | As shipped (50/50 between TimeEnd1 and TimeEnd2). |
| x1 / once per action | RulesPal [laborers-union-1x-symbol](https://rulespal.com/my-fathers-work/faq/laborers-union-1x-symbol) (designer, [21 Nov 2022](https://boardgamegeek.com/thread/2975004/article/41205041#41205041)), [self-estate-action-once](https://rulespal.com/my-fathers-work/faq/self-estate-action-once) (designer, [18 Jul 2022](https://boardgamegeek.com/thread/2901955/article/40468219)), [town-location-used-more-than-once](https://rulespal.com/my-fathers-work/faq/town-location-used-more-than-once); BGG [3395054 ICON LIST](https://boardgamegeek.com/thread/3395054) *(not read)* | x1 on a location: its action is performed once, also with your Self (no Self bonus). | x1 badge after the Technician's "once per action". |
| University link is an errata note | BGG [3417261 New Question about "misprint" page in Chronicle](https://boardgamegeek.com/thread/3417261) *(not read)*; related misprint: RulesPal [self-hex-symbol-time-of-war](https://rulespal.com/my-fathers-work/faq/self-hex-symbol-time-of-war) (designer, [30 Dec 2022](https://boardgamegeek.com/thread/2998091/article/41422355): the Self hex on page 19 is a printing error, meant a Servant or Spouse) | | Link says "errata explanation". |
| Worlds as narrated pages (pages 17-22) | Renegade patch notes: Gen 3 "stuck on p. 22, only The Bunker, no app links" (fixed Oct 2022); BGG [3416789 A Time Of War - page 18 - special rules?](https://boardgamegeek.com/thread/3416789), [3417261 "misprint" page](https://boardgamegeek.com/thread/3417261) (Dec 2024) | Page 18 (the checkerboard "Breaking the 4th Wall" page) has no special rule; page 19 is the only world with one (Science is Stressful). Players rarely reach page 18. Our port shows the Bunker's change-the-world link (checked). | `WarningWorld` page. |
| Science is Stressful: "2 legal pieces" | BGG [3127031 What pieces are needed for experiment when "Science is Stressful"?](https://boardgamegeek.com/thread/3127031) (Jul 2023, no designer answer: one reply reads it as double the requirement, e.g. Self + Caretaker, 2 Caretakers, Self + 2 Servants or Caretaker + 2 Servants, unsure about 2 Servants alone); rules: RulesPal [one-caretaker-performs-experiment](https://rulespal.com/my-fathers-work/faq/one-caretaker-performs-experiment), [one-estate-action-per-turn](https://rulespal.com/my-fathers-work/faq/one-estate-action-per-turn) (designer, [5 Jun 2022](https://boardgamegeek.com/thread/2878688/article/40209227)) | Normally Self, a Caretaker or 2 Servants (a Spouse counts as a Servant). | Note: no official ruling, the usual reading (double). |
| End of Round / Generation after Generation III | RulesPal [end-of-generation-steps-after-generation-three](https://rulespal.com/my-fathers-work/faq/end-of-generation-steps-after-generation-three) (designer, [11 Nov 2023](https://boardgamegeek.com/thread/3185543/article/43269136#43269136)), [maladjustments-timing](https://rulespal.com/my-fathers-work/faq/maladjustments-timing), [maladjustment-vp-end-game](https://rulespal.com/my-fathers-work/faq/maladjustment-vp-end-game) (publisher, [22 Aug 2022](https://boardgamegeek.com/thread/2921610/article/40670241)), [generation-three-experiments-kept-for-scoring](https://rulespal.com/my-fathers-work/faq/generation-three-experiments-kept-for-scoring); BGG [2916966 End of generation for generation 3?](https://boardgamegeek.com/thread/2916966), [3010524](https://boardgamegeek.com/thread/3010524), [3666932](https://boardgamegeek.com/thread/3666932); patch notes: "-3 VP for each Maladjustment" clarified as gained at the End of this Generation | Always do the End of Generation after Generation III, even when the app does not say so; only those Maladjustments cost -3VP each. Completed Generation III Experiments are kept for scoring. | Final end-of-round popup says so. |
| WARNING repeated; text before End of Round; button style; storybook dialog | Nothing found. | | |

## Rules notes (Help > Rules FAQ and the in-game "i", `Shared/RuleNotes.cs`)

| Question | Sources |
|---|---|
| Knowledge cubes as Resources | RulesPal [what-counts-as-a-resource](https://rulespal.com/my-fathers-work/faq/what-counts-as-a-resource) (rulebook Start of a Generation; BGG [2908443](https://boardgamegeek.com/thread/2908443/article/40539965), one poster disagrees) |
| $1 on an occupied Location, Self | RulesPal [town-location-fee-several-pieces](https://rulespal.com/my-fathers-work/faq/town-location-fee-several-pieces), [military-demands-barracks-coin](https://rulespal.com/my-fathers-work/faq/military-demands-barracks-coin) (designer) |
| Stored Experiments | RulesPal [stored-experiments-count-as-completed](https://rulespal.com/my-fathers-work/faq/stored-experiments-count-as-completed) (designer, [13 Jul 2022](https://boardgamegeek.com/thread/2899104/article/40436397#40436397), [31 May 2022](https://boardgamegeek.com/thread/2875549/article/40173518#40173518)): a goal worded "this Generation" does not count them |
| Utopian Experiments / draws | RulesPal [start-of-generation-experiment-draw](https://rulespal.com/my-fathers-work/faq/start-of-generation-experiment-draw) (rulebook); nothing on the Utopian deck itself |
| Replacing an Estate Upgrade | RulesPal [plot-cost-when-rebuilding](https://rulespal.com/my-fathers-work/faq/plot-cost-when-rebuilding) (rulebook FAQ; disputed only for a tile removed by a game effect, BGG [3109255 Rules Errata Compilation](https://boardgamegeek.com/thread/3109255)) |
| Angry Mob and the start space | Designer errata (Sep 2022) per [2927129](https://boardgamegeek.com/thread/2927129); [3109255 Rules Errata Compilation](https://boardgamegeek.com/thread/3109255) |
| Several pieces on an Estate Location | RulesPal [one-estate-action-per-turn](https://rulespal.com/my-fathers-work/faq/one-estate-action-per-turn), [self-estate-action-once](https://rulespal.com/my-fathers-work/faq/self-estate-action-once) (designer), [estate-space-already-occupied](https://rulespal.com/my-fathers-work/faq/estate-space-already-occupied), [spouse-counts-as-servant](https://rulespal.com/my-fathers-work/faq/spouse-counts-as-servant) |

## Recorded deviations and source bugs (`docs/ATOW_PORT_MAP.md` section 7, `docs/DEVIATIONS.md`)

| Item | Community source | Port |
|---|---|---|
| B5-B7 (Outpost / Barracks pages after the tea sabotage) | Patch notes: Gen 2 R3 "no prompt to turn to the page without an Outpost", "hub still talked about the Barracks after it burned" (fixed); RulesPal [barracks-removed-after-destroyed](https://rulespal.com/my-fathers-work/faq/barracks-removed-after-destroyed) (designer acknowledged, [25 Jul 2022](https://boardgamegeek.com/thread/2905713/article/40510817)) | Fixed in the port. |
| Flags after the Barracks vote | RulesPal [barracks-vote-flag-tokens](https://rulespal.com/my-fathers-work/faq/barracks-vote-flag-tokens) (designer: each player gets the flag of their own vote; a mismatch is a bug) | Not checked against this report. |
| B9 (hand the device to the Shield holder, nobody has it) | Patch notes: Gen 2 R3, fixed (how is not said) | Fixed Dec 2026 (owner): without the token holder the device goes to the player with the fewest VP. |
| B16 (Crown direction, 2 players) | Patch notes: Gen 3 R2 "Crown movement opposite to the text" (fixed); RulesPal [crown-icon-time-of-war](https://rulespal.com/my-fathers-work/faq/crown-icon-time-of-war) (unconfirmed reading) | Fixed in the port. |
| B18 (Benevolence tie) | Patch notes: Gen 3 R3 "tie still awarded VP to one player; tied players should get nothing" (fixed) | Fixed in the port, same intent. |
| Reign4b (Separatist ban lifted, hub still said they cannot enter town) | Patch notes: Gen 3 R3 (fixed) | Port hides the section when lifted (checked). |
| A Time of War Gen I split, endings unreachable | Patch notes (fixed); designer in [2956254 A Time of War - An Update and Secret Codes](https://boardgamegeek.com/thread/2956254) (21 Oct 2022: one broken link in Generation I hid 4 endings, fixed; he posted the village-name cheat codes there); [2910460 A Time Of War Storyline Bug?](https://boardgamegeek.com/thread/2910460) (designer confirmed, Aug 2022), [2929618](https://boardgamegeek.com/thread/2929618) (no Time Travel branch before the fix), [2914853](https://boardgamegeek.com/thread/2914853), [2957310 Bug? Time of War 1.3](https://boardgamegeek.com/thread/2957310) (a missing pop-up at the end of Generation II Middle Years, still seen Sep 2023; details are spoiler-hidden) | Our port reaches all 8 endings (played). Village-name codes: Help > Village name secrets. |
| B10 (duel 1 in 5), B14, B17 (Church X/X/X), B19, B1, B4 | Nothing found by title. | |
| Cost of Disease: most investigations | Patch notes: wrong player named (fixed); RulesPal [cost-of-disease-investigations-vp](https://rulespal.com/my-fathers-work/faq/cost-of-disease-investigations-vp) (designer: count every visit) | Not checked. |
| Cost of Disease: Symposium | Patch notes: story token discarded when none was out (fixed); RulesPal [symposium-middle-result](https://rulespal.com/my-fathers-work/faq/symposium-middle-result) (designer); BGG [2925797](https://boardgamegeek.com/thread/2925797), [3014535](https://boardgamegeek.com/thread/3014535) | Not checked. |
| Cost of Disease: Generation III building tiles (`BuildingsExposeValue`, our open question) | BGG [3738509 App Issues](https://boardgamegeek.com/thread/3738509) (Jul 2026): "we exposed two shady businesses ... the only business that was shut down was the only one we hadn't exposed" | Supports the suspicion that the official app's condition is inverted (Gloomy Gothic places tiles with value `<= 1`, Prosperity `> 0`). Port keeps the shipped logic; worth a fix decision. |
| Cost of Disease: heart-token player choice hangs | BGG [3628015 Bug in the app?](https://boardgamegeek.com/thread/3628015) (Dec 2025 / May 2026, official app stuck after choosing the heart-token player) | Port: not affected (played). |
| Cost of Disease: hearts / Hospital | Patch notes: heart pop-up missing for some (fixed); RulesPal [hospital-heart-tokens](https://rulespal.com/my-fathers-work/faq/hospital-heart-tokens) (random threshold; most hearts scores either way) | Matches the port. |
| Cost of Disease: other patch-note items (Suspicion on non-existent spaces, Hunter tokens, Masterwork Update penalty, Angry Mob placement, "End Generation" on a round hub, 2-player electricity vote, Gen III items) | Patch notes | Not checked. |
| Fear of the Unknown patch-note items (House on the Hill VP, Suspicion 13 vs 10, Hunt tokens count, Rehabilitation text, Battledome zero strength, Gen III round 1 repeat, Romani marker) | Patch notes; RulesPal [fear-of-the-unknown-overambitious-message](https://rulespal.com/my-fathers-work/faq/fear-of-the-unknown-overambitious-message); [2943655 Reported bugs](https://boardgamegeek.com/thread/2943655) (Oct 2022: Generation III round 2 played twice; the designer says a correct witch accusation should give the HAPPY ending); publisher in [2956254](https://boardgamegeek.com/thread/2956254) (Generation II with 4 rounds not isolated) | Battledome zero strength handled (DEVIATIONS); others not checked. |
