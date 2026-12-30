# Balance

Targets, measurements and the history of changes. Keep the defaults in sync with the matching fields in `Data/` and check via `build.sh`. A full data reset will wipe manual tuning.

## Targets

| Wave | Matches that end here | Health the hero loses per wave |
|---|---|---|
| 1 | 0% | 10-20% |
| 2 | up to 3% | 20-35% |
| 3 | 5-10% | 35-50% |
| 4 | 10-20% | 50-70% |
| 5 | the rest | the deciding battle |

- Overall hero win rate: 45-55%, at any number of power points, as long as both sides have the same amount.
- 50% overall and 50% on wave five can't both be true: some matches end earlier. We hold the overall win rate, so a hero who reaches the finale wins 60-68% of the time.
- An item in a loadout should give 45-60% wins. Stronger or weaker than that: we change its price or its numbers.

## How to measure

- In Unity: `TD/Balance: 100 Bot Matches`. From the console: `bash AgentScripts/tune.sh "400 9000 100"` (matches, first map, power points).
- Full report: `TD-opus/BalanceReports/last.md`. It has the waves, who deals the damage, where the hero died, and win rates for items, stars and cards.
- Trying things out without saving, the lines are added after the first one:
  - `"w3 16 0.7 1.18 5 95"`: wave, packs, pack size, health, optional entrances and seconds;
  - `"boss 0.9 0.8 0.8 0.8"`: multipliers for health, punch, cart, bite;
  - `"cards 3 3.5"`: picks per level and the weight of an available star. At the end of the report, `Stars Hero` and `Stars Zombie`: total deals, deals with a star in the available pool, deals with a star in the offer, stars taken;
  - `"gun katana 1.1 0"`, `"mut sign_tank 0.9 2"`: power multiplier and price increase.
- Random spread of the win rate (two standard deviations): 100 matches ±10%, 400 ±5%, 1500 ±2.6%. Items need a series of 1000+ matches.
- Check on maps from 9000 and from 500, and at 0, 40 and 100 power points.

## Now

### 28 Dec 2026 — v3, stage 5. Three picks

Hypothesis: a third pick will make the hero stronger by the finale. First we changed only the number of picks, then the star weight, then fixed the bots' waiting. Checked on the same maps: `BalanceReports/tempo-{variant}-{seed}-{budget}.md`, 100 matches per combination, 600 per row. The seed columns show hero wins at 0/40/100 points respectively.

| Variant | 500 | 9000 | Wins | Losses by wave 1–5 |
|---|---|---|---|---|
| cards2 — two picks, weight 3 | 44/49/66 | 55/45/68 | 327 | 1/9/37/75/151 |
| cards3 — three picks, weight 3 | 53/59/68 | 58/53/58 | 349 | 1/5/52/80/113 |
| cards35 — weight 3.5 | 53/61/66 | 58/54/60 | 352 | 1/3/53/64/127 |
| cardsbot — bots wait for all their picks | 56/62/63 | 59/56/64 | 360 | 1/5/48/61/125 |
| cards55 and cards60 — pack size on wave five ×0.55 or ×0.60 | 56/55/61 | 59/53/57 | 341 | 1/5/48/61/144 |
| cards65 — size on wave five ×0.65 | 49/47/61 | 55/55/58 | 325 | 1/5/48/61/160 |
| cards139 — plus wave four HP ×1.39 | 52/56/63 | 55/53/52 | 331 | 1/5/48/81/134 |
| **cards145 — wave four HP ×1.45, accepted** | 48/42/59 | 49/51/56 | 305 | 1/5/48/80/161 |

**The third pick.** On wave five with two picks the hero died in 123 of 478 finales, and the generator was destroyed 28 times. With three: 82 deaths in 462 finales, 30 generators destroyed and one fuse carried off. The main difference is hero survival. The average match took 384 s in both variants. We don't credit the change to any particular card: both the in-battle builds and the order of the bots' decisions changed.

**Stars.** Over 10,000 first deals for each side (seeds 1–10,000, all caps at 3★), weight 3 → 3.5 raised the chance of seeing a star from 78.64 to 82.11% for the hero and from 63.57 to 67.75% for the horde. Weight 4 already gave 84.52 and 71.20%. We chose the moderate increase to 3.5. In the `cards3 → cards35` matches we counted every deal with an available star, lost matches included. How often stars were offered and actually picked:

