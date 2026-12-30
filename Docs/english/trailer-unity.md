# DEADSTOCK · building the shots in Unity

A memo for the agent: what stands in each shot, who moves how, where the camera looks from.
Story — [trailer.md](trailer.md), key images — [trailer-storyboard.md](trailer-storyboard.md), progress — [trailer-fixes.md](trailer-fixes.md).

> **Status as of 30 Dec 2026:** the sixth version has been shot (fixes v11). The former S07 and S08 are one shot, S07, and S08 is now the PLAY AS ZOMBIE insert. The numbers in the "Shots" section are the original staging of the first version; some were adjusted to the picture during the shoot. Exact values are in the shot's code and on the scene object.

## How to fix and reshoot

Commands are run from `TD-opus/`.

| What you need | How |
|---|---|
| Camera, light, focus | `TD/Trailer/Open Scene`, object `S01`…`S09`, adjust the keys in the inspector, save the scene |
| A shot's movement, effects, sound | `Scripts/Presentation/Cinematic/Shot*.cs` |
| Sets and props | `Editor/Cinematic/TrailerSet.cs`, `Editor/Art/CineArt.cs`, the street — `CineStreetArt.cs`. Then `TD/Trailer/Rebuild Scene, Keep Cameras And Light` |
| Draft of a shot | `bash AgentScripts/film.sh "S07" draft`, ends up in `AgentBackup/cine/draft` |
| Final shot | `bash AgentScripts/film.sh "S07"`, overwrites `trailer/3d-footage/S07*` |
| Live game | `ev.sh SaveBackup` → `live.sh '{"name":"a","seed":14,"wave":3,"from":22,"length":9}'` → `play.sh stop` → `ev.sh SaveRestore`. Parameters — `GameplayRecorder.Take` |
| Live game, staged scene | Scenes `katana`, `cart`, `defence`, `boss` in `Editor/Cinematic/GameplayStage.cs`. Instead of `live.sh`: `bash AgentScripts/scene.sh name scene seed wave seconds distance`, for the horde add `',"horde":true'` at the end |
| Editing, music, titles | `python trailer/edit/make_trailer.py` from the root, needs ffmpeg |

- `Rebuild Scene As Staged In Code` resets cameras and light to the code. Manual edits in the scene will be lost.
- Shots S01–S09 repeat exactly. The live game doesn't: a rerun with the same seed comes out different, so don't delete the `S10_*.mp4` pieces.
- `GameplayStage` only sets up the start of the battle: positions, health, stars, towers. After that both sides send ordinary commands and `MatchSim` calculates everything. The stashes are empty and there are no sprouts, so that prompts don't distract from the fight.
- Takes were shot with: `katana` seed 40, wave 3, distance 13.5; `cart` seed 35, wave 3, 15; `defence` seed 46, wave 4, 14.5; `boss` seed 46, wave 5, 12.5. For `cart` there's also `',"shake":0.35'` at the end of the command.
- During recording the live game camera moves in an even step of 1/24 s (`CameraRig.FilmStep`), not by real frame time, otherwise the hero twitches. `shake` is the shake strength, `glide` is the seconds of the pull-away to the `GameplayStage.Eye` point: in `cart` the camera glides over to the dominoes after the explosion.
- `Shot*` writes its sounds to `S0X.sounds.txt`, and the edit picks them up by itself.

## Rules

- The scene is `TD-opus/Assets/_Game/Scenes/Trailer.unity`, separate from the game. The combat simulation isn't involved; we don't touch the match rules.
- Each shot is its own object, `S01`…`S09`, with camera keys, actors and light. It can be adjusted and reshot separately.
- Models and movements are the real ones from the game: `Puppet` for characters, `EffectsView` for effects. There's no new rig.
- The staging is repeatable: fixed step and seed, the same render every time.
- **The hero has no facial animation.** We play emotion with the body, and overplay it: shoulders, arms, a sharp head turn. ref2vid will add the face.
- Before a scene: `guard.sh` = `free`, a profile snapshot before Play Mode, restore afterwards.

## What the render gives you

| File in `trailer/3d-footage/` | What it is |
|---|---|
| `S01.mp4` | 1920×1080, 24 fps, with 12-frame handles at the start and end |
| `S01_cut.mp4` | Exactly the edited piece, the input for ref2vid |
| `frames/S01_F.png`, `_M`, `_M2`, `_L` | Frames for ref2img, numbers from the storyboard table. Without motion blur |
| `S01.sounds.txt` | The shot's sounds: second, name, volume, pitch |
| `S10_katana.mp4`, `_cart`, `_defence`, `_body`, `_boss` | Full live game recordings. Which piece is used is set in `LIVE` in `make_trailer.py` |
| `deadstock-trailer-v1-final.mp4` | The final edit. `make_trailer.py sound` rebuilds the sound and writes to `deadstock-trailer-v1-scream4.mp4` |

