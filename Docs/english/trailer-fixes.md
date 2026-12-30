# Fixes v7 — DeadStock trailer, second version

## The request, verbatim (translated)

> Nice, the trailer came out great, let's make a couple of fixes:
> 1) The location in shot 1 is a bit buggy, let's arrange the props better, because right now it's unclear where the cars and the phone booth, for example, are standing. and there's no pavement there, just a grey prop on the floor, let's make a real road, with a pedestrian crossing and a road for cars.
> 2) shot 1 , the zombie lunges at the person on the left, but the one on the right gets grabbed in a buggy sort of way, let's make both easier to read for the eye.
> 3) shot 1 the hero's jump is kind of too short, let's make it a liiittle longer, because right now you don't notice it. and then eureka.
> 4) Shot 3 - the crafting came out buggy, especially the turret, touch it up.
> 5) shot 4 after the engineer has placed the diploma they first correctly look to the right, and then at the very end for some reason turn to the left, let them just look to the right (proud of themselves) without the second turn to the left.
> 6) shot 5 let's have only walkers bursting into the building, no runner, because it jumps weirdly, walkers only.
> 7) shot 6 animations are ok, maybe you can make the fight a bit better. However, at the end of the shot the hero for some reason looks at the top left corner, let's make a proper look animation.
> 8) shot 7 and shot 8 are separate for some reason, although it should be 1 whole shot. By the way, at the end of shot 8 a heavy appears that just stands on the right, some kind of bug, considering that 1 heavy is already lying down, so it looks like a double bug.
> 9) shot 9 the final animation with our game. nice overall, but the bat is buggy, let's replace it or come up with something else.
>
> And now about the gameplay recording:
> 10) gameplay shot 1 is too close, let's replace it, have the hero fight with the katana (3 pokes) against a horde of walker zombies, and then swing into the whirl Q skill and dive into the zombie horde and kill it.
> 11) gameplay shot 2 has a good camera distance, but the gameplay is a bit wonky, let's replace it. Have runners leap at the hero and the hero kill them with the katana, while another bunch of walker hordes is coming, the hero accelerates into them with the cart and blows up a whole pile. By the way, let's do it without the 3-star cart bounce, have the cart ride 1 time without a bounce and explode into the store shelves, which then fall like dominoes.
> 12) gameplay shot 3 We defend against the horde near the generator, there should be turrets of different types there, a couple of each. Not too huge a horde, but a big one. we fight with the katana and shoot back with the crossbow.
> 13) gameplay shot 4 as the heavy is good, just trim the last 1 second. And by the way change the text to "Chose the side".
> 14) let's add gameplay shot 5, playing as the BOSS, show all 3 skills and how it fights the hero.

## Stage 1. Staged shots

- [x] 1. S01, street: a pavement with a kerb, a road with markings, a crossing at the entrance; cars at the kerb, a booth, street lamps and bins on the pavement.
- [x] 2. S01: both attacks are seen in profile and don't cover each other.
- [x] 3. S01: the hero's jump is longer and higher, then "Eureka".
- [x] 4. S03: the turret is assembled from parts and stands straight, the bat clearly gets its nails.
- [x] 5. S04: a proud look to the right until the end of the shot.
- [x] 6. S05: only Walkers burst in.
- [x] 7. S06: the fight has more weight, with a calm look down the aisle at the end.
- [x] 8. S07 and S08 are one shot without a cut, with no Brute standing around.
- [x] 9. S09: a new ending without the bat.

## Stage 2. Live game (real simulation, the scene is set up in advance)

- [x] 10. Katana, three hits on the Walkers, then Q Whirl into the crowd. Camera further away.
- [x] 11. Runners leap, the hero cuts them down, then the cart goes into the crowd without a bounce and the shelves fall like dominoes.
- [x] 12. Generator, towers of every kind in pairs, a big horde, katana and crossbow.
- [x] 13. The Brute without the last second, title in English.
- [x] 14. Director: three skills and a fight with the hero.

## Stage 3. Editing

- [x] New timings, sounds, music, length and loudness check.
- [x] Build, EditMode tests, profile restored, documents updated.

## Results

**29 Dec 2026.** Video `trailer/3d-footage/deadstock-trailer.mp4`: 58.6 s, 1920×1080, 24 fps, −13.2 LUFS, peak −1.7 dBFS. EditMode tests 144/144. Profile restored.