| Side and budget | Offered / available, weight 3 | Weight 3.5 | Stars taken over 200 matches |
|---|---|---|---|
| Hero 100 | 530/976 (54.3%) | 539/915 (58.9%) | 512 → 518 |
| Horde 40 | 210/1263 (16.6%) | 222/1188 (18.7%) | 164 → 169 |
| Horde 100 | 820/2127 (38.6%) | 887/2138 (41.5%) | 672 → 728 |

At 0 for both sides, and at 40 for the hero, these loadouts have no available stars. The denominator changes with match length and as the caps run out. A difference of 3 wins from the weight change is too little to conclude anything about the strength of the sides. After the fix, bots wait even on the first tick of the break, when the picks have been granted but the three cards haven't appeared yet. Card priorities are unchanged.

**The finale.** After the bot fix the hero was winning 360/485 finales (74.2%). In the matches that got through wave five, an average of 53.0 zombies came out, against 54.3 on wave four. We checked the size of the final groups. Rounding at ×0.55 and ×0.60 is identical: 3 Runners instead of 2. At ×0.65 there are also 5 Walkers instead of 4. The number of packs, timers, HP and damage didn't change. On the two sets, ×0.65 gave 325/485 (67.0%) among those who reached the finale, but at budget 100 it was still 119/200 (59.5%) of all starts.

**Extended check:** seeds 500, 9000, 20000, 30000, 50000, 70000, 100 matches for each budget and set. With `cards65` the hero won 1006/1800 (55.9%), by budget 316/331/359 out of 600. Losses 2/12/128/193/459. At 100 points the hero won 59.8%, while losing only 52/600 on wave four. So we tested raising wave four HP from ×1.34. The ×1.39 variant gave 55.2% wins over 600 starts and 71.2% among those who reached the finale. At ×1.45 we reran all six sets.

| Budget | Hero wins | Losses 1–5 |
|---|---|---|
| 0 | 315/600 (52.5%) | 0/1/44/92/148 |
| 40 | 301/600 (50.2%) | 0/1/48/85/165 |
| 100 | 325/600 (54.2%) | 2/10/36/72/155 |
| All | **941/1800 (52.3%)** | 2/12/128/249/468 |

`cards145` is accepted. On wave four the hero takes on average 67.5% of max HP in damage, the generator 14.5%, and 1.87 towers are lost. Of 249 losses, 197 came from the hero's death and 52 from the generator. On wave five: 360 hero deaths, 105 generators destroyed, three fuses carried off. Wins among those who reached the finale: 941/1409 (66.8%). The average match is 384 s, and on completed waves every queue was fully released. Two losses on wave one at 100 points remain a deviation. After the data was saved, the six `cardsfinal` reports on 500 and 9000 matched `cards145` byte for byte. In total the stage took 8400 simulations, counting try-outs and reruns.

### 28 Dec 2026 — three near pillars, the Director and the queues

Hypothesis: pillars at 3.5–5 cells on different sides will strengthen the defence, the Director's health will make the finale harder, and a longer queue will give time to respond. `BalanceReports/tempo-dec28{variant}-{seed}-{budget}.md`, 100 matches per combination, 600 per row. Budgets 0/40/100. Each change is added on top of the previous row.

| Variant | 500 | 9000 | Wins | Losses 1–5 |
|---|---|---|---|---|
| base — before | 46/48/56 | 59/45/57 | 311 | 1/4/48/76/160 |
| map — strictly 3+5, instead of radius 7.5 and extra pillars | 46/44/54 | 55/54/69 | 322 | 1/7/43/96/131 |
| boss — 1275 → 1500 base HP | 48/43/59 | 53/52/66 | 321 | 1/7/43/96/132 |
| final — 4.4 → 5 s between packs from the same door | 44/49/66 | 55/45/68 | 327 | 1/9/37/75/151 |

All three changes are accepted. The HP increase made a difference of one win. On wave four after the slowdown, in matches that got through it, the last zombie comes out at 64.0 s on average instead of 57.3, and the wave ends at 71.1 s instead of 64.6. On completed waves the queues came out in full. Timers are unchanged. Hero wins 54.5%, among those who reached the finale 68.4%. Budgets 0/40/100: 49.5/47/67%. At 100, the hero's advantage needs checking on a wider sample. Bots and other parameters weren't changed.

## Previous check

### 27 Dec 2026 — v3, stage 7, before the card changes