## Store map

`x` goes right, `z` goes deeper, the entrance is at point 0. The street is `z < 0`. Wall height 4.4 m, lamps 3.8 m.

```text
 z
 40 ┌────────────────────── back wall ───────────────────────┐
    │  ▒▒▒ domino 3 · z 35                                   │
    │  ▒▒▒ domino 2 · z 33                  ║ shelf  ║ shelf │
    │  ▒▒▒ domino 1 · z 31 (yellow frame)   ║ x 5    ║ x 9   │
    │  │                ← horde comes out   ║ S06    ║       │
    │ fridges  long aisle  z 22–26          ║ fight  ║       │
    │ x−10.5  x −8                          ║ z14–28 ║       │
    │  │   S07            workbench         ║        ║       │
    │  │   cart z 10      x −1, z 14                         │
    │  │                          ▓▓▓ shelf with the turret  │
    │  │            █ tool        x 2…6, z 9.5               │
    │  │            █ wall        S04, S05                   │
    │  │            █ x −3, z 1.5…10.5  S02                  │
  0 └──────────────────══ doors x 0 ══────── shop window ────┘
    alley x −12…−8         pavement z 0…−4      S01
```

In S02–S05 the long aisle is hidden behind the tool wall. Light: sun from the upper left from the street, cool lamps inside, a beam from the hole in the roof above the S06 aisle.

## Props

| Already in the game | Id or prefab |
|---|---|
| Hero, 5 zombies | `hero`, `zombie/Walking`, `Runner`, `Tank`, `Special`, `Boss` |
| Turret | `tower/Nailgun/1` |
| Bats | `item/bat` (smooth), `weapon/spiked_bat` |
| Shelves, refrigerators, crates, floor, street, buildings | `Prefabs/Environment/retro/` |

| To build | Size and what matters |
|---|---|
| Passers-by, 2 | Height 1.7 m, the hero's skeleton. Cream shirt / lavender and a yellow scarf |
| Bags, 2 | The paper one bursts: baguette and oranges are separate |
| Nailer, planks with a hammer, hammer | Attached to the hand, axis along +z |
| Diploma | 0.36 × 0.25 m, slightly larger than life, gold "ДИПЛОМ / ИНЖЕНЕР" ("DIPLOMA / ENGINEER") |
| Workbench | 2.4 × 0.95 × 0.9 m, blue drawing |
| Tool wall | 3 m module, 2.4 m high, three empty hooks for the hero's items |
| Gas cart | Two red cylinders **low, at wheel height**, valves backward, yellow tape, a ram with nails, a footboard at the back, fire as separate parts |
| Cylinder cage, roll of tape | |
| Doors | Two leaves, hinge at the edge, glass separate |
| High walls, beamed ceiling, roof hole, lamps, shop window, awning, sign | In a match the store has no roof; a low camera needs its own |
| DEADSTOCK letters | 9 separate letters, 1 m high |

## Shots

Times are from the start of the edited piece. The ±0.5 s handles are acted too: movement starts earlier and doesn't freeze at the end.

### S01 · Street · 3.75 s
- **Composition.** Hero right of centre, large. The alley deep on the left, the storefront receding in perspective on the right. Passers-by 4 m behind the hero, above their left shoulder.
- **Positions.** Hero `x −5 → −1.5`, `z −2`, walks in +x. Passers-by `x −9`. The Runner comes running from deep in the street on the left, the Walker hobbles right behind the woman.
- **Animation.** Hero: walk 1.5 m/s → body turn 0.15 s → look into the camera → Eureka! light bulb above the head → sprint into the store at 5 m/s. Runner: 6 m/s, a leap with a grab at 0.5 s, the man falls on his back. Walker: 1.3 m/s, grabs by the shoulders, head tilts to the neck; at 2.2 s turns its head to the hero.
- **Props.** Bags in the hands, groceries scatter in a physics arc. The door leaf opens from a push.
- **Effects.** An impact star on the knockdown, dust under the boots, the Eureka light bulb above the hero. No blood.
- **Camera.** 32 mm, height 1.3 m, 2.8 m ahead of the hero, pulling back at their speed. From 2.4 s it swings right to the doors.

