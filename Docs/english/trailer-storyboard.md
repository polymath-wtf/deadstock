# DEADSTOCK · storyboard v05

[Script](trailer.md) · [References](trailer-references.md) · [Video prompts](../trailer-context/trailer-vid-prompts.md) · [Unity assembly](trailer-unity.md)

**24 fps.** One shot = one cut = one ref2vid pass. Every shot needs **3 images: F** (first), **M** (middle), **L** (last). Where one shot holds two important events, there's also an optional **M2**.

| Shot | In the video | Length | Frames | F | M | M2 | L |
|---|---|---:|---:|---|---|---|---|
| [S01](#s01) street | 0.0–3.75 | 3.75 s | 90 | 0 | 44 · 1.8 s | | 89 |
| [S02](#s02) tool wall | 3.75–6.75 | 3.0 s | 72 | 0 | 43 · 1.8 s | | 71 |
| [S03](#s03) workbench | 6.75–9.95 | 3.2 s | 77 | 0 | 20 · 0.8 s | 48 · 2.0 s | 76 |
| [S04](#s04) diploma | 9.95–14.45 | 4.5 s | 108 | 0 | 46 · 1.9 s | 62 · 2.6 s | 107 |
| [S05](#s05) breach | 14.45–17.45 | 3.0 s | 72 | 0 | 14 · 0.6 s | | 71 |
| [S06](#s06) bat | 17.45–23.95 | 6.5 s | 156 | 0 | 65 · 2.7 s | 106 · 4.4 s | 155 |
| [S07](#s07) crowd and ram | 23.95–31.45 | 7.5 s | 180 | 0 | 36 · 1.5 s | 96 · 4.0 s and 142 · 5.9 s | 179 |
| [S09](#s09) logo | 31.45–33.75 | 2.3 s | 55 | 0 | 16 · 0.7 s | | 54 |
| [S10](#s10) game | 33.75–59.1 | 25.3 s | 608 | — | — | | — |

> **Fixes v7–v11.** Shots S01, S03, S05, S07, S09 have been reshot; make their images from the new `frames/`. The `S08*` files are now the PLAY AS ZOMBIE insert inside S10, which we don't stylize. The old S07 and S08 are one shot, S07, without a cut. The descriptions and prompts below were written for the first version: where they disagree, the frames in `trailer/3d-footage/frames/` are right, load them last. The "S08" section describes the second half of S07: its F is no longer needed, M is frame 96 (`S07_M2`), M2 is frame 142 (`S07_M3`), L is frame 179.

The number is the frame inside the edited piece, counted from zero. Times in the descriptions are also from the start of the piece.

## How to make the images

1. **Order.** First the missing sheets from the [references](trailer-references.md#todo). Then F, and from it M and L.
2. **Input.** The numbers `Image 1, 2, 3…` in a prompt are the upload order from the "Input" line.
3. **Frame from Unity.** Once the footage is shot, take the same frame from it (`trailer/3d-footage/frames/S01_F.png`) and upload it **last**. Add to the end of the prompt:

```text
The LAST image is the 3D blockout of this exact frame. Copy its camera, crop, poses and object positions precisely; take character design, materials and finish from the other images. Add facial expression as described.
```

4. **Final version only from a Unity frame.** Without it the image works as a sketch: the poses will drift from the footage, and the video will start to swim.
5. **Save** to `trailer/shots/v2/` as `S01_F.png`, `S01_M.png`, `S01_L.png`.
6. **Wrong face or item?** Leave only the relevant sheet and the finished image as input, and ask to fix a single detail.

The old images from `trailer/shots/v0/` are used as composition samples. The characters themselves come from the new `concept-art-*` sheets.

---

<a id="s01"></a>
## S01 · Street · 3.5 s

**Camera.** 32 mm, chest height, tracks back ahead of the hero, swings right at the end and reveals the doors. Alley on the left, storefront on the right.

- 0.0 — the hero walks toward camera, two people with bags behind their shoulders. No. 13 is already running from deep in the street on the left, a Walker hobbles behind the woman.
- 0.5 — the Runner knocks the man down, the bag flies. The Walker grabs the woman.
- 0.9 — the hero turns around, jumps back.
- 1.4 — looks at us, finger up, a light bulb flashes above their head: "Eureka!"
- 2.0 — a second Walker notices the hero.
- 2.4 — bolts for the doors.

### S01 · F · frame 0
**Input:** 1 [concept-art-hero.png] · 2 [shop.png] · 3 [concept-art-runner.png] · 4 [civilians.png], until it exists — [v0 S1.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading and warm bounce light. Chest-height 32 mm view down a sunny sidewalk. The engineer from Image 1 walks briskly straight toward camera, slightly right of centre, framed from the knees up, relaxed half-smile, empty gloves, backpack on. The storefront of Image 2 runs along the RIGHT side in perspective: yellow awning, crossed-hammers-and-basket sign, glass double doors near the right edge. Four metres behind him, over his left shoulder, the two shoppers from Image 4 stroll with their bags: a man in a cream shirt with a paper bag, a woman in lavender with a red bag. At far left, down the street, the yellow-haired runner with bib 13 from Image 3 is already sprinting toward the shoppers, small but clearly readable; right behind the woman a walker in a red cap and red apron stumbles closer. Nobody has noticed them. Hard morning sun from upper left, blue sky. No text besides the bib number.
```

### S01 · M · frame 34 · "Eureka!"
The Engineer turns around and freaks out, then looks at us: "Eureka!" A good-idea light bulb appears above their head. The Walker is already turning its head toward them.
**Input:** 1 [concept-art-hero.png] · 2 [concept-art-runner.png] · 3 [concept-art-walker.png] · 4 [civilians.png] · 5 the finished `S01_F.png`

```text
One horizontal 16:9 film frame, the same street, light, lens and finish as Image 5, 1.4 seconds later. EUREKA moment. The engineer from Image 1 fills the right half from the thighs up, facing camera and looking straight at us: one arm shot straight up with the index finger pointing, the other arm flung out to the side, eyebrows raised, eyes wide and sparkling, mouth open in a delighted shout as if he has just had a brilliant idea. He is inspired, not scared. Directly above his hair floats one big glowing cartoon light bulb, warm yellow, with a graphic star burst and a few paper-white spark shards around it; its light warms his hair and shoulders. Behind him at left, in comic contrast, the attack goes on: the runner with bib 13 from Image 2 sits on the cream-shirt man of Image 4 on the ground, oranges roll out of the torn paper bag; a walker in red cap and red apron from Image 3 grabs the woman in lavender from the front, her red bag flies up; at far left a second identical walker has already turned his glowing yellow eyes to the engineer and reaches out. Clear gap between the engineer and the group. Bloodless. No text besides the bib number, no speech bubble.
```

### S01 · L · frame 83 · to the doors
**Input:** 1 [concept-art-hero.png] · 2 [shop.png] · 3 [concept-art-walker.png] · 4 the finished `S01_F.png` · composition: 5 [v0 S3.png]

```text
One horizontal 16:9 film frame, same street, light and finish as Image 4. The camera has swung right to the shop entrance of Image 2, loosely composed like Image 5. The engineer from Image 1 is running into the store, seen from behind, backpack and bedroll clear, one boot in the air, both orange-framed glass doors just shoved open inward by his arms. Through the open doors: a bright store interior with long aisles, ceiling lamps and an orange tool wall on the left. At the left edge only the green outstretched hand of the walker from Image 3 reaches into the frame, too late. No added text.
```

---

<a id="s02"></a>
## S02 · Tool wall · 3.0 s

**Camera.** 28 mm, side-on, moves left to right level with the hero. The tool wall is behind them.

- 0.0 — the hero bursts in from the left, from the doors.
- 0.6 / 1.2 / 1.8 — the nailer, the planks with a hammer and the bat vanish from the shelves and pile up in their arms.
- 2.5 — skids to a stop, turns to the workbench.

### S02 · F · frame 0
**Input:** 1 [concept-art-hero.png] · 2 [hall-rack.png], until it exists — [v0 s5.png] · 3 [nail.png] · 4 [hammer.png] · 5 [bat.png], left half

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. Side-on 28 mm tracking shot inside a retro DIY store, waist height. A long orange tool wall like Image 2 runs across the whole background, parallel to the picture. The engineer from Image 1 bursts in at the LEFT third, sprinting to the right, full body visible, hands empty and already reaching for the shelf, panicked eyes on the tools. Ahead of him along the wall, left to right and well spaced: the orange handheld nailer from Image 3, the strapped bundle of planks with a hammer from Image 4, the smooth wooden bat with black grip from the LEFT half of Image 5 hanging upright. Sunlit glass doors still swinging at the far left edge. Tile floor, cream wall with orange and olive stripes above, cool ceiling lights. No signs or added text.
```

### S02 · M · frame 43 · bat
**Input:** 1 [concept-art-hero.png] · 2 [nail.png] · 3 [hammer.png] · 4 [bat.png], left half · 5 the finished `S02_F.png`

```text
One horizontal 16:9 film frame, same tool wall, side camera and finish as Image 5, further along the wall. The engineer from Image 1 is mid-stride in the centre, running right. Clamped under his RIGHT arm against the vest: the orange nailer from Image 2 and the strapped planks with hammer from Image 3. His LEFT glove closes around the black grip of the single smooth wooden bat from the LEFT half of Image 4, ripping it off its hook; the empty hook swings. Two empty places on the wall behind him show where the other tools were. A few screws and a tin tumble from the shelf. Teeth clenched, focused eyes. Background slightly streaked by speed, the engineer sharp. No added text.
```

### S02 · L · frame 71 · skid
**Input:** 1 [concept-art-hero.png] · 2 [nail.png] · 3 [hammer.png] · 4 [bat.png], left half · 5 [bench.png], until it exists — [v0 s9.png] · 6 the finished `S02_F.png`

```text
One horizontal 16:9 film frame, same store and finish as Image 6. The engineer from Image 1 skids to a stop on the tiles, leaning back on his heels, dust puffs under his boots, body in the centre-left. He hugs the whole loot: orange nailer from Image 2, strapped planks with hammer from Image 3, one smooth wooden bat from the LEFT half of Image 4 sticking up over his shoulder. At the right edge the near corner of a sturdy wooden workbench like the one in Image 5 enters the frame with a blue drawing on it. His eyes have just landed on it, eyebrows up: an idea. Orange tool wall ends behind him, grocery rows beyond. No added text.
```

---

<a id="s03"></a>
## S03 · Workbench · 2.5 s

**Camera.** 40 mm, across the table at the hero, a slow push-in from low to high.

- 0.3 / 0.7 — two hammer blows, sparks, the turret is assembled.
- 1.3 — BAM on the bat, nails pop out.
- 1.8 — lifts the bat onto their shoulder.

### S03 · F · frame 0
**Input:** 1 [concept-art-hero.png] · 2 [nailgun.png], the empty tripod at lower right · 3 [nail.png] · 4 [hammer.png] · 5 [bat.png], left half · 6 [bench.png], until it exists — [v0 s9.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. 40 mm view ACROSS a thick wooden workbench, camera just above the tabletop, facing the engineer from Image 1 who stands behind it, waist up, tongue between his teeth in concentration, claw hammer from Image 4 raised high in his right glove. On the table in front of him, left of centre: the empty black tripod on its wooden pallet from the LOWER-RIGHT quadrant of Image 2, the orange nailer from Image 3 resting on top of it, held by his left glove. The smooth wooden bat from the LEFT half of Image 5 lies at right, waiting. Blue drawing with a white turret outline under the pallet, loose nails. Behind him grocery shelves and cool ceiling lights, softly out of focus. No added text.
```

### S03 · M · frame 31 · BAM
**Input:** 1 [concept-art-hero.png] · 2 [nailgun.png], the view at upper right · 3 [hammer.png] · 4 [bat.png], both halves · 5 the finished `S03_F.png`

```text
One horizontal 16:9 film frame, exact camera, bench, background and finish of Image 5, 1.3 seconds later. At left on the table stands the finished turret from the UPPER-RIGHT quadrant of Image 2: orange body, yellow drum, black tripod, wooden pallet. The engineer from Image 1 smashes the hammer from Image 3 onto a bat lying across the bench in front of him: a sharp star-shaped yellow impact flash, orange sparks, and the iron collar with crooked nails of the RIGHT half of Image 4 has just popped out around its head. One bat only. His eyes squint, teeth bared, hair jolted, tabletop objects hop a centimetre. No added text.
```

### S03 · L · frame 59 · grin
**Input:** 1 [concept-art-hero.png] · 2 [nailgun.png], the view at upper right · 3 [bat.png], right half · 4 the finished `S03_F.png`

```text
One horizontal 16:9 film frame, same bench, background and finish as Image 4, camera a little closer and higher. The engineer from Image 1, chest up in the centre-right, rests the spiked bat from the RIGHT half of Image 3 on his right shoulder, one glove on the black grip, nail collar clearly visible beside his head. Proud crooked grin, one eyebrow raised, looking at his work. The finished orange turret from the UPPER-RIGHT quadrant of Image 2 stands at left on the table. Hammer lies on the wood, thin smoke rises. No second bat, no added text.
```

---

<a id="s04"></a>
## S04 · Diploma · 4.5 s

**Camera.** 45 mm, slightly below the top shelf, a slow half-circle. Hero on the left, shelf on the right. Composition from [v0 s11 (2).png].

- 0.0 — the turret is lowered onto the shelf.
- 0.7 — it tilts, wobbles.
- 1.3 — the hero pats down their pockets.
- 1.9 — the booklet is in their hand, the word "ДИПЛОМ" (Russian for "DIPLOMA") is visible.
- 2.6 — slipped it underneath, the turret levels out.
- 3.2 — hands on hips. "Yeah, Useful!". The barrel turns to the doors, that is, toward the camera.

### S04 · F · frame 0
**Input:** 1 [concept-art-hero.png] · 2 [nailgun.png], the view at upper right · 3 [bat.png], right half · 4 [hall-grocery.png], until it exists — [v0 s11 (2).png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. 45 mm medium shot in the store of Image 4, camera at chest height just below the top deck of a grey steel gondola that enters from the RIGHT. Its open top deck is at the engineer's chest level, stocked shelves below it. The engineer from Image 1 stands at left, waist up, carefully lowering the complete turret from the UPPER-RIGHT quadrant of Image 2 with both gloves on its wooden pallet; the pallet is a finger above the deck. The spiked bat from the RIGHT half of Image 3 is strapped to his backpack. Careful, slightly proud expression. The pallet's near front support is visibly chipped and shorter. A shaft of daylight from a broken skylight behind. No added text.
```

### S04 · M · frame 46 · the booklet
**Input:** 1 [concept-art-hero.png] · 2 [diplom.png] · 3 [nailgun.png] · 4 the finished `S04_F.png`

```text
One horizontal 16:9 film frame, same place, camera and finish as Image 4, 1.9 seconds later. On the shelf at right the turret from Image 3 leans badly to one side, its short chipped support hanging above a dark gap. The engineer from Image 1 steadies it with one glove without looking. With the other glove he holds up the small burgundy booklet from Image 2, just pulled from his chest pocket, cover facing the camera in the centre of the picture and sharp. On the cover above the gear emblem, clean gold capitals in Cyrillic read exactly "ДИПЛОМ". He stares at it with one raised eyebrow, a thought forming. No other text.
```

### S04 · M2 · frame 62 · under the support
**Input:** 1 [concept-art-hero.png] · 2 [nailgun.png] · 3 [diplom.png] · 4 the finished `S04_F.png`

```text
One horizontal 16:9 film frame, same shelf, light and finish as Image 4, camera slightly closer. The brown glove of the engineer from Image 1 pushes the closed burgundy booklet from Image 3 flat along the steel deck under the short chipped front support of the wooden pallet; half of the booklet is already under the wood and fills the gap exactly. The complete orange turret from Image 2 has just come level. His face at left, close to the shelf, one eye closed, checks the alignment like a carpenter. No added text.
```

### S04 · L · frame 107 · "Came in useful"
**Input:** 1 [concept-art-hero.png] · 2 [nailgun.png] · 3 [diplom.png] · 4 [bat.png], right half · 5 the finished `S04_F.png`

```text
One horizontal 16:9 film frame, same place and finish as Image 5, camera moved a little further around. The turret from Image 2 stands perfectly level on the top deck at right; the burgundy edge of the booklet from Image 3 sticks out from under its front support. The turret has turned its barrel toward the camera, slightly past it. The engineer from Image 1 stands at left, hands on hips, spiked bat from the RIGHT half of Image 4 on his backpack. A smug half-smile is freezing on his face: his eyes have just moved to where the barrel points, one eyebrow up. No added text.
```

---

<a id="s05"></a>
## S05 · Breach · 3.0 s

**Camera.** 30 mm, from behind the turret at the doors, slight shake. Turret large on the left, doors in the centre. Composition from [v0 s14.png].

- 0.0 — shadows behind the glass, a thud.
- 0.5 — the doors fly off, glass sprays, the horde pours in.
- 0.8–3.0 — a burst: Walkers drop, the Runner almost makes it and is cut down right at the lens.

### S05 · F · frame 0
**Input:** 1 [nailgun.png] · 2 [diplom.png] · 3 [concept-art-walker.png] · 4 [hall-doors.png], until it exists — [v0 S4.png] · composition: 5 [v0 s14.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. 30 mm shot over the turret toward the store entrance, layout like Image 5. LEFT foreground, large: the orange turret from Image 1 seen from behind and slightly right, on its pallet on a steel shelf top, burgundy edge of the booklet from Image 2 under the pallet, barrel aimed at the doors. Down a clear tiled aisle ten metres away, centred: the closed glass double doors like Image 4, blazing with daylight. Pressed against the glass are dark crowded silhouettes with cap shapes and wide shoulders of the walker in Image 3, palms flat on the panes, first cracks spreading. Long shadows of the crowd reach along the floor toward us. The interior is dim and still. No people, no added text.
```

### S05 · M · frame 14 · doors
**Input:** 1 [nailgun.png] · 2 [concept-art-walker.png] · 3 [concept-art-runner.png] · 4 the finished `S05_F.png`

```text
One horizontal 16:9 film frame, exact camera, turret and aisle of Image 4, half a second later. Both glass doors have just been ripped off their hinges and tumble inward, a burst of large flat glass shards glitters in the backlight. Through the opening the horde pours in: three red-cap red-apron walkers from Image 2 stumbling shoulder to shoulder, more behind them, and the yellow-haired runner with bib 13 from Image 3 squeezing through. Dust and sun rays. The turret from Image 1 fires its first burst: a small crisp yellow muzzle flash and thin straight nail streaks toward the door. Bloodless. No added text.
```

### S05 · L · frame 71 · at the lens
**Input:** 1 [nailgun.png] · 2 [concept-art-runner.png] · 3 [concept-art-walker.png] · 4 the finished `S05_F.png`

```text
One horizontal 16:9 film frame, same camera position and finish as Image 4. RIGHT foreground, very large: the runner from Image 2 is caught in mid-air by the last nails half a metre from the lens, body folding backward, arms flung out, mouth open in surprise, yellow shoes leaving the floor, bib 13 readable. LEFT foreground: the orange turret from Image 1, barrel turned to him, bright muzzle flash lighting his face. Behind them the broken entrance with bent frames, four walkers from Image 3 lying in a heap on the glass, and new silhouettes already stepping over them in the sun. Bloodless cartoon impact stars. No added text.
```

---

<a id="s06"></a>
## S06 · Bat · 6.0 s

**Camera.** A single take, 32 mm, low, circles the hero in an arc of about 120°. Grocery aisle, light from the hole in the roof.

- 0.0–1.6 — a Walker hobbles up, takes a full-swing hit, flies into a shelf.
- 1.8–3.8 — the Runner charges and leaps. Slow motion 0.25×: the claws pass over the ducking hero. The follow-up hit at full speed.
- 4.0–5.2 — third Walker: an overhead blow, squashed flat.
- 5.2–6.0 — the hero straightens up. Hears a rumble.

### S06 · F · frame 0
**Input:** 1 [concept-art-hero.png] · 2 [concept-art-walker.png] · 3 [bat.png], right half · 4 [hall-grocery.png] · composition: 5 [v0 s15.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. Low 32 mm shot in a grocery aisle of Image 4, layout like Image 5 but with a different enemy. LEFT: the engineer from Image 1, full body, knees bent in a fighting stance, both gloves on the black grip of the single spiked bat from the RIGHT half of Image 3, drawn back behind his right hip, jaw set. RIGHT, two steps away: one broad green walker in red cap and red apron from Image 2, lumbering at him with both heavy arms reaching, one bare foot dragging. Tall stocked shelves on both sides converge into the depth; far at the end of the aisle a tiny yellow-haired figure turns the corner. Daylight shaft from a broken skylight. No turret here, no added text.
```

### S06 · M · frame 65 · overhead
**Input:** 1 [concept-art-hero.png] · 2 [concept-art-runner.png] · 3 [bat.png], right half · 4 the finished `S06_F.png`

```text
One horizontal 16:9 film frame, same aisle, light and finish as Image 4, extreme slow-motion moment, low camera moved further around to the engineer's side. The slim runner with yellow hair and bib 13 from Image 2 flies HORIZONTALLY through the air across the upper half of the picture, right to left, body fully stretched, clawed hands sweeping just over the engineer's goggles. Below him the engineer from Image 1 is ducked deep, one knee nearly on the tiles, head low, wide eyes looking up at the passing shoes, the spiked bat from the RIGHT half of Image 3 pulled far back, ready to follow. A clear strip of light separates the two bodies. Floating dust, tins and paper scraps hang in the air. In the background the first walker lies in a collapsed shelf. No added text.
```

### S06 · M2 · frame 106 · top down
**Input:** 1 [concept-art-hero.png] · 2 [concept-art-walker.png], cap askew · 3 [bat.png], right half · 4 the finished `S06_F.png`

```text
One horizontal 16:9 film frame, same aisle and finish as Image 4, low camera looking up at the engineer. The engineer from Image 1 is on his toes, both arms bringing the spiked bat from the RIGHT half of Image 3 straight DOWN like a hammer; a thick pale curved swing trail follows it. It lands on the head of the walker with the skewed cap from Image 2, whose knees buckle and whose body squashes comically under a sharp yellow star-shaped impact. Far behind, the yellow-haired runner lies crumpled against a shelf. Bloodless. One bat, no added text.
```

### S06 · L · frame 143 · rumble
**Input:** 1 [concept-art-hero.png] · 2 [bat.png], right half · 3 [concept-art-walker.png] · 4 the finished `S06_F.png`

```text
One horizontal 16:9 film frame, same aisle, light and finish as Image 4. The engineer from Image 1 stands upright in the centre, three-quarter view, knees-up framing, breathing out, hair messy, the spiked bat from the RIGHT half of Image 2 hanging low in his right glove. The walker from Image 3 lies face down flat at his feet. The engineer's face has just turned toward the LEFT edge of the picture, eyes narrowing in worry: he hears something big. On the shelves behind him tins tremble with small double outlines, dust trickles from the ceiling. No other standing enemies, no added text.
```

---

<a id="s07"></a>
## S07 · Crowd and cart · 2.5 s

**Camera.** 28 mm, from behind the hero's back at the horde, then drops down to the cart. Composition from [v1 s18.png]: refrigerators on the left, orange shelving on the right.

- 0.0–1.0 — the whole horde fills the aisle.
- 1.0–2.0 — gas cylinders land along the sides of the cart, tape, BAM.
- 2.2 — valve, hiss, spark.

### S07 · F · frame 0
**Input:** 1 [concept-art-hero.png] · 2 [concept-art-walker.png] · 3 [concept-art-boss.png] · 4 [concept-art-heavy.png] · 5 [concept-art-electrician.png] · 6 [concept-art-runner.png] · 7 [v1 s18.png], location and composition · 8 [gas-cart.png], the plain cart and cylinders

```text
One horizontal 16:9 film frame. Use the store, wide 28 mm camera behind the hero, painted finish and light of Image 7. The engineer from Image 1 stands in the LEFT foreground with his back to us, spiked wooden bat low in his right hand, shoulders dropping. The far end of the long aisle is packed wall to wall with an advancing horde, about fifteen figures head to toe with clear faces: front row of red-apron walkers from Image 2 and two yellow-haired runners from Image 6; behind them the huge purple brute with a tyre on his shoulder from Image 4 and the white-haired electrician with a transformer pack from Image 5, small cyan sparks around him; towering a head above everyone in the centre, the undead director with a gold crown and giant red fist from Image 3. At the left edge beside the engineer, within reach: the plain shopping cart and a rack of red gas cylinders from Image 8. Glass refrigerators along the left wall, orange shelving at right. No added text.
```

### S07 · M · frame 36 · assembly
**Input:** 1 [concept-art-hero.png] · 2 [gas-cart.png] · 3 the finished `S07_F.png` · 4 [bat.png], right half

```text
One horizontal 16:9 film frame, same aisle, light and finish as Image 3; the camera has dropped to knee height beside the cart. The engineer from Image 1 crouches behind a shopping cart, working at frantic speed: one red gas cylinder from Image 2 is already strapped low along the near side of the frame, valve pointing backward, he is winding wide yellow tape around the second one, the roll stretched between his gloves, tape end in his teeth. A toothed wooden ram with nails is fixed to the front of the cart. The spiked bat from the RIGHT half of Image 4 is strapped to his backpack. His eyes look up over the basket at the horde, with the grin of a man with a terrible idea. Out of focus in the background the horde keeps coming. No added text.
```

### S07 · L · frame 59 · spark
**Input:** 1 [concept-art-hero.png] · 2 [gas-cart.png] · 3 [bat.png], right half · 4 the finished `S07_F.png` · composition: 5 [v1 s20.png]

```text
One horizontal 16:9 film frame, same aisle and finish as Image 4, low rear-left three-quarter view like Image 5. The finished gas cart from the RIGHT half of Image 2 points down the aisle at the horde: two red cylinders with yellow tape strapped low on both sides, valves toward us, toothed ram in front. The engineer from Image 1, spiked bat from the RIGHT half of Image 3 on his backpack, holds the red handle with one glove and slaps the near valve with the other; a white jet of gas hisses out and the first small orange spark catches it. One boot is already on the rear footboard. Manic grin, goggles still on his forehead. The horde fills the end of the aisle, closer now. No big flames yet, no added text.
```

---

<a id="s08"></a>
## S08 · Ram · 5.0 s

**Camera.** A single take, 24–28 mm, low, **behind and to the left of the cart**, as in [v1 s21.png]. After the jump it brakes together with the hero and sees the whole explosion in the depth.

- 0.0 — jumped on, fire behind.
- 0.6–2.4 — zombies hang on the front, the rest are scattered.
- 2.5 — jump to the side, slow motion 0.35×.
- 3.3 — hits the shelf, explosion.
- 3.6–5.0 — shelf dominoes, the hero rises against the fire, bat on the shoulder, a proud look up and to the right.

### S08 · F · frame 0
**Input:** 1 [concept-art-hero.png] · 2 [gas-cart.png], right half · 3 [bat.png], right half · 4 [concept-art-walker.png] · 5 [concept-art-heavy.png] · 6 [v1 s20.png], location and composition

```text
One horizontal 16:9 film frame. Use the store, low 28 mm rear-left camera and painted finish of Image 6. The engineer from Image 1 has just jumped with both boots onto the rear footboard of the gas cart from Image 2 and crouches behind the red handle, spiked bat from Image 3 on his backpack. The two taped red gas cylinders ignite at this instant: short bright orange jets shoot backward toward the camera, light spills on the tiles. The cart points into the depth at the horde ten metres ahead: a row of red-apron walkers from Image 4 facing us with raised arms, the purple brute from Image 5 among them. A tall yellow-framed shelf stands across the very end of the aisle. Refrigerators at left, orange shelving at right. No added text.
```

### S08 · M · frame 36 · passengers
**Input:** 1 [v1 s21.png], the main sample · 2 [concept-art-hero.png] · 3 [concept-art-walker.png] · 4 [gas-cart.png], right half · 5 [concept-art-runner.png] · 6 [concept-art-heavy.png]

```text
One horizontal 16:9 film frame. Keep the composition, low rear-left camera, store, motion blur and painted finish of Image 1. The engineer matches Image 2, the two walkers draped over the front of the basket match Image 3, both with round surprised eyes. Replace the red rocket pods with the two red GAS CYLINDERS from Image 4, strapped low on both sides with yellow tape, valves toward the camera, long roaring orange jets. Add more chaos in the background: the runner with bib 13 from Image 5 flies sideways into the refrigerator doors at left, the purple brute from Image 6 spins away into the orange shelving at right. The yellow-framed shelf across the aisle is straight ahead and growing. Bloodless, no added text.
```

### S08 · M2 · frame 82 · explosion
**Input:** 1 [concept-art-hero.png] · 2 [gas-cart.png], right half · 3 [concept-art-walker.png] · 4 the finished `S08_F.png` · 5 [bat.png], right half

```text
One horizontal 16:9 film frame, same aisle and finish as Image 4, camera low and slowing down. In the depth at centre the gas cart from Image 2 has just hit the base of the yellow-framed shelf: a huge stylized orange and yellow fireball with a white-hot core and crisp dark smoke edges bursts up to the ceiling, boxes, cart wheels and planks fly toward us, two silhouettes of walkers from Image 3 tumble through the air. The struck shelf tips AWAY from camera onto the next one. LEFT foreground, large: the engineer from Image 1, spiked bat from the RIGHT half of Image 5 on his backpack, rolls across the tiles on one shoulder, knees tucked, rim-lit in orange by the blast. Bloodless, no added text.
```

### S08 · L · frame 119 · hero
**Input:** 1 [concept-art-hero.png] · 2 [bat.png], right half · 3 the finished `S08_F.png` · 4 [concept-art-boss.png]

```text
One horizontal 16:9 film frame, same aisle and finish as Image 3, low heroic 28 mm angle. The engineer from Image 1 rises in the LEFT-centre foreground, one hand on his knee, almost upright, turned three-quarters to camera, soot on his cheek, smoking hair, pulling his goggles straight with one glove, tired crooked smile. The spiked bat from the RIGHT half of Image 2 is on his backpack. Behind him three tall shelves lie toppled one onto another like dominoes, burning in soft stylized flames; from under the last one sticks out the giant red spiked fist of the director from Image 4, his gold crown rolling on the tiles. Lone cart wheel in the foreground. Orange backlight, thick dark smoke spreading along the ceiling toward us. No standing enemies, no added text.
```

---

<a id="s09"></a>
## S09 · Logo · 2.0 s

**Camera.** Static, a slight push-in. Smoke covers the frame, the letters slam in, a spark runs along the edge. All letters are in place by 0.8 s, then we hold.

### S09 · F · frame 0
**Input:** 1 the finished `S08_L.png`

```text
One horizontal 16:9 film frame in the painted finish of Image 1. Thick dark stylized smoke with crisp edges fills the entire picture, warm orange fire glow from behind and below, drifting sparks. A darker calm area in the centre. No characters, no objects, no text.
```

### S09 · M · frame 16 · impact
**Input:** 1 the finished `S09_F.png` · 2 the logo frame from Unity

```text
One horizontal 16:9 film frame, same smoke and glow as Image 1. The large chunky 3D block letters of Image 2 slam into the centre: cream faces, burnt orange sides, dark outline. The word is exactly DEADSTOCK; the last letter K is still tilted a few degrees and settling. Shockwave pushes the smoke away around the word, sparks fly from the edges. No other text.
```

### S09 · L · frame 47 · DEADSTOCK
**Input:** 1 the finished `S09_M.png` · 2 the logo frame from Unity · 3 [bat.png], right half

```text
One horizontal 16:9 title frame, same look as Image 1. The word DEADSTOCK, spelled exactly like Image 2, stands level and centred across two thirds of the width in chunky cream block letters with burnt orange sides, thin glowing edge. The spiked bat from the RIGHT half of Image 3 leans against the final K. Smoke has parted into a clean dark background with a few embers. No other text.
```

If the letters start to swim, we take the logo straight from Unity and the smoke from the image.

---

<a id="s10"></a>
## S10 · Live game · 25.3 s

No images needed. A recording of real matches with the interface, without stylization: katana 4.2 s → cart 3.4 s → generator defence 5.2 s → PLAY AS ZOMBIE insert 1.6 s → possessing the Brute 5 s → the Director 6 s.

---

## What we took from the old shots

| Old shot | What happened to it |
|---|---|
| `v0 S1`, `S2`, `S3` | The passers-by, the storefront and the emotion are good. Merged into one shot, S01; the attack is now on screen |
| `v0 S4` | No more barricade. The view of the doors from inside works for S05 |
| `v0 s5`–`s7` | The first-person view is replaced by the S02 run-through. We keep the shelf design |
| `v0 s9`, `s10` | The table, the drawing and the hand poses — for S03 |
| `v0 s11 (2)`, `s12`, `s13` | Shelf, pocket and support — S04 in one shot |
| `v0 s14` | The S05 composition, with the whole horde instead of one Walker |
| `v0 s15`, `s16`, `s17`, `s17_` | S06 in one shot. The Runner flies instead of kneeling |
| `v0 s18`–`s20` | Empty hands and a rocket out of nowhere. Replaced by S07 |
| `v1 s18`, `s20` | Composition for S07 and the start of S08 |
| **`v1 s21`** | The key frame S08 · M, we swap the rockets for gas cylinders |
| `v1 s22` | The jump inside S08, a pose for Unity |

[concept-art-hero.png]: ../refs/concept-art-hero.png
[concept-art-walker.png]: ../refs/concept-art-walker.png
[concept-art-runner.png]: ../refs/concept-art-runner.png
[concept-art-heavy.png]: ../refs/concept-art-heavy.png
[concept-art-electrician.png]: ../refs/concept-art-electrician.png
[concept-art-boss.png]: ../refs/concept-art-boss.png
[shop.png]: ../refs/shop.png
[nail.png]: ../refs/nail.png
[nailgun.png]: ../refs/nailgun.png
[bat.png]: ../refs/bat.png
[hammer.png]: ../refs/hammer.png
[diplom.png]: ../refs/diplom.png
[civilians.png]: trailer-references.md#r09
[gas-cart.png]: trailer-references.md#r18
[hall-rack.png]: trailer-references.md#r06a
[hall-grocery.png]: trailer-references.md#r06c
[hall-doors.png]: trailer-references.md#r06e
[bench.png]: trailer-references.md#r07
[v0 S1.png]: <../shots/v0/v0 S1.png>
[v0 S3.png]: <../shots/v0/v0 S3.png>
[v0 S4.png]: <../shots/v0/v0 S4.png>
[v0 s5.png]: <../shots/v0/v0 s5.png>
[v0 s9.png]: <../shots/v0/v0 s9.png>
[v0 s11 (2).png]: <../shots/v0/v0 s11 (2).png>
[v0 s14.png]: <../shots/v0/v0 s14.png>
[v0 s15.png]: <../shots/v0/v0 s15.png>
[v1 s18.png]: <../shots/v0/v1 s18.png>
[v1 s20.png]: <../shots/v0/v1 s20.png>
[v1 s21.png]: <../shots/v0/v1 s21.png>