Check `TD-opus/BalanceReports/tempo-accepted-{seed}-{budget}.md`: 100 matches each from 500, 9000, 20000, 30000, 50000, 70000 for every budget. All finished. **894/1800 (49.7%)** hero wins, 894/1352 (66.1%) among those who reached the finale. Budget 0: 299/600 (49.8%), 40: 269/600 (44.8%), 100: 326/600 (54.3%). At 40 it's one win below the limit, with a spread of 40–48% across sets. The average match is 362 s. Two cards per break, bots unchanged.

| Wave | Packs / limit, s | Losses out of all starts | Hero / generator: damage | Towers lost | Came out of the doors | Last exit / end, s | Parts / skill uses |
|---|---|---|---|---|---|---|---|
| 1 | 8 / 55 | 3 (0.17%) | 10.8 / 4.3% | 0.88 | 18.8 | 23.2 / 30.7 | 34.9 / 2.6 |
| 2 | 12 / 75 | 19 (1.1%) | 26.6 / 5.7% | 1.42 | 29.2 | 34.4 / 41.7 | 34.3 / 4.0 |
| 3 | 16 / 95 | 149 (8.3%) | 47.5 / 11.1% | 1.79 | 47.6 | 47.1 / 54.3 | 35.1 / 6.0 |
| 4 | 20 / 115 | 277 (15.4%) | 59.5 / 15.6% | 1.83 | 54.4 | 57.8 / 65.1 | 36.6 / 7.5 |
| 5 | 24 / 135 | 458 (25.4%) | 80.1 / 30.7% | 2.03 | 52.8 | 74.5 / 80.5 | 48.2 / 8.3 |

Damage and towers are for matches that reached the wave, the last three columns are for those that got through it. `W1…W5` hold the outcomes with match counts and the average time from the start of the wave. Across 7450 completed waves there were no packs left waiting and no unreleased zombies in groups that had started. The timer ran out 7/6/4/14/7 times. If manual placement is deliberately held back until the end, queues can still burn up. The finale, the blackout, early clearing and the timer keep their rules.

Hypothesis: more packs will make up for the safe pillars, and a stretched-out release will give time to respond. With three near pillars on the old waves, the average flow (came out / time of last exit) was 1.03/0.95/1.17/1.02/0.83 zombies/s; now it's 0.81/0.85/1.01/0.94/0.71. Group sizes, number of entrances, damage, HP and the Director are unchanged. The interval inside a pack went 0.4 → 0.5 s; between starts from the same door it's now 4.4 s instead of 60% of duration / number of packs, with a starting offset of 0.13 s times the door number. On wave four, the original 600 matches with three pillars had 28.5 parts, 5.8 skill uses and 1.55 towers lost, now it's 37.5 / 7.5 / 1.77. There's more time for loot and for using skills again, and the defence takes losses.

Comparisons `tempo-<variant>-*`, 500 and 9000, budgets 0/40/100, 6×100 per row. Originally 8/9/12/14/17 over 45/55/70/85/110 s.

| Variant | Wins | Losses 1–5 |
|---|---|---|
| old — 1+5 | 379 | 0/2/31/39/149 |
| three — 3+5 | 390 | 1/3/21/35/150 |
| schedule — new intervals, 8/12/16/20, finale 17 over 110 | 373 | 1/4/48/76/98 |
| final24 — finale 24 over 135, accepted | 311 | 1/4/48/76/160 |
| mild — wave one HP 0.95 → 0.96 | 304 | 2/5/39/92/158 |
| middle — 0.97 | 305 | 2/8/50/87/148 |
| first — 1.00 | 293 | 2/10/52/110/133 |
| thorns — on top of first, Brute's thorns 7 → 5 | 294 | 2/8/52/111/133 |

A control run also from 50000 and 70000, 1200 matches each including the two original sets. `check` (first): 565 wins, 4/17/115/212/287; `fourth` (on top of check, wave four HP 1.34 → 1.30): 579, 4/17/115/194/291. `originalhp` (final24): 587, 2/12/105/175/319. We chose the original HP: fewer early losses, and wave four is on target. Repeated series on the same seeds are not added up as independent ones.

The final series had 3 early hero deaths: two from thorns, one from a shelf. At 9000/100 on waves 2–4 the dangers are Brute and Runner skills, poison and hijacked towers; in the finale the Director dealt 37% of the generator's damage, the blackout 16%. At 9000/100 the hero wins 75% with Repair 2★ (40 observations), 40% against Sign Heavy (42), and 85% with the Tesla gun (13). The samples are small and causation isn't established. After the card changes, repeat the comparison, especially budget 40 and wave one.