### S02 · Tool wall · 3.0 s
- **Composition.** Clean profile. The tool wall fills the whole background, the hero is full height, running right.
- **Positions.** Hero `x −1.7`, `z 0 → 11`. Items on the wall: nailer `z 3`, planks `z 5.5`, bat `z 8`.
- **Animation.** Run at 4.5 m/s. At 0.6 / 1.2 / 1.8 s the left hand grabs from the wall, the torso twists toward it, the item flies into the armful under the right arm. At 2.5 s feet forward, torso back, a 1 m skid.
- **Props.** The item on the hook hides on the grab frame and appears in the hand. The hook swings, 3–4 tins fall. The workbench enters from the right.
- **Effects.** A streak line on each grab, dust on the skid.
- **Camera.** 28 mm, height 1.1 m, `x 1.3`, looks in −x, travels with the hero, slightly overtakes them on the skid.

### S03 · Workbench · 3.2 s
- **Composition.** The table fills the whole bottom of the frame, the hero behind it from the waist up, the turret on the table at left, the bat at right.
- **Positions.** Workbench `(−1, 14)`, hero on the far side, facing the camera.
- **Animation.** Hammer wind-up 0.15 s, blow 0.05 s, pause. Blows at 0.3 and 0.7 s on the turret. Pulls the bat closer. Blow at 1.3 s. Tosses the bat up, catches it on the shoulder at 1.8 s, chin up.
- **Props.** Empty tripod + nailer → turret on the flash of the second blow. Smooth bat → bat with nails on the flash.
- **Effects.** Sparks, an impact star, the nails and the jar hop, a camera jolt.
- **Camera.** 40 mm, height 1.05 → 1.35 m, push-in from 2.2 to 1.7 m.

### S04 · Diploma · 4.5 s
- **Composition.** Hero on the left from the waist up, top shelf and turret on the right. At 1.9 s the diploma is in the centre, cover to the camera.
- **Positions.** Shelf `x 2…6, z 9.5`, top at 1.2 m. Turret on the left edge, `x 2.6`. Hero `x 1.5`, facing right.
- **Animation.** Lowers it with both hands. Lets go; at 0.7 s the turret tilts 14° around the short support and wobbles with damping. Catches it with the left hand. Pats with the right: hip, other hip, chest. Takes it out, holds for 0.5 s. Bends down, slips it underneath. Turret level, with a little spring. Hands on hips. At 3.6 s the turret head turns to the doors, at 4.0 s the hero's head follows.
- **Props.** The whole turret on its own pivot point. Diploma: pocket → hand → under the support, edge visible. The bat with nails on the back.
- **Effects.** A bead of sweat, a small glint on the gold. Nothing else, this is comedy.
- **Camera.** 45 mm, height 1.15 m, in front of the shelf from `z 7`, looks in +z, a 20° arc to the right. Focus: turret → diploma → face.

### S05 · Breach · 3.0 s
- **Composition.** Turret large on the left, doors in the centre, light from the street in our face. The right side is free for the Runner.
- **Positions.** The camera at `(1.9; 1.65; 11)` looks at the doors. 10 zombies behind the glass.
- **Animation.** Palms banging. At 0.5 s the door leaves fly off and tumble 3 m. Walkers push in shoulder to shoulder. Turret: the head tracks targets, bursts at 0.8 / 1.4 / 2.0 / 2.6 s, recoil. They fall backward, into a pile. The Runner from 1.8 s: vaults the pile, 7 m/s, leaps at the lens, cut down at 2.8 s.
- **Props.** Door leaves separate, 40 glass shards. The edge of the diploma under the turret.
- **Effects.** Muzzle flashes that light the shelves, nail streaks, casings, dust, light rays.
- **Camera.** 30 mm, handheld tremble, a jolt when the door is hit.

### S06 · Bat · 6.5 s
- **Composition.** Hero on the left, enemies on the right. The camera stays low throughout, the shelves converge into the depth.
- **Positions.** Aisle `x 7`, `z 14–28`. Hero `z 18`. Walker 1 is 3 m away, the Runner runs out from `z 28`, Walker 2 from the passage at `z 21`.
- **Animation.** Hit 1 at 1.0 s: 80° twist, the Walker flies 2.5 m into a shelf, tins rain down. Runner 6 m/s, leap from 2.3 s, the hero ducks 70°, slow motion 0.25× from 2.4–3.6 s, a turn, a hit in the back. Overhead blow at 4.4 s: the Walker is squashed to 0.5 of its height and falls. At 5.2 s the hero straightens up, bat down, head slowly to the left.
- **Props.** One bat, in the right hand, with the other hand on the grip. 20 tins. At 5.2 s the tins tremble.
- **Effects.** The bat's trail in an arc, a star on every hit, a white silhouette flash, a 2-frame freeze on contact.
- **Camera.** 32 mm, height 0.7 m, radius 3 m, a 120° arc over 6 s. Closer in slow motion, down to 2.2 m.