- S07 and S08 were shot as a single shot, S07, 7.5 s. The number S08 is no longer used.
- S09: instead of the bat, three nails pin down the crooked K.
- Live game: `GameplayStage` sets up the start of the battle, after that the normal rules apply. The health of some zombies, and of the hero in the Director scene, was changed for the shoot only. The game's rules and balance weren't touched.
- The title is written as CHOOSE THE SIDE and sits at the very end, over the Director piece.
- The body glow during possession and rage is weaker in the staged scenes (`ZombieView.BodyTint`); in the game it's the same as before.
- The first version of the video and its pieces are in `TD-opus/AgentBackup/cine/v1/`.
- The sound was checked by measurements only; nobody has judged it by ear yet.

# Fixes v8 — DeadStock trailer, third version

## The request, verbatim (translated)

> Nice, let's do the last fixes:
> 1) shot 7, at second 6 let's have the cart crash straight into the boss, because right now the boss stands in the corner on the right and you can't see them. and let's also have slightly fewer zombies on the right side, also at second 6, specifically the 2 outermost zombies that for some reason just stand there and block the boss.
> 2) shot 1, well now the hero jumps and turns at the same time in some crooked way, let's have them just jump while looking at the passers-by, and then, when they come down and touch the ground, that's when they turn to the viewer and do Eureka!
> 3) shot 3 right now the engineer holds the hammer in a really crooked way, fix it. and the turret animation was better before, let's keep the previous turret animation, but I do like the animation with 3 nails in the bat, let's keep the new bat animation.
> 4) shot 5 is good, but our turret doesn't manage to kill the zombies in time, as if it's weak, let's make it stronger.
>
> 5) About the gameplay, it came out kind of unnatural, broken, with the hero pausing as if they're standing around with nothing to do, let's make it more dynamic. For the katana, for example, we can have slightly fewer zombies, and not collect resources or burn sprouts afterwards. And S10_defence.mp4 came out too static. S10_cart is almost okay, the hero shouldn't have stood still at the start, and don't burn sprouts at the end.
> By the way, let's change the "Choose the side" text, or better, let's put it between the hero and zombie gameplay as an insert in the style of the S9 title shot, only instead of letters flying out one by one, all the letters land epically at once and it says "Play as Zombie".
> 6) S9 logo, remove the nails you just added, let's keep the previous bat.

## Stage 1. Staged shots

- [x] 1. S07: the cart crashes straight into the Director, who is centred and visible. The two outermost zombies on the right are gone.
- [x] 2. S01: the jump faces the passers-by, the turn to the viewer comes only after landing, then "Eureka".
- [x] 3. S03: the hammer sits straight in the fist. The turret uses the first version's animation, the bat with three nails the new one.
- [x] 4. S05: the turret kills faster and more confidently.
- [x] 5. S09: no nails, the bat from the first version is back.
- [x] 6. The PLAY AS ZOMBIE insert in the S09 style: all the letters land at once.

## Stage 2. Live game

- [x] 7. Katana: fewer zombies, the hero is always moving, no collecting resources or burning sprouts.
- [x] 8. Cart: the hero is moving from the first frame, no burning sprouts at the end.
- [x] 9. Defence: the hero runs, slashes and shoots instead of standing.
- [x] 10. Director: check for hero pauses.

## Stage 3. Editing

- [x] 11. Order: hero → insert → Brute → Director. The CHOOSE THE SIDE title is removed.
- [x] 12. Build, tests, profile, documents.

## Results

Video `trailer/3d-footage/deadstock-trailer.mp4`: 58.7 s, 1920×1080, 24 fps, −12.9 LUFS, peak −1.5 dB.

- **S07.** The Director is centred; the cart hits them at 5.3 s and carries them until the explosion at 5.8 s.
- **S05.** 15 zombies, the turret fires more often. By the end of the shot nobody is standing.
- **Live game.** The stashes are empty and there are no sprouts, so there are no "collect" or "burn" prompts on screen. Katana: 20 zombies instead of 31. The recordings are new: katana 88 frames, cart 78, defence 124.
- **Director.** The piece was reviewed: the hero is moving, no pauses, I didn't reshoot it.
- **Insert.** Files `S08*`, code `ShotZombie.cs`. The CHOOSE THE SIDE title is removed, with a fade to black at the end. The horde music comes in as the letters hit.
- **Verification.** EditMode tests: 144 passed. The profile was restored from the snapshot. The picture was reviewed on contact sheets. The sound wasn't checked by ear, only its loudness.
- The second version of the video and shots is in `TD-opus/AgentBackup/cine/v2/`.