## Historical baseline before v3

1500 matches, maps from 50000, 100 power points. Hero wins 54%.

| Wave | Packs | Size | Health | Losses here | Hero loses | Generator loses |
|---|---|---|---|---|---|---|
| 1 | 8 | 0.55 | 0.95 | 1% | 15% | 8% |
| 2 | 9 | 0.62 | 1.08 | 1% | 22% | 9% |
| 3 | 12 | 0.7 | 1.18 | 8% | 41% | 20% |
| 4 | 14 | 0.65 | 1.34 | 10% | 48% | 23% |
| 5 | 17 | 0.5 | 1.23 | 26% | 86% | 48% |

Power points 0 and 40 (300 matches each, maps from 70000): 47% and 45%.

## Known deviations

- Sign Heavy (a Brute mutation) is stronger than it should be: 42% hero wins. Candidate for the next change, price 14 → 18.
- Tesla gun at 64% and Spiked bat at 63%: slightly stronger than the norm.
- 3★ caps on Whirl and Rocket Cart don't pay back their price: 47-48% against 60-62% with a 1★ cap. Same with the horde's 3★ caps. Repair is the other way round: 62% with 3★ and 42% with 1★.
- On wave 4 the hero loses 48%, slightly below target.
- Bots don't make mistakes the way people do: they aim precisely but don't make plans. Bot numbers are for comparing changes; live play has the last word.

## History

### 27 Dec 2026, v3 — before the reward change

Six series of 100 matches, all finished. Packs `8/9/12/14/17`, durations `45/55/70/85/110` s. We keep this schedule until stage 7. Reports: `TD-opus/BalanceReports/v3-before-{seed}-{budget}.md`.

| First seed | Budget of both sides | Hero wins | Losses by wave 1–5 | Hero died / generator lost |
|---|---:|---:|---|---|
| 9000 | 0 | 51 | 0/1/5/14/29 | 35/14 |
| 9000 | 40 | 53 | 0/0/7/10/30 | 30/17 |
| 9000 | 100 | 56 | 1/1/4/14/24 | 24/20 |
| 500 | 0 | 48 | 0/0/9/13/30 | 31/21 |
| 500 | 40 | 43 | 0/2/6/14/35 | 43/14 |
| 500 | 100 | 55 | 1/4/6/11/23 | 26/19 |

306/600 hero wins in total. The budget is the input to `BalanceRunner`; actual power depends on the available loadouts: at 0 the starting loadouts cost 36 each, at 40 it's 37 against 40 on average. We don't zero out the basic items for the sake of a measurement.

### 27 Dec 2026, v3 — after the reward change

Hypothesis: removing the drop checks for zombies (1.2%, up to 2) and towers (25%, up to 3) changes the sequence of the combat RNG but gives no systematic advantage. Now only the winner gets one item plus a possible bonus one (25% for the right kill), on a separate RNG. Bots, waves and the 35% heal are unchanged. Rerun on the same maps, 100 matches per row, all finished. Reports `TD-opus/BalanceReports/v3-after-{seed}-{budget}.md`.

| First seed | Budget | Hero wins | Losses by wave 1–5 | Hero died / generator lost |
|---|---:|---:|---|---|
| 9000 | 0 | 52 | 0/0/2/11/35 | 37/11 |
| 9000 | 40 | 55 | 0/0/6/12/27 | 30/15 |
| 9000 | 100 | 57 | 1/2/6/9/25 | 23/20 |
| 500 | 0 | 46 | 0/0/5/15/34 | 39/15 |
| 500 | 40 | 44 | 0/1/9/13/33 | 39/17 |
| 500 | 100 | 58 | 0/6/12/7/17 | 21/21 |

Wins 306 → 312 out of 600 (51 → 52%), losses 2/8/37/76/171 → 1/9/40/67/171. The difference in each series is up to three wins, no reason to change combat numbers. For stage 7: at 500/100 there are 6 losses on wave two (4 hero deaths, 2 generators) and 12 on wave three (6/6). At 9000/100 there are no such losses. On wave two at 500/100 the mutation thorns dealt 30% of the damage to the hero, and the Brute 44% of the damage to the generator. Check on a larger sample before drawing conclusions about the cause.

### 27 Dec 2026 — v3, stage 4: the cart