### S07 · Crowd and cart · first 2.5 s of 7.5
- **Composition.** Like `v1 s18`: the hero's back on the left, refrigerators on the left, orange shelving on the right, the horde across the full width. From 1.0 s the camera is at the cart's wheels.
- **Positions.** Aisle `x −8`. Hero `z 9`, cart `(−9; 10)`, cylinder cage by the refrigerator. Horde `z 18–26`: 9 Walkers, 3 Runners, 2 Brutes, 1 Conductor, the Director in the centre.
- **Animation.** The horde walks at the camera, each with their own step phase. Hero: shoulders drop, a look to the left, bat goes behind the back. The cylinders fly in at 1.0 and 1.3 s, the tape is wound by 1.8 s, a palm slaps the valve at 2.2 s, a boot is on the footboard.
- **Props.** Plain cart → cylinders, tape and ram are added on the hits.
- **Effects.** The floor trembles, the Conductor's sparks, a white jet of gas, the first spark.
- **Camera.** 28 mm, height 1.5 m behind the back → at 1.0–1.3 s drops to 0.5 m, behind and to the left of the cart. Then the ram, without a cut.

### S07, second half · Ram · 5.0 s
The former S08, shot in `ShotHorde.Ram.cs` without a cut.
- **Composition.** The main sample is `v1 s21`: from behind, left and low, the hero large on the left, passengers on the right, a crosswise shelf at the end.
- **Positions.** Cart `x −8`, `z 10 → 30`, speed up to 9 m/s. Dominoes at `z 31, 33, 35` across the aisle, falling away from the camera.
- **Animation.** Jumped on, crouched, hands on the handle. At 0.6 and 0.9 s two Walkers fold over the basket and ride along, feet dragging. At 1.2 s the Runner goes into a refrigerator, at 1.6 s a Brute into the shelving. At 2.5 s the hero pushes off, 0.35× until 3.1 s, landing, roll. Impact at 3.3 s. Shelves at 3.6 / 4.0 / 4.3 s, with the Director under the last one. The hero is up by 4.7 s, hand to the goggles.
- **Props.** The cart with fire, 30 pieces of debris, a wheel, a crown.
- **Effects.** Jets, sparks from the wheels, streaks on the floor. Explosion: a white frame, a fireball, a ring, black smoke, light. The strongest camera jolt in the video.
- **Camera.** 26 mm, height 0.7 m, 2.5 m behind and to the left, chasing with a lag. From 2.5 s it brakes near the hero at `z 25` and raises its gaze to the explosion.

### S09 · Logo · 2.3 s
- **Composition.** DEADSTOCK centred, two thirds of the width. Dark smoke, fire from below.
- **Animation.** The letters fly in from the camera, in the groups DEAD / STOCK, in place by 0.8 s. The smoke parts. At 0.96 s the bat with nails sticks into the K. Then silence and a slight push-in.
- **Camera.** 50 mm, dead centre.

### S08 · PLAY AS ZOMBIE insert · 1.6 s
Sits inside S10, between the defence and the Brute. Code `ShotZombie.cs`, with the base shared with S09 in `CineTitle.cs`.
- **Animation.** All the letters fly out of the lens at once and land heavily at 0.36 s: flash, sparks, tremble.
- **Light.** Green from below instead of fire.

### S10 · Live game · 25.3 s
The real simulation with the interface:
1. `katana`, 4.2 s: a shot, hits, a dash, Whirl.
2. `cart`, 3.4 s: Runners, the cart through the crowd into a row of refrigerators, dominoes. `AgentScripts/Chain.cs` works out which shelves will fall for a given seed.
3. `defence`, 5.2 s: the generator, nine towers, three crowds, the hero always moving.
4. The S08 insert, 1.6 s.
5. `body`, 5 s: possessing the Brute. An ordinary bot match.
6. `boss`, 6 s: the Director's three skills and a fight, fade to black.

## Order of work

1. Props → look at each one in a screenshot.
2. Store and street → overall view, map check.
3. Filming module and render → a test on one shot.
4. **S07 and S06 first:** the hardest and the most important. Then S01, S05, S04, S02, S03, S09, S10.
5. Each shot: contact sheet → fix → final render → F / M / L → tick in the plan.
6. Editing and sound.

## When a shot is done

- The action is clear without sound or captions, on a single viewing.
- The hero and the enemy read as silhouettes, nobody sinks into anything, feet don't slide.
- The items in the hands match the table in the [script](trailer.md).
- F / M / L are exported and match the storyboard description.