# Fixes v9 — DeadStock trailer, fourth version

## The request, verbatim (translated)

> Last fixes:
> 1) s1 The animation is now slow, after the hero lands from the surprise they kind of stall, zone out for half a second and then do the eureka, it was supposed to be smooth with no pauses.
> 2) s3 take another look at what we got and what we had, the engineer's hand with the hammer is buggy now, fix it
> 3) s5 now the turret kills zombies too effectively, make it slightly weaker.
> 4) S10_cart.mp4 came out well, exactly what we need, the only thing is that the hero crashes the cart into a pillar that doesn't break, let's crash into the shelves, which then come tumbling down like dominoes (after the explosion show another second and a half of them tumbling)

## Causes

- S01: between the landing and "Eureka" there's a 0.38 s turn with lowered arms. Hence the pause.
- S03: the fist is calculated from the point of impact, so the elbow and fist go into the face. In the first version the arm went through a point to the side, above the shoulder.
- S05: 15 zombies drop every 0.12 s, and by the end nobody is left. In the second version about five were standing. We need the middle ground.
- Cart: the steering stays turned upward during the ride, and there's a pillar on the line. There are too few shelves nearby for a long domino run.

## Tasks

- [x] 1. S01: the landing goes straight into the turn with a raised arm, no empty frames.
- [x] 2. S03: a swing from the side above the shoulder, as in the first version. The arm stays out of the face, the wrist is straight, at the end too. The turret and bat animations are unchanged.
- [x] 3. S05: the turret is slightly weaker; by the end of the shot a few zombies are still coming.
- [x] 4. The cart crashes into shelves and they fall like dominoes. At least 1.5 s of the fall is shown after the explosion.
- [x] 5. Editing, sounds, check of the joins and loudness.
- [x] 6. Tests, profile, documents.

## Results

- S01: 3.75 s instead of 4. Landing at 1.42 s, finger up at 1.62 s, dash to the doors at 2.4 s. All the following shots moved 0.25 s earlier.
- S03: the swing comes from the side of the head, the hammer sits firmly in the fist, and on impact the hammer face hits the nail (`CineActor.Strike`). The wrist is straight at the end.
- S05: 19 zombies, dropping every 0.14 s instead of 0.12. At the end 3–4 are still climbing over the pile.
- Cart: new location, seed 35. It drives past the pillar and crashes into the refrigerators, and eight fall like dominoes. 1.8 s after the explosion. The piece is 82 frames.
- Video: 58.6 s, −12.9 LUFS, peak −1.6 dB. The joins were reviewed frame by frame. The sound wasn't checked by ear.
- EditMode tests: 144 of 144. Profile restored.
- Previous version: `TD-opus/AgentBackup/cine/v3/`.

# Fixes v10 — DeadStock trailer, fifth version

## The request, verbatim (translated)

> nice, last fixes:
> 1) s5 leave the turret's tempo as it is now, just make the zombies a little faster, so that they manage to get deeper into the store. but the turret's rate of fire stays the same.
> 2) s3 finally a good crafting animation. The only thing is, the first 2 animations are absolutely top, but when the shot ends and the hero raises the bat in their hands (at 3+ seconds) a third effect appears out of the bat, let's do without it. Meaning, at the very end of the shot sparks come out of the bat when the hero has already raised it, let's go without those last sparks. But I like the crafting sparks, don't touch them.
> 3) S7 last frame, after the explosion our hero looks at the top left corner, have them look at the top right corner. and give them a different victory pose, a proud one.
> 4) The text in S04, let's not do "О! Пригодился" ("Oh! Came in useful"), but in English "Yeah, Useful!"

## Tasks

- [x] 1. S05: the zombies are faster and get deeper, the turret's tempo is unchanged.
- [x] 2. S03: no sparks once the bat is raised. The crafting sparks are unchanged.
- [x] 3. S07: at the end the hero looks up and to the right, in a new proud pose.
- [x] 4. S04: the caption "Yeah, Useful!".
- [x] 5. Editing, check of the shots and loudness.
- [x] 6. Tests, profile, documents.

## Results