Hypothesis: scooping zombies up for the explosion will make the hero stronger. 100 matches per combination of seed and budget 0/40/100, 600 per row. File prefixes in `TD-opus/BalanceReports/`.

| Variant | 500 | 9000 | Wins | Losses by wave |
|---|---|---|---|---|
| Before, `pillars-one` | 60/60/56 | 59/48/60 | 343 | 0/4/31/50/172 |
| Scoop, old bot, `pillars-cart` | 55/55/62 | 49/55/54 | 330 | 0/3/34/72/161 |
| Scoop, updated bot, `pillars-cart-final` | 57/64/66 | 66/54/72 | 379 | 0/2/31/39/149 |

The scoop alone showed no gain (57.2 → 55%). The bot now picks a direction through the group and doesn't cut the ride short by dodging. That brings +49 wins, including 33 fewer losses on wave four. A rerun after fixing passenger height and drop-off in a fully blocked aisle matched `pillars-cart-bot` across all six series. The result, 63.2%, is above the target; wave four has 6.5% losses. At stage 7, check the choice of direction and the ride duration separately. Damage, waves and the Director are unchanged.

### 27 Dec 2026 — v3, stage 3: pillars

Hypothesis: several indestructible shooting positions near the generator will sharply strengthen the defence. Each row is 600 matches, 100 per combination of seed and equal budget. The seed columns show hero wins at 0/40/100. Reports `BalanceReports/{prefix}-{seed}-{budget}.md`.

| Variant / prefix | 500 | 9000 | Wins | Losses by wave |
|---|---|---|---|---|
| Before pillars, `v3-after` | 46/44/58 | 52/55/57 | 312 | 1/9/40/67/171 |
| 3+3, old bot, `pillars-map` | 36/46/54 | 51/52/48 | 287 | 1/5/41/77/189 |
| 3+3, bot takes pillars into account, `pillars-bot` | 68/61/67 | 65/59/66 | 386 | 1/2/23/44/144 |
| **1+5 from 10, accepted**, `pillars-one` | 60/60/56 | 59/48/60 | 343 | 0/4/31/50/172 |
| 1+5 from 12, try-out `pillars-wide` | 63/56/57 | 56/48/58 | 338 | 0/6/28/53/175 |

The new pillars replace the ends of shelves, so the old bot was losing places to build. Once it took pillars into account (4 points against 3 for a shelf), the same maps gave +99 wins, including 45 fewer losses in the finale. We cut the target number of near pillars to one within a radius of 7.5 and set the far ones to five from 10 out, with a spacing of 4 between new pillars. Existing reachable pillars are kept. Moving them further out made a difference of only 5 wins. The result, 57.2%, is above the 45–55% target; recheck at stage 7, especially small budgets and wave four. Waves and the Director are unchanged.

### 27 Dec 2026, batch 3

Before (maps from 9000, 400 matches): 49% wins, losses by wave 0/0/2/14/187. The hero was losing 3/7/18/37/105% of their health. The first three waves were safe and the finale decided everything.

1. **Waves 1-4 are more crowded.** Packs 4/6/8/12 → 8/9/12/14, and the packs themselves are bigger. Reason: there were too few zombies to ever reach the hero. The first try-out (15 packs on wave 4) gave 24% wins and was dropped.
2. **A softer finale.** Zombie health 1.58 → 1.23, pack size 0.45 → 0.5. The Director: health 1450 → 1275, bite 26 → 20, punch 25/30/36 → 19/23/27, cart 22/26/31 → 17/20/23. Reason: the Director was dealing half of the hero's damage taken in the finale. The variant with a smaller crowd was dropped: the finale ended up emptier than wave four.
3. **Items are closer to each other.** Before the change they ranged from 41% (Chainsaw) to 66% (Spiked bat). Bat: damage 40 → 37, price 26 → 32. Chainsaw 13 → 16, glove 15 → 17, crossbow 42 → 44, TNT 55 → 60. High-voltage katana 32 → 36 points, Tesla gun 34 → 36.
4. **Equal strength at low points.** After step 2 a newcomer with 0-40 points was winning 32-35%: a bare horde was stronger than a bare hero. Katana 26 → 29, bow 24 → 30, all mutations except the Sign and the Guard were strengthened, base zombies on waves 3-5 are slightly weaker. The Guard's shield 0.65 → 0.55.

After: 54%, losses by wave 12/20/119/148/386 out of 1500.
