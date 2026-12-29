# DEADSTOCK · референсы v05

[Сценарий](trailer.md) · [Раскадровка](trailer-storyboard.md) · [Промпты видео](trailer-vid-prompts.md) · [Сборка в Unity](trailer-unity.md)

Все листы лежат в `trailer/refs/`. Имя файла здесь = имя в строке «Вход» раскадровки.

## Готово

| Файл | Что это | Где нужен |
|---|---|---|
| [concept-art-hero.png](../refs/concept-art-hero.png) | Инженер, 4 вида + испуг и раздумье | S01–S04, S06–S08 |
| [concept-art-walker.png](../refs/concept-art-walker.png) | Ходок, кепка прямо и набок | S01, S05–S08 |
| [concept-art-runner.png](../refs/concept-art-runner.png) | Бегун №13 | S01, S05–S08 |
| [concept-art-heavy.png](../refs/concept-art-heavy.png) | Громила | S07, S08 |
| [concept-art-electrician.png](../refs/concept-art-electrician.png) | Проводник | S07 |
| [concept-art-boss.png](../refs/concept-art-boss.png) | Директор | S07, S08 |
| [shop.png](../refs/shop.png) | Улица и фасад | S01 |
| [nail.png](../refs/nail.png) | Ручной гвоздомёт | S02, S03 |
| [nailgun.png](../refs/nailgun.png) | Турель, снизу справа пустая тренога | S03–S05 |
| [bat.png](../refs/bat.png) | Слева гладкая бита, справа с гвоздями | S02–S04, S06–S08 |
| [hammer.png](../refs/hammer.png) | Доски с молотком | S02, S03 |
| [diplom.png](../refs/diplom.png) | Диплом | S04, S05 |
| [telega.png](../refs/telega.png) | Старая тележка с ракетами | Только для сборки `gas-cart.png` |
| [generator.png](../refs/generator.png) | Генератор | В истории нет, виден в геймплее S10 |

`hero.png` — прошлая версия инженера, в новых картинках не использовать.

<a id="todo"></a>
## Нужно сделать до картинок раскадровки