- S05: Walkers move at 4 and 5.2 m/s instead of 3.2 and 4.2. The turret didn't change: 19 zombies, dropping every 0.14 s.
- S03: the last burst of sparks is removed, the sound stays.
- S07: the hero gets up, takes the bat from behind their back and puts it on their shoulder. Fist at the waist, chest out, chin up, looking up and to the right.
- S04: the game's font draws the caption in capitals: "YEAH, USEFUL!".
- Video: 58.6 s, −12.9 LUFS, peak −1.7 dB. Shot lengths are unchanged. The sound wasn't checked by ear.
- EditMode tests: 144 passed. Profile restored.
- Previous version: `TD-opus/AgentBackup/cine/v4/`.

# Fixes v11 — DeadStock trailer, sixth version

## The request, verbatim (translated)

> Nice, last fixes:
> 1) S10_katana.mp4 add another half a second in the final edit.
> 2) S10_cart.mp4 good, but for some reason in the middle, when the dominoes are falling, before the last one falls, the camera lags a bit and drifts to the left, gently fix the camera. The animations are good.
> 3) S10_defence.mp4 nice, but our character lags for some reason, as if they're blinking around instead of moving smoothly.
> 4) S07.mp4 niiiice, a micro fix, the hero looks too far up and to the right, let's have them look a little closer to the camera but still at the top right corner. so that both eyes are visible and not just one like now.

## Causes

- Jerks in `cart` and `defence`: during recording the camera was smoothed by real frame time, which jumps around. The hero twitched relative to it.
- `cart`: the camera also shook with every fallen shelf and followed the hero, who was running left.
- `defence`: the hero also changed direction between two targets every tick.

## Tasks

- [x] 1. Katana: +12 frames in the edit (88 → 100).
- [x] 2. Cart: steady camera, a smooth pull-away to the dominoes.
- [x] 3. Defence: the hero moves smoothly.
- [x] 4. S07: looking up and to the right, both eyes visible.
- [x] 5. Editing, check of the shots and loudness.
- [x] 6. Tests, profile, documents.

## Results

- During recording the camera moves in an even step of 1/24 s. In the normal game it's unchanged.
- `cart` and `defence` were reshot with the same seeds and staging. The live game doesn't repeat frame for frame, so the sounds were fitted to the new takes.
- `cart`: the shake is reduced to 0.35, and all eight domino shelves are in frame. In `defence` the hero's turns are smoothed.
- Video: 59.1 s, −12.9 LUFS, peak −0.9 dB (was −1.7). The sound wasn't checked by ear.
- EditMode tests: 144 passed. Profile restored.
- Previous version: `TD-opus/AgentBackup/cine/v5/`.

# Fixes v12 — a new scream at the start

- [x] `deadstock-trailer-v1-scream.mp4`: the picture and sound of the first variant, but the first zombie screams with the new `zombie/screech.wav`, 5–7 dB quieter than before. Laid over `deadstock-trailer-v1-final.mp4` (which has no scream there) from 0.38 s, the scream itself is heard from 0.5 s, file volume 0.5. Not checked by ear.
- [x] `deadstock-trailer-v1-scream2.mp4`: the Walker's growl in S01 (0.7 s) is quieter still; in S06 the Runner's leap (19.1 s) screams with the new `zombie/groan_3.wav`, and in slow-mo it gets muffled along with everything else. The replacements are recorded in `SWAP` in `make_trailer.py`, build: `python trailer/edit/make_trailer.py sound`. The script takes the other sounds from `TD-opus/old_sound`. Not checked by ear.
- [x] `deadstock-trailer-v1-scream3.mp4`: at the start of S07 (24 s) the roar and `boss_wave` played at once over the music and grated. Replaced with a crowd: `growl_3` and `groan_3` twice each, staggered, with different volume and pitch (`DROP` and `CROWD` in `make_trailer.py`). Not checked by ear.
- [x] `deadstock-trailer-v1-scream4.mp4`: in S07, while the cart knocks down zombies (27–29 s), added `attack_3`, `growl_2`, `attack_2`, `groan` and `attack_3` once more at a lower pitch, between the hits. The list is in the same place, in `CROWD`. Not checked by ear.
- [x] Final: `deadstock-trailer-v1-final.mp4` is a copy of `scream4`, chosen by ear. The previous file with this name (without the scream at the start) is now `deadstock-trailer-v1-hz.mp4`. The trailer is closed.
