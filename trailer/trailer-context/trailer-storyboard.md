# DEADSTOCK · раскадровка v05

[Сценарий](trailer.md) · [Референсы](trailer-references.md) · [Промпты видео](trailer-vid-prompts.md) · [Сборка в Unity](trailer-unity.md)

**24 кадра/с.** Один кадр = одна склейка = один проход ref2vid. На каждый кадр нужны **3 картинки: F** (первая), **M** (середина), **L** (последняя). Там, где в одном плане два важных события, есть ещё **M2**, по желанию.

| Кадр | В ролике | Длина | Кадров | F | M | M2 | L |
|---|---|---:|---:|---|---|---|---|
| [S01](#s01) улица | 0,0–3,75 | 3,75 с | 90 | 0 | 44 · 1,8 с | | 89 |
| [S02](#s02) стеллаж | 3,75–6,75 | 3,0 с | 72 | 0 | 43 · 1,8 с | | 71 |
| [S03](#s03) верстак | 6,75–9,95 | 3,2 с | 77 | 0 | 20 · 0,8 с | 48 · 2,0 с | 76 |
| [S04](#s04) диплом | 9,95–14,45 | 4,5 с | 108 | 0 | 46 · 1,9 с | 62 · 2,6 с | 107 |
| [S05](#s05) прорыв | 14,45–17,45 | 3,0 с | 72 | 0 | 14 · 0,6 с | | 71 |
| [S06](#s06) бита | 17,45–23,95 | 6,5 с | 156 | 0 | 65 · 2,7 с | 106 · 4,4 с | 155 |
| [S07](#s07) толпа и таран | 23,95–31,45 | 7,5 с | 180 | 0 | 36 · 1,5 с | 96 · 4,0 с и 142 · 5,9 с | 179 |
| [S09](#s09) логотип | 31,45–33,75 | 2,3 с | 55 | 0 | 16 · 0,7 с | | 54 |
| [S10](#s10) игра | 33,75–59,1 | 25,3 с | 608 | — | — | | — |

> **Правки v7–v11.** Кадры S01, S03, S05, S07, S09 пересняты, картинки к ним делай по новым `frames/`. Файлы `S08*` теперь — вставка PLAY AS ZOMBIE внутри S10, её не стилизуем. Старые S07 и S08 — один кадр S07 без склейки. Описания и промпты ниже написаны под первую версию: при расхождении верны кадры из `trailer/3d-footage/frames/`, грузи их последними. Раздел «S08» описывает вторую половину S07: его F больше не нужен, M — кадр 96 (`S07_M2`), M2 — кадр 142 (`S07_M3`), L — кадр 179.

Номер — кадр внутри монтажного куска, счёт с нуля. Время в описании тоже от начала куска.

## Как делать картинки

1. **Порядок.** Сначала недостающие листы из [референсов](trailer-references.md#todo). Затем F, а из него M и L.
2. **Вход.** Номера `Image 1, 2, 3…` в промпте — это порядок загрузки из строки «Вход».
3. **Кадр из Unity.** Когда футаж снят, возьми из него тот же кадр (`trailer/3d-footage/frames/S01_F.png`) и загрузи **последним**. В конец промпта добавь:

```text
The LAST image is the 3D blockout of this exact frame. Copy its camera, crop, poses and object positions precisely; take character design, materials and finish from the other images. Add facial expression as described.
```

4. **Чистовик только по кадру из Unity.** Без него картинка годится как эскиз: позы разойдутся с футажом, и видео поплывёт.
5. **Сохраняй** в `trailer/shots/v2/` как `S01_F.png`, `S01_M.png`, `S01_L.png`.
6. **Не то лицо или вещь?** Оставь на входе только нужный лист и готовую картинку, попроси исправить одну деталь.

Старые картинки из `trailer/shots/v0/` подключаются как образец композиции. Сами персонажи берутся с новых листов `concept-art-*`.

---

<a id="s01"></a>
## S01 · Улица · 3,5 с

**Камера.** 32 мм, на уровне груди, едет назад перед героем, в конце уходит вправо и открывает двери. Слева переулок, справа фасад.

- 0,0 — герой идёт на камеру, за плечами двое с пакетами. Слева из глубины улицы уже бежит №13, за женщиной ковыляет ходок.
- 0,5 — бегун сшибает мужчину, пакет летит. Ходок хватает женщину.
- 0,9 — герой оборачивается, отскакивает.
- 1,4 — смотрит на нас, палец вверх, над головой вспыхивает лампочка: «Эврика!»
- 2,0 — второй ходок замечает его.
- 2,4 — срывается к дверям.

### S01 · F · кадр 0
**Вход:** 1 [concept-art-hero.png] · 2 [shop.png] · 3 [concept-art-runner.png] · 4 [civilians.png], пока нет — [v0 S1.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading and warm bounce light. Chest-height 32 mm view down a sunny sidewalk. The engineer from Image 1 walks briskly straight toward camera, slightly right of centre, framed from the knees up, relaxed half-smile, empty gloves, backpack on. The storefront of Image 2 runs along the RIGHT side in perspective: yellow awning, crossed-hammers-and-basket sign, glass double doors near the right edge. Four metres behind him, over his left shoulder, the two shoppers from Image 4 stroll with their bags: a man in a cream shirt with a paper bag, a woman in lavender with a red bag. At far left, down the street, the yellow-haired runner with bib 13 from Image 3 is already sprinting toward the shoppers, small but clearly readable; right behind the woman a walker in a red cap and red apron stumbles closer. Nobody has noticed them. Hard morning sun from upper left, blue sky. No text besides the bib number.
```

### S01 · M · кадр 34 · «Эврика!»
Инженер оборачивается и офигевает, Смотрит на нас: "Эврика!" над головой появляется лампочка хорошей идеи. Ходок уже поворачивает голову к нему.
**Вход:** 1 [concept-art-hero.png] · 2 [concept-art-runner.png] · 3 [concept-art-walker.png] · 4 [civilians.png] · 5 готовая `S01_F.png`

```text
One horizontal 16:9 film frame, the same street, light, lens and finish as Image 5, 1.4 seconds later. EUREKA moment. The engineer from Image 1 fills the right half from the thighs up, facing camera and looking straight at us: one arm shot straight up with the index finger pointing, the other arm flung out to the side, eyebrows raised, eyes wide and sparkling, mouth open in a delighted shout as if he has just had a brilliant idea. He is inspired, not scared. Directly above his hair floats one big glowing cartoon light bulb, warm yellow, with a graphic star burst and a few paper-white spark shards around it; its light warms his hair and shoulders. Behind him at left, in comic contrast, the attack goes on: the runner with bib 13 from Image 2 sits on the cream-shirt man of Image 4 on the ground, oranges roll out of the torn paper bag; a walker in red cap and red apron from Image 3 grabs the woman in lavender from the front, her red bag flies up; at far left a second identical walker has already turned his glowing yellow eyes to the engineer and reaches out. Clear gap between the engineer and the group. Bloodless. No text besides the bib number, no speech bubble.
```

### S01 · L · кадр 83 · к дверям
**Вход:** 1 [concept-art-hero.png] · 2 [shop.png] · 3 [concept-art-walker.png] · 4 готовая `S01_F.png` · композиция: 5 [v0 S3.png]

```text
One horizontal 16:9 film frame, same street, light and finish as Image 4. The camera has swung right to the shop entrance of Image 2, loosely composed like Image 5. The engineer from Image 1 is running into the store, seen from behind, backpack and bedroll clear, one boot in the air, both orange-framed glass doors just shoved open inward by his arms. Through the open doors: a bright store interior with long aisles, ceiling lamps and an orange tool wall on the left. At the left edge only the green outstretched hand of the walker from Image 3 reaches into the frame, too late. No added text.
```

---

<a id="s02"></a>
## S02 · Стеллаж · 3,0 с

**Камера.** 28 мм, сбоку, едет слева направо вровень с героем. Стеллаж за ним.

- 0,0 — герой влетает слева, со стороны дверей.
- 0,6 / 1,2 / 1,8 — гвоздомёт, доски с молотком, бита исчезают с полок и копятся в руках.
- 2,5 — юзом тормозит, поворачивает к верстаку.

### S02 · F · кадр 0
**Вход:** 1 [concept-art-hero.png] · 2 [hall-rack.png], пока нет — [v0 s5.png] · 3 [nail.png] · 4 [hammer.png] · 5 [bat.png], левая половина

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. Side-on 28 mm tracking shot inside a retro DIY store, waist height. A long orange tool wall like Image 2 runs across the whole background, parallel to the picture. The engineer from Image 1 bursts in at the LEFT third, sprinting to the right, full body visible, hands empty and already reaching for the shelf, panicked eyes on the tools. Ahead of him along the wall, left to right and well spaced: the orange handheld nailer from Image 3, the strapped bundle of planks with a hammer from Image 4, the smooth wooden bat with black grip from the LEFT half of Image 5 hanging upright. Sunlit glass doors still swinging at the far left edge. Tile floor, cream wall with orange and olive stripes above, cool ceiling lights. No signs or added text.
```

### S02 · M · кадр 43 · бита
**Вход:** 1 [concept-art-hero.png] · 2 [nail.png] · 3 [hammer.png] · 4 [bat.png], левая половина · 5 готовая `S02_F.png`

```text
One horizontal 16:9 film frame, same tool wall, side camera and finish as Image 5, further along the wall. The engineer from Image 1 is mid-stride in the centre, running right. Clamped under his RIGHT arm against the vest: the orange nailer from Image 2 and the strapped planks with hammer from Image 3. His LEFT glove closes around the black grip of the single smooth wooden bat from the LEFT half of Image 4, ripping it off its hook; the empty hook swings. Two empty places on the wall behind him show where the other tools were. A few screws and a tin tumble from the shelf. Teeth clenched, focused eyes. Background slightly streaked by speed, the engineer sharp. No added text.
```

### S02 · L · кадр 71 · юз
**Вход:** 1 [concept-art-hero.png] · 2 [nail.png] · 3 [hammer.png] · 4 [bat.png], левая половина · 5 [bench.png], пока нет — [v0 s9.png] · 6 готовая `S02_F.png`

```text
One horizontal 16:9 film frame, same store and finish as Image 6. The engineer from Image 1 skids to a stop on the tiles, leaning back on his heels, dust puffs under his boots, body in the centre-left. He hugs the whole loot: orange nailer from Image 2, strapped planks with hammer from Image 3, one smooth wooden bat from the LEFT half of Image 4 sticking up over his shoulder. At the right edge the near corner of a sturdy wooden workbench like the one in Image 5 enters the frame with a blue drawing on it. His eyes have just landed on it, eyebrows up: an idea. Orange tool wall ends behind him, grocery rows beyond. No added text.
```

---

<a id="s03"></a>
## S03 · Верстак · 2,5 с

**Камера.** 40 мм, через стол на героя, медленный наезд снизу вверх.

- 0,3 / 0,7 — два удара молотка, искры, турель собрана.
- 1,3 — БАМ по бите, вылезли гвозди.
- 1,8 — поднимает биту на плечо.

### S03 · F · кадр 0
**Вход:** 1 [concept-art-hero.png] · 2 [nailgun.png], пустая тренога справа внизу · 3 [nail.png] · 4 [hammer.png] · 5 [bat.png], левая половина · 6 [bench.png], пока нет — [v0 s9.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. 40 mm view ACROSS a thick wooden workbench, camera just above the tabletop, facing the engineer from Image 1 who stands behind it, waist up, tongue between his teeth in concentration, claw hammer from Image 4 raised high in his right glove. On the table in front of him, left of centre: the empty black tripod on its wooden pallet from the LOWER-RIGHT quadrant of Image 2, the orange nailer from Image 3 resting on top of it, held by his left glove. The smooth wooden bat from the LEFT half of Image 5 lies at right, waiting. Blue drawing with a white turret outline under the pallet, loose nails. Behind him grocery shelves and cool ceiling lights, softly out of focus. No added text.
```

### S03 · M · кадр 31 · БАМ
**Вход:** 1 [concept-art-hero.png] · 2 [nailgun.png], вид сверху справа · 3 [hammer.png] · 4 [bat.png], обе половины · 5 готовая `S03_F.png`

```text
One horizontal 16:9 film frame, exact camera, bench, background and finish of Image 5, 1.3 seconds later. At left on the table stands the finished turret from the UPPER-RIGHT quadrant of Image 2: orange body, yellow drum, black tripod, wooden pallet. The engineer from Image 1 smashes the hammer from Image 3 onto a bat lying across the bench in front of him: a sharp star-shaped yellow impact flash, orange sparks, and the iron collar with crooked nails of the RIGHT half of Image 4 has just popped out around its head. One bat only. His eyes squint, teeth bared, hair jolted, tabletop objects hop a centimetre. No added text.
```

### S03 · L · кадр 59 · ухмылка
**Вход:** 1 [concept-art-hero.png] · 2 [nailgun.png], вид сверху справа · 3 [bat.png], правая половина · 4 готовая `S03_F.png`

```text
One horizontal 16:9 film frame, same bench, background and finish as Image 4, camera a little closer and higher. The engineer from Image 1, chest up in the centre-right, rests the spiked bat from the RIGHT half of Image 3 on his right shoulder, one glove on the black grip, nail collar clearly visible beside his head. Proud crooked grin, one eyebrow raised, looking at his work. The finished orange turret from the UPPER-RIGHT quadrant of Image 2 stands at left on the table. Hammer lies on the wood, thin smoke rises. No second bat, no added text.
```

---

<a id="s04"></a>
## S04 · Диплом · 4,5 с

**Камера.** 45 мм, чуть ниже верхней полки, медленный полукруг. Герой слева, полка справа. Композиция из [v0 s11 (2).png].

- 0,0 — турель опускается на полку.
- 0,7 — крен, качается.
- 1,3 — герой хлопает по карманам.
- 1,9 — корочка в руке, видна надпись «ДИПЛОМ».
- 2,6 — подсунул, турель выровнялась.
- 3,2 — руки в боки. «Yeah, Useful!». Ствол поворачивается к дверям, то есть к камере.

### S04 · F · кадр 0
**Вход:** 1 [concept-art-hero.png] · 2 [nailgun.png], вид сверху справа · 3 [bat.png], правая половина · 4 [hall-grocery.png], пока нет — [v0 s11 (2).png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. 45 mm medium shot in the store of Image 4, camera at chest height just below the top deck of a grey steel gondola that enters from the RIGHT. Its open top deck is at the engineer's chest level, stocked shelves below it. The engineer from Image 1 stands at left, waist up, carefully lowering the complete turret from the UPPER-RIGHT quadrant of Image 2 with both gloves on its wooden pallet; the pallet is a finger above the deck. The spiked bat from the RIGHT half of Image 3 is strapped to his backpack. Careful, slightly proud expression. The pallet's near front support is visibly chipped and shorter. A shaft of daylight from a broken skylight behind. No added text.
```

### S04 · M · кадр 46 · корочка
**Вход:** 1 [concept-art-hero.png] · 2 [diplom.png] · 3 [nailgun.png] · 4 готовая `S04_F.png`

```text
One horizontal 16:9 film frame, same place, camera and finish as Image 4, 1.9 seconds later. On the shelf at right the turret from Image 3 leans badly to one side, its short chipped support hanging above a dark gap. The engineer from Image 1 steadies it with one glove without looking. With the other glove he holds up the small burgundy booklet from Image 2, just pulled from his chest pocket, cover facing the camera in the centre of the picture and sharp. On the cover above the gear emblem, clean gold capitals in Cyrillic read exactly "ДИПЛОМ". He stares at it with one raised eyebrow, a thought forming. No other text.
```

### S04 · M2 · кадр 62 · под опору
**Вход:** 1 [concept-art-hero.png] · 2 [nailgun.png] · 3 [diplom.png] · 4 готовая `S04_F.png`

```text
One horizontal 16:9 film frame, same shelf, light and finish as Image 4, camera slightly closer. The brown glove of the engineer from Image 1 pushes the closed burgundy booklet from Image 3 flat along the steel deck under the short chipped front support of the wooden pallet; half of the booklet is already under the wood and fills the gap exactly. The complete orange turret from Image 2 has just come level. His face at left, close to the shelf, one eye closed, checks the alignment like a carpenter. No added text.
```

### S04 · L · кадр 107 · «Пригодился»
**Вход:** 1 [concept-art-hero.png] · 2 [nailgun.png] · 3 [diplom.png] · 4 [bat.png], правая половина · 5 готовая `S04_F.png`

```text
One horizontal 16:9 film frame, same place and finish as Image 5, camera moved a little further around. The turret from Image 2 stands perfectly level on the top deck at right; the burgundy edge of the booklet from Image 3 sticks out from under its front support. The turret has turned its barrel toward the camera, slightly past it. The engineer from Image 1 stands at left, hands on hips, spiked bat from the RIGHT half of Image 4 on his backpack. A smug half-smile is freezing on his face: his eyes have just moved to where the barrel points, one eyebrow up. No added text.
```

---

<a id="s05"></a>
## S05 · Прорыв · 3,0 с

**Камера.** 30 мм, из-за турели на двери, лёгкая тряска. Турель слева крупно, двери в центре. Композиция из [v0 s14.png].

- 0,0 — тени за стеклом, удар.
- 0,5 — створки слетают, стекло брызжет, орда лезет.
- 0,8–3,0 — очередь: ходоки падают, бегун почти добежал и срезан у самого объектива.

### S05 · F · кадр 0
**Вход:** 1 [nailgun.png] · 2 [diplom.png] · 3 [concept-art-walker.png] · 4 [hall-doors.png], пока нет — [v0 S4.png] · композиция: 5 [v0 s14.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. 30 mm shot over the turret toward the store entrance, layout like Image 5. LEFT foreground, large: the orange turret from Image 1 seen from behind and slightly right, on its pallet on a steel shelf top, burgundy edge of the booklet from Image 2 under the pallet, barrel aimed at the doors. Down a clear tiled aisle ten metres away, centred: the closed glass double doors like Image 4, blazing with daylight. Pressed against the glass are dark crowded silhouettes with cap shapes and wide shoulders of the walker in Image 3, palms flat on the panes, first cracks spreading. Long shadows of the crowd reach along the floor toward us. The interior is dim and still. No people, no added text.
```

### S05 · M · кадр 14 · двери
**Вход:** 1 [nailgun.png] · 2 [concept-art-walker.png] · 3 [concept-art-runner.png] · 4 готовая `S05_F.png`

```text
One horizontal 16:9 film frame, exact camera, turret and aisle of Image 4, half a second later. Both glass doors have just been ripped off their hinges and tumble inward, a burst of large flat glass shards glitters in the backlight. Through the opening the horde pours in: three red-cap red-apron walkers from Image 2 stumbling shoulder to shoulder, more behind them, and the yellow-haired runner with bib 13 from Image 3 squeezing through. Dust and sun rays. The turret from Image 1 fires its first burst: a small crisp yellow muzzle flash and thin straight nail streaks toward the door. Bloodless. No added text.
```

### S05 · L · кадр 71 · у объектива
**Вход:** 1 [nailgun.png] · 2 [concept-art-runner.png] · 3 [concept-art-walker.png] · 4 готовая `S05_F.png`

```text
One horizontal 16:9 film frame, same camera position and finish as Image 4. RIGHT foreground, very large: the runner from Image 2 is caught in mid-air by the last nails half a metre from the lens, body folding backward, arms flung out, mouth open in surprise, yellow shoes leaving the floor, bib 13 readable. LEFT foreground: the orange turret from Image 1, barrel turned to him, bright muzzle flash lighting his face. Behind them the broken entrance with bent frames, four walkers from Image 3 lying in a heap on the glass, and new silhouettes already stepping over them in the sun. Bloodless cartoon impact stars. No added text.
```

---

<a id="s06"></a>
## S06 · Бита · 6,0 с

**Камера.** Один план, 32 мм, низко, обходит героя по дуге примерно на 120°. Продуктовый ряд, свет из пролома в крыше.

- 0,0–1,6 — ходок ковыляет, получает с разворота, улетает в полку.
- 1,8–3,8 — бегун несётся и прыгает. Замедление 0,25×: когти проходят над пригнувшимся героем. Удар вслед на полной скорости.
- 4,0–5,2 — третий ходок: удар сверху, сплющило.
- 5,2–6,0 — герой выпрямляется. Слышит гул.

### S06 · F · кадр 0
**Вход:** 1 [concept-art-hero.png] · 2 [concept-art-walker.png] · 3 [bat.png], правая половина · 4 [hall-grocery.png] · композиция: 5 [v0 s15.png]

```text
One horizontal 16:9 film frame, painterly stylized 3D game art with clean dark ink outlines, faceted shading. Low 32 mm shot in a grocery aisle of Image 4, layout like Image 5 but with a different enemy. LEFT: the engineer from Image 1, full body, knees bent in a fighting stance, both gloves on the black grip of the single spiked bat from the RIGHT half of Image 3, drawn back behind his right hip, jaw set. RIGHT, two steps away: one broad green walker in red cap and red apron from Image 2, lumbering at him with both heavy arms reaching, one bare foot dragging. Tall stocked shelves on both sides converge into the depth; far at the end of the aisle a tiny yellow-haired figure turns the corner. Daylight shaft from a broken skylight. No turret here, no added text.
```

### S06 · M · кадр 65 · над головой
**Вход:** 1 [concept-art-hero.png] · 2 [concept-art-runner.png] · 3 [bat.png], правая половина · 4 готовая `S06_F.png`

```text
One horizontal 16:9 film frame, same aisle, light and finish as Image 4, extreme slow-motion moment, low camera moved further around to the engineer's side. The slim runner with yellow hair and bib 13 from Image 2 flies HORIZONTALLY through the air across the upper half of the picture, right to left, body fully stretched, clawed hands sweeping just over the engineer's goggles. Below him the engineer from Image 1 is ducked deep, one knee nearly on the tiles, head low, wide eyes looking up at the passing shoes, the spiked bat from the RIGHT half of Image 3 pulled far back, ready to follow. A clear strip of light separates the two bodies. Floating dust, tins and paper scraps hang in the air. In the background the first walker lies in a collapsed shelf. No added text.
```

### S06 · M2 · кадр 106 · сверху вниз
**Вход:** 1 [concept-art-hero.png] · 2 [concept-art-walker.png], кепка набок · 3 [bat.png], правая половина · 4 готовая `S06_F.png`

```text
One horizontal 16:9 film frame, same aisle and finish as Image 4, low camera looking up at the engineer. The engineer from Image 1 is on his toes, both arms bringing the spiked bat from the RIGHT half of Image 3 straight DOWN like a hammer; a thick pale curved swing trail follows it. It lands on the head of the walker with the skewed cap from Image 2, whose knees buckle and whose body squashes comically under a sharp yellow star-shaped impact. Far behind, the yellow-haired runner lies crumpled against a shelf. Bloodless. One bat, no added text.
```

### S06 · L · кадр 143 · гул
**Вход:** 1 [concept-art-hero.png] · 2 [bat.png], правая половина · 3 [concept-art-walker.png] · 4 готовая `S06_F.png`

```text
One horizontal 16:9 film frame, same aisle, light and finish as Image 4. The engineer from Image 1 stands upright in the centre, three-quarter view, knees-up framing, breathing out, hair messy, the spiked bat from the RIGHT half of Image 2 hanging low in his right glove. The walker from Image 3 lies face down flat at his feet. The engineer's face has just turned toward the LEFT edge of the picture, eyes narrowing in worry: he hears something big. On the shelves behind him tins tremble with small double outlines, dust trickles from the ceiling. No other standing enemies, no added text.
```

---

<a id="s07"></a>
## S07 · Толпа и тележка · 2,5 с

**Камера.** 28 мм, из-за спины героя на орду, затем опускается к тележке. Композиция из [v1 s18.png]: холодильники слева, оранжевый стеллаж справа.

- 0,0–1,0 — вся орда заполняет ряд.
- 1,0–2,0 — баллоны ложатся по бокам тележки, лента, БАМ.
- 2,2 — вентиль, шипение, искра.

### S07 · F · кадр 0
**Вход:** 1 [concept-art-hero.png] · 2 [concept-art-walker.png] · 3 [concept-art-boss.png] · 4 [concept-art-heavy.png] · 5 [concept-art-electrician.png] · 6 [concept-art-runner.png] · 7 [v1 s18.png], место и композиция · 8 [gas-cart.png], обычная тележка и баллоны

```text
One horizontal 16:9 film frame. Use the store, wide 28 mm camera behind the hero, painted finish and light of Image 7. The engineer from Image 1 stands in the LEFT foreground with his back to us, spiked wooden bat low in his right hand, shoulders dropping. The far end of the long aisle is packed wall to wall with an advancing horde, about fifteen figures head to toe with clear faces: front row of red-apron walkers from Image 2 and two yellow-haired runners from Image 6; behind them the huge purple brute with a tyre on his shoulder from Image 4 and the white-haired electrician with a transformer pack from Image 5, small cyan sparks around him; towering a head above everyone in the centre, the undead director with a gold crown and giant red fist from Image 3. At the left edge beside the engineer, within reach: the plain shopping cart and a rack of red gas cylinders from Image 8. Glass refrigerators along the left wall, orange shelving at right. No added text.
```

### S07 · M · кадр 36 · сборка
**Вход:** 1 [concept-art-hero.png] · 2 [gas-cart.png] · 3 готовая `S07_F.png` · 4 [bat.png], правая половина

```text
One horizontal 16:9 film frame, same aisle, light and finish as Image 3; the camera has dropped to knee height beside the cart. The engineer from Image 1 crouches behind a shopping cart, working at frantic speed: one red gas cylinder from Image 2 is already strapped low along the near side of the frame, valve pointing backward, he is winding wide yellow tape around the second one, the roll stretched between his gloves, tape end in his teeth. A toothed wooden ram with nails is fixed to the front of the cart. The spiked bat from the RIGHT half of Image 4 is strapped to his backpack. His eyes look up over the basket at the horde, with the grin of a man with a terrible idea. Out of focus in the background the horde keeps coming. No added text.
```

### S07 · L · кадр 59 · искра
**Вход:** 1 [concept-art-hero.png] · 2 [gas-cart.png] · 3 [bat.png], правая половина · 4 готовая `S07_F.png` · композиция: 5 [v1 s20.png]

```text
One horizontal 16:9 film frame, same aisle and finish as Image 4, low rear-left three-quarter view like Image 5. The finished gas cart from the RIGHT half of Image 2 points down the aisle at the horde: two red cylinders with yellow tape strapped low on both sides, valves toward us, toothed ram in front. The engineer from Image 1, spiked bat from the RIGHT half of Image 3 on his backpack, holds the red handle with one glove and slaps the near valve with the other; a white jet of gas hisses out and the first small orange spark catches it. One boot is already on the rear footboard. Manic grin, goggles still on his forehead. The horde fills the end of the aisle, closer now. No big flames yet, no added text.
```

---

<a id="s08"></a>
## S08 · Таран · 5,0 с

**Камера.** Один план, 24–28 мм, низко, **сзади слева от тележки**, как в [v1 s21.png]. После прыжка тормозит вместе с героем и видит взрыв целиком в глубине.

- 0,0 — запрыгнул, огонь сзади.
- 0,6–2,4 — зомби виснут на передке, остальных разбрасывает.
- 2,5 — прыжок вбок, замедление 0,35×.
- 3,3 — удар в стеллаж, взрыв.
- 3,6–5,0 — домино из полок, герой поднимается на фоне огня, бита на плече, гордый взгляд вправо вверх.

### S08 · F · кадр 0
**Вход:** 1 [concept-art-hero.png] · 2 [gas-cart.png], правая половина · 3 [bat.png], правая половина · 4 [concept-art-walker.png] · 5 [concept-art-heavy.png] · 6 [v1 s20.png], место и композиция

```text
One horizontal 16:9 film frame. Use the store, low 28 mm rear-left camera and painted finish of Image 6. The engineer from Image 1 has just jumped with both boots onto the rear footboard of the gas cart from Image 2 and crouches behind the red handle, spiked bat from Image 3 on his backpack. The two taped red gas cylinders ignite at this instant: short bright orange jets shoot backward toward the camera, light spills on the tiles. The cart points into the depth at the horde ten metres ahead: a row of red-apron walkers from Image 4 facing us with raised arms, the purple brute from Image 5 among them. A tall yellow-framed shelf stands across the very end of the aisle. Refrigerators at left, orange shelving at right. No added text.
```

### S08 · M · кадр 36 · пассажиры
**Вход:** 1 [v1 s21.png], главный образец · 2 [concept-art-hero.png] · 3 [concept-art-walker.png] · 4 [gas-cart.png], правая половина · 5 [concept-art-runner.png] · 6 [concept-art-heavy.png]

```text
One horizontal 16:9 film frame. Keep the composition, low rear-left camera, store, motion blur and painted finish of Image 1. The engineer matches Image 2, the two walkers draped over the front of the basket match Image 3, both with round surprised eyes. Replace the red rocket pods with the two red GAS CYLINDERS from Image 4, strapped low on both sides with yellow tape, valves toward the camera, long roaring orange jets. Add more chaos in the background: the runner with bib 13 from Image 5 flies sideways into the refrigerator doors at left, the purple brute from Image 6 spins away into the orange shelving at right. The yellow-framed shelf across the aisle is straight ahead and growing. Bloodless, no added text.
```

### S08 · M2 · кадр 82 · взрыв
**Вход:** 1 [concept-art-hero.png] · 2 [gas-cart.png], правая половина · 3 [concept-art-walker.png] · 4 готовая `S08_F.png` · 5 [bat.png], правая половина

```text
One horizontal 16:9 film frame, same aisle and finish as Image 4, camera low and slowing down. In the depth at centre the gas cart from Image 2 has just hit the base of the yellow-framed shelf: a huge stylized orange and yellow fireball with a white-hot core and crisp dark smoke edges bursts up to the ceiling, boxes, cart wheels and planks fly toward us, two silhouettes of walkers from Image 3 tumble through the air. The struck shelf tips AWAY from camera onto the next one. LEFT foreground, large: the engineer from Image 1, spiked bat from the RIGHT half of Image 5 on his backpack, rolls across the tiles on one shoulder, knees tucked, rim-lit in orange by the blast. Bloodless, no added text.
```

### S08 · L · кадр 119 · герой
**Вход:** 1 [concept-art-hero.png] · 2 [bat.png], правая половина · 3 готовая `S08_F.png` · 4 [concept-art-boss.png]

```text
One horizontal 16:9 film frame, same aisle and finish as Image 3, low heroic 28 mm angle. The engineer from Image 1 rises in the LEFT-centre foreground, one hand on his knee, almost upright, turned three-quarters to camera, soot on his cheek, smoking hair, pulling his goggles straight with one glove, tired crooked smile. The spiked bat from the RIGHT half of Image 2 is on his backpack. Behind him three tall shelves lie toppled one onto another like dominoes, burning in soft stylized flames; from under the last one sticks out the giant red spiked fist of the director from Image 4, his gold crown rolling on the tiles. Lone cart wheel in the foreground. Orange backlight, thick dark smoke spreading along the ceiling toward us. No standing enemies, no added text.
```

---

<a id="s09"></a>
## S09 · Логотип · 2,0 с

**Камера.** Статика, лёгкий наезд. Дым закрывает кадр, буквы вбиваются, искра бежит по кромке. Все буквы на месте к 0,8 с, дальше держим.

### S09 · F · кадр 0
**Вход:** 1 готовая `S08_L.png`

```text
One horizontal 16:9 film frame in the painted finish of Image 1. Thick dark stylized smoke with crisp edges fills the entire picture, warm orange fire glow from behind and below, drifting sparks. A darker calm area in the centre. No characters, no objects, no text.
```

### S09 · M · кадр 16 · удар
**Вход:** 1 готовая `S09_F.png` · 2 кадр логотипа из Unity

```text
One horizontal 16:9 film frame, same smoke and glow as Image 1. The large chunky 3D block letters of Image 2 slam into the centre: cream faces, burnt orange sides, dark outline. The word is exactly DEADSTOCK; the last letter K is still tilted a few degrees and settling. Shockwave pushes the smoke away around the word, sparks fly from the edges. No other text.
```

### S09 · L · кадр 47 · DEADSTOCK
**Вход:** 1 готовая `S09_M.png` · 2 кадр логотипа из Unity · 3 [bat.png], правая половина

```text
One horizontal 16:9 title frame, same look as Image 1. The word DEADSTOCK, spelled exactly like Image 2, stands level and centred across two thirds of the width in chunky cream block letters with burnt orange sides, thin glowing edge. The spiked bat from the RIGHT half of Image 3 leans against the final K. Smoke has parted into a clean dark background with a few embers. No other text.
```

Если буквы поплыли, берём логотип прямо из Unity, а дым из картинки.

---

<a id="s10"></a>
## S10 · Живая игра · 25,3 с

Картинки не нужны. Запись настоящих матчей с интерфейсом, без стилизации: катана 4,2 с → тележка 3,4 с → оборона генератора 5,2 с → вставка PLAY AS ZOMBIE 1,6 с → вселение в Громилу 5 с → Директор 6 с.

---

## Что взяли из старых кадров

| Старый кадр | Что с ним |
|---|---|
| `v0 S1`, `S2`, `S3` | Прохожие, фасад и эмоция хороши. Собраны в один план S01, нападение теперь в кадре |
| `v0 S4` | Баррикады больше нет. Вид на двери изнутри годится для S05 |
| `v0 s5`–`s7` | Вид из глаз заменён проходом S02. Оформление полки сохраняем |
| `v0 s9`, `s10` | Стол, чертёж и позы рук — для S03 |
| `v0 s11 (2)`, `s12`, `s13` | Полка, карман и опора — S04 одним планом |
| `v0 s14` | Композиция S05, вместо одного ходока вся орда |
| `v0 s15`, `s16`, `s17`, `s17_` | S06 одним планом. Бегун летит, а не стоит на колене |
| `v0 s18`–`s20` | Пустые руки и ракета из ниоткуда. Заменены на S07 |
| `v1 s18`, `s20` | Композиция S07 и старта S08 |
| **`v1 s21`** | Главный кадр S08 · M, меняем ракеты на баллоны |
| `v1 s22` | Прыжок внутри S08, поза для Unity |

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