- [ ] `gas-cart.png` — [R18](#r18), самый важный: сейчас на листе ракеты, а не баллоны
- [ ] `civilians.png` — [R09](#r09)
- [ ] `hall-rack.png` — [R06A](#r06a)
- [ ] `hall-grocery.png` — [R06C](#r06c)
- [ ] `hall-doors.png` — [R06E](#r06e)
- [ ] `bench.png` — [R07](#r07)

Когда в Unity будет готов магазин, на место залов можно подставить чистые скрины оттуда: география совпадёт точнее.

## Персонажи

<a id="r09"></a>

### R09 · прохожие → `civilians.png`

Для S01. Вход: 1 — [v0 S1.png](<../shots/v0/v0 S1.png>), двое слева. 2 — [concept-art-hero.png](../refs/concept-art-hero.png), отделка и пропорции.

```text
One horizontal 16:9 character sheet on flat light grey, in the finish and proportions of Image 2. Extend the two shoppers from the left of Image 1 to full turnarounds. Adult man: short fair hair, cream short-collared shirt, thin red braces, brown trousers, dark shoes, a brown paper grocery bag. Adult woman: dark red-brown bob, lavender shirt, yellow scarf, navy trousers, light shoes, a small red shopping bag. For each: front, side and back view at one scale, soles aligned, plus one head study screaming in fright. No other characters, no lettering.
```

<a id="r01"></a>

### R01 · инженер

Локальный лист: [concept-art-hero.png](../refs/concept-art-hero.png). Для пересборки: [hero.png](../../TD-opus/Assets/_Game/Art/UI/Icons/hero.png), при наличии добавить нейтральные виды `Characters/Hero/hero`. Основной мастер стиля.

```text
Turn the supplied portrait into a production turnaround of this adult engineer for a premium stylized 3D action comedy. Keep the portrait's actual face, large expressive brown eyes, short jagged brown hair, raised round brass goggles with turquoise lenses, orange reflective vest over blue denim. Complete the body with brown work gloves, olive cargo trousers, dark knee pads and chunky work boots. An olive toolbox backpack carries a tan roll across the top and one small steel wrench on the wearer's right. Thick readable shapes, carved planar cheek planes, selective ink edges in occlusion, soft painted bounce, tiny edge wear on metal. Keep the original compact game proportions. On a wide simple-white sheet show the identical unarmed figure front, right profile, rear and front three-quarter, aligned at the feet, plus two head studies: startled and quietly calculating. Include one broad, easily accessible left breast pocket on the vest, with its opening clearly visible from the front. No diploma, weapon, captions, coloured icon square or scenery.
```

<a id="r02"></a>

### R02 · ходок

Локальный лист: [concept-art-walker.png](../refs/concept-art-walker.png). Для пересборки: [zombie_walking.png](../../TD-opus/Assets/_Game/Art/UI/Icons/zombie_walking.png) + **R01 · инженер** как образец материала. Кроп А — прямая кепка, Б — косая.

```text
Extend the store-clerk zombie in image 1 to a full-body turnaround. Borrow only the sculpt finish and line weight from image 2. Olive-green skin, yellow luminous eyes, broad square jaw with small triangular teeth, red paper cap with a white band, cream torn sleeves, red apron with a small blank badge, slate trousers, one dark shoe and a dragging bare left foot. Broad stooped shoulders and heavy reaching forearms. Show front, profile and back at one scale; add two matching head crops, cap level and cap skewed over the left brow. The second crop is a casting variation, same anatomy. Graphic comic menace, clean silhouettes, no exposed injuries, no human outfit transfer, no text.
```

<a id="r03"></a>

### R03 · бегун №13

Локальный лист: [concept-art-runner.png](../refs/concept-art-runner.png). Для пересборки: [zombie_runner.png](../../TD-opus/Assets/_Game/Art/UI/Icons/zombie_runner.png) + **R02 · ходок**.

```text
Use image 1 for the runner's identity and image 2 solely for the rendering finish. Design a much leaner, lower silhouette than the clerk. Mint-grey skin, upright yellow hair, red headband with two short tails, amber eyes, torn orange athletic top, white race bib marked “13” front and back, navy shorts, striped socks and acid-yellow running shoes. One landscape sheet with aligned front, side and rear views plus a compressed sprinter's launch pose. Keep both shoes visible and the bib square. Same sharply faceted anatomy as the game. No apron, cap, extra numbers or graphic background.
```

<a id="r22"></a>

### R22 · Директор

Image 1 — [игровой портрет](../../TD-opus/Assets/_Game/Art/UI/Icons/zombie_boss.png). Image 2 — **R02 · ходок** ([concept-art-walker.png](../refs/concept-art-walker.png)) для материала и масштаба.

```text
Extend the exact character from Image 1 to a single 16:9 turnaround. A towering broad undead store director with a torn dark plum suit, cream shirt, gold tie, shop badge and a small gold crown. Match the red eyes, moustache and square face. His RIGHT forearm is red and oversized with pale bone-like spikes and an anvil-like fist; his left sleeve and gold cuff remain intact. Keep the asymmetry in every view. Front, right profile, rear and three-quarter at the same photographed scale, aligned soles, each view separated for cropping. Image 2 supplies only the angular sculpt and shadow treatment. Neutral grey studio, matte facets, no environmental effects, weapon, lettering, injuries in close-up or borrowed costume elements.
```

<a id="r23"></a>

### R23 · громила

Image 1 — [игровой портрет](../../TD-opus/Assets/_Game/Art/UI/Icons/zombie_tank.png). Image 2 — **R02 · ходок** ([concept-art-walker.png](../refs/concept-art-walker.png)) для материала и масштаба.

```text
Extend the exact character from Image 1 to a single 16:9 turnaround. A wide stocky lilac zombie with deep purple cropped hair, red eyes, a heavy square jaw and two jutting pale tusks. Preserve the torn yellow reflective vest, a black tyre over his left shoulder, a chain at the waist, slate work trousers, thick brown gloves and steel-toe boots. Keep his low heavy stance and broad silhouette. Front, right profile, rear and three-quarter at the same photographed scale, aligned soles, each view separated for cropping. Image 2 supplies only the angular sculpt and shadow treatment. Neutral grey studio, matte facets, no environmental effects, weapon, lettering, injuries in close-up or borrowed costume elements.
```

<a id="r24"></a>

### R24 · проводник

Image 1 — [игровой портрет](../../TD-opus/Assets/_Game/Art/UI/Icons/zombie_special.png). Image 2 — **R02 · ходок** ([concept-art-walker.png](../refs/concept-art-walker.png)) для материала и масштаба.

```text
Extend the exact character from Image 1 to a single 16:9 turnaround. A wiry cyan-skinned zombie electrician with white hair pointing straight up, turquoise circular goggles, blue work suit with narrow yellow bands, orange-red gloves and a small glowing split in the chest. A square transformer sits on his back with two capped insulators, a copper coil and red and yellow cables joining the head. Show that pack clearly from behind; keep the glow local. Front, right profile, rear and three-quarter at the same photographed scale, aligned soles, each view separated for cropping. Image 2 supplies only the angular sculpt and shadow treatment. Neutral grey studio, matte facets, no environmental effects, weapon, lettering, injuries in close-up or borrowed costume elements.
```

## Фасад и зоны магазина

<a id="r05"></a>

### R05 · улица и фасад

Локальный лист: [shop.png](../refs/shop.png). Для пересборки: **R01 · инженер** как стиль; при наличии добавить вид `Environment/retro/Facade`, `Building_a`.

```text
Build one empty sunny street corner in the reference's stylized 3D world. Stage a shop at screen right with a deep mustard canopy, chrome twin glass swing doors, cream tile, orange and avocado horizontal bands. A bold crossed two hammers and shopping basket pictogram hangs above the doors. Include a narrow shaded alley at screen left, a clear sidewalk between it and the shop, and a low curb in the foreground. Bright blue late-morning sky, hard warm sunlight from upper left, cool short shadows. Establish the storefront from the opposite curb at a slight three-quarter angle, with the alley mouth and entrance both visible. No people, text, branding, wreckage or apocalypse dressing.
```

<a id="r06a"></a>

### R06A · стена инструментов → `hall-rack.png`

Для S02. Вход: 1 — [v1 s18.png](<../shots/v0/v1 s18.png>) (стиль зала). 2 — [nail.png](../refs/nail.png). 3 — [hammer.png](../refs/hammer.png). 4 — [bat.png](../refs/bat.png), левая половина.

```text
One horizontal 16:9 location plate, same store, painted finish and light as Image 1. Straight side view of a long burnt-orange tool wall running across the whole picture, parallel to the camera, eye height, horizontal rails and vertical uprights. Pegboard above, two deep shelves with colourful boxes and tins below, floor visible. Three hero props with wide empty space around each, left to right: the orange handheld nailer from Image 2 on a shelf at hip height; the strapped planks with hammer from Image 3 in an open tray at hip height; one smooth wooden bat from the LEFT half of Image 4 hanging upright on a hook. Between them only ordinary small tools. Cream wall with orange and olive stripes above, tiled floor in front with room to run. No people, no lettering.
```

<a id="r06c"></a>

### R06C · продуктовый ряд → `hall-grocery.png`

Для S04 и S06. Вход: 1 — [v0 s15.png](<../shots/v0/v0 s15.png>) (стеллажи и свет). 2 — [v1 s18.png](<../shots/v0/v1 s18.png>) (стены и потолок).

```text
One horizontal 16:9 empty location plate combining the grey steel shelving and skylight shaft of Image 1 with the cream, orange and olive walls and dark beamed ceiling of Image 2. Low 28 mm view down a grocery aisle three metres wide, tall stocked shelves on both sides converging into the depth, olive toe-kicks, bold blocks of colourful cartons and tins, tiled floor all the way to a cross aisle at the end. In the near right corner a lower three-tier gondola, chest high, with an EMPTY open top deck. A broken skylight throws one hard daylight shaft onto the middle of the aisle. No people, weapons, carts, or lettering.
```

<a id="r06e"></a>

### R06E · двери изнутри → `hall-doors.png`

Для S05. Вход: 1 — [shop.png](../refs/shop.png). 2 — [v0 S4.png](<../shots/v0/v0 S4.png>). 3 — [v1 s18.png](<../shots/v0/v1 s18.png>).

```text
One horizontal 16:9 empty location plate: the entrance of the shop in Image 1 seen from INSIDE, from ten metres back, 30 mm lens, eye height. In the centre the closed steel-framed glass double doors like Image 2, with shop windows on both sides, bright sunny street behind the glass, long light patches on the tiled floor. The interior matches Image 3: cream walls with orange and olive stripes, dark beamed ceiling, cool lamps. A long orange tool wall along the RIGHT side, a clear straight path to the doors. No door bar, no people, no lettering.
```

<a id="r07"></a>

### R07 · верстак → `bench.png`

Для S02 и S03. Вход: 1 — [v0 s9.png](<../shots/v0/v0 s9.png>). 2 — [v1 s18.png](<../shots/v0/v1 s18.png>). 3 — [nailgun.png](../refs/nailgun.png), только для чертежа.

```text
One horizontal 16:9 location plate in the store of Image 2: a freestanding heavy workbench with a thick wooden top like Image 1 and four burnt-orange steel legs, seen three-quarter from the front, whole object visible with clear floor around it. On the top at left a flat blue drawing with a simple white outline of the tripod turret from Image 3, a small vice at the far corner, a jar of nails. The near half of the top is empty. Grocery shelves recede behind it. No turret, no people, no lettering.
```

<a id="r06d"></a>

### R06D · длинный ряд с холодильниками

Для S07 и S08. Готово: используем [v1 s18.png](<../shots/v0/v1 s18.png>), [v1 s20.png](<../shots/v0/v1 s20.png>) и [v1 s21.png](<../shots/v0/v1 s21.png>). Холодильники слева, оранжевые стеллажи справа, в конце поперёк стоит полка с жёлтой рамой.

## Инструменты и реквизит

<a id="r12"></a>

### R12 · ручной гвоздомёт

Image 1 — [nail.png](../refs/nail.png), существующий ручной инструмент. Это основной дизайн корпуса для будущей башни.

```text
Keep exactly the handheld nailer in Image 1: angular orange rectangular housing, cream tape mark crossing a broad yellow front collar, black pistol grip and short single slotted steel nose. Render one 16:9 two-angle prop sheet on flat neutral grey, side profile on the left and front three-quarter on the right, same scale and direction. Preserve the silhouette and place of the collar and short nose in both views. No tripod, wooden platform, tool case, branding, flash or other tool.
```

<a id="r15"></a>

### R15 · башня «Гвоздемёт»

Image 1 — **R12 · ручной гвоздомёт** ([nail.png](../refs/nail.png)). Image 2 — [nailgun.png](../refs/nailgun.png) только для треноги, поддона и сколотой опоры.

```text
Turn the specific orange handheld nailer of Image 1 into one mounted turret. Keep its orange motor housing, taped yellow front collar and short silver slotted nose recognisably unchanged. Replace the removable pistol grip with a black swivel above the three splayed metal legs and pale slatted wooden pallet from Image 2. The tripod feet are bolted to the pallet. Give the PALLET exactly one visibly chipped, short underside support at the front-right corner; keep the metal legs intact. Four quadrants on matte grey: full mounted turret in profile upper left, full turret in front three-quarter upper right, full turret and chipped underside lower left, empty tripod and same pallet lower right. No second barrel, loose nailer in the full views, extra hardware, caption or motion.
```

<a id="r11"></a>

### R11 · бита до и после

Локальный лист: [bat.png](../refs/bat.png). Для пересборки: 1. [Обычная бита](../../TD-opus/Assets/_Game/Art/UI/Icons/item_bat.png). 2. [Игровая бита с шипами](../../TD-opus/Assets/_Game/Art/UI/Icons/weapon_spiked_bat.png).

```text
Create one horizontal 16:9 before-and-after weapon sheet on neutral grey. Two equal halves, identical scale, camera and angle, handles low left and barrels high right within each half. LEFT: the plain pale wooden bat of image 1 with black grip and one narrow red stripe. RIGHT: repeat the exact same wood grain, pommel, grip and stripe, adding only the iron collar and short irregular silver nail spikes of image 2. Keep the rounded wood tip visible. Faceted hard surfaces, strong simple shadows. One complete object per half, generous cropping room, no labels, hands or border.
```

<a id="r13"></a>

### R13 · молоток и доски

Локальный лист: [hammer.png](../refs/hammer.png). Для пересборки: **R15 · башня «Гвоздемёт»** + [ui_hammer.png](../../TD-opus/Assets/_Game/Art/UI/Icons/ui_hammer.png).

```text
Separate four short pale boards matching the pallet slats in image 1. Bundle them with one wide canvas loop. Tuck a single dark steel hammer with a brown handle and a red collar through the loop, drawing only on the hammer silhouette in image 2. Show the bundled pickup and one isolated profile of that same hammer for the later insert. Preserve the end grain and one dark knot on the top plank. No wrench, nails, machinery, labels or hands.
```

<a id="r08"></a>

### R08 · диплом

Локальный лист: [diplom.png](../refs/diplom.png). Для пересборки: **R01 · инженер** для масштаба и отделки.

```text
Design a single small rigid burgundy engineering diploma booklet sized to tuck inside the left breast pocket of the reference character. Soft rubbed corners, thin gilt perimeter, a tiny embossed gear enclosing a drafting compass, two clear blank baselines for later gold type. Show the closed cover square-on, a low edge view revealing its thickness, and a three-quarter view with the lower right corner slightly worn. Keep the cover blank except for the emblem and rule. Neutral studio ground, no figure or writing.
```

<a id="r10"></a>

### R10 · генератор

Локальный лист: [generator.png](../refs/generator.png). Для пересборки: [ui_generator.png](../../TD-opus/Assets/_Game/Art/UI/Icons/ui_generator.png) + **R01 · инженер**; при наличии добавить `Defenses/generator`.

```text
Resolve the exact machine in image 1 into a production prop matching the finish of image 2. A squat teal industrial generator on a dark yellow-edged skid, steel turbine with copper bands, short upright exhaust, orange cable, small control desk and a seated cool cyan fuse in its circular well. Keep the cyan point luminous but contained. Front three-quarter, rear three-quarter and elevated gameplay views, all at one scale. No wheels, gun barrel, hologram, interface, legible type or people.
```

<a id="r17"></a>

### R17 · тележка до и после

Локальный лист: [telega.png](../refs/telega.png). Для пересборки: 1. [Игровая тележка](../../TD-opus/Assets/_Game/Art/UI/Icons/skill_rocket_cart.png). 2. **R01 · инженер** для стиля.

```text
One 16:9 horizontal comparison sheet. Two full side views at exactly the same scale facing right, handle at left. LEFT: ordinary metal supermarket cart with red push handle, open wire basket, four small casters and a clearly visible wide rear lower frame crossbar behind the basket, large enough for two boots. RIGHT: the same cart with the twin red fantasy pods, yellow rings and small toothed front scoop from image 1. Keep the rear footboard and handle identical and entirely unobstructed. The pods sit outboard with stylized exhaust directed away from the standing rider. Use image 2 for the chunky game finish only. Empty baskets, no fire, no characters, no lettering, clear gap between halves, neutral grey background.
```

<a id="r18"></a>

### R18 · газовая тележка → `gas-cart.png`

Для S07 и S08. Вход: 1 — [telega.png](../refs/telega.png). 2 — [v1 s21.png](<../shots/v0/v1 s21.png>), посадка героя и подножка.

```text
One horizontal 16:9 prop sheet on flat neutral grey, stylized 3D game art with clean ink outlines. LEFT half: the plain cart from the left half of Image 1, and beside it a waist-high open wire rack holding three identical red gas cylinders with rounded shoulders, brass valves and small steel handwheels. RIGHT half: the same cart converted by hand. Two of those red gas cylinders lie horizontally, low, one along each side of the lower frame at wheel height, strapped with wide yellow tape, brass valves pointing BACKWARD past the handle end. At the front a rough ram of two short planks with a row of steel nails. The red handle and the flat rear footboard of Image 2 stay free for a standing rider. Show the converted cart twice: side view facing right, and rear-left three-quarter view as in Image 2. No rocket pods, fins, fire, people or lettering.
```
