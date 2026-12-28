# DEATHSTOCK · референсы v03

[Сценарий](trailer.md) · [Раскадровка](trailer-storyboard.md) · [H3](trailer-vid.md)

**16:9.** Готовые файлы из `trailer/refs/` отмечены ссылками. Директор, громила и проводник — резерв, в текущих сценах их нет. Улица берёт исходный фасад. Новый зал задаёт материалы и расположение зон; его производные показывают те же ряды с других точек.

**Что с чем связано:** ручной гвоздомёт → башня → её рисунок на верстаке. **R06 · общий зал** → фронтальная полка, зона обороны, холодильники, прямой проход. **R07 · выставочный верстак** получает общий зал и полку. Для старой башни переносим только основание, иначе теряется узнаваемость ручного инструмента. Не прикладывать `Низкополигональный магазинный проход.png` для геометрии нового зала: в нём одна доминирующая стойка и нет свободного стола.


## Персонажи

<a id="r01"></a>

### R01 · инженер

Локальный лист: [hero.png](../trailer/refs/hero.png). Для пересборки: [hero.png](../TD-opus/Assets/_Game/Art/UI/Icons/hero.png), при наличии добавить нейтральные виды `Characters/Hero/hero`. Основной мастер стиля.

```text
Turn the supplied game portrait into a production turnaround of this same adult engineer for a premium stylized 3D action comedy. Keep the portrait's actual face, large expressive brown eyes, short jagged brown hair, raised round brass goggles with turquoise lenses, small red neck scarf and orange reflective vest over blue denim. Complete the body with brown work gloves, olive cargo trousers, dark knee pads and chunky work boots. An olive toolbox backpack carries a tan roll across the top and one small steel wrench on the wearer's right. Thick readable shapes, carved planar cheek planes, selective ink edges in occlusion, soft painted bounce, tiny edge wear on metal. Keep the original compact game proportions. On a wide warm-grey sheet show the identical unarmed figure front, right profile, rear and front three-quarter, aligned at the feet, plus two head studies: startled and quietly calculating. Include one broad, easily accessible left breast pocket on the vest, with its opening clearly visible from the front. No diploma, weapon, captions, coloured icon square or scenery.
```

<a id="r02"></a>

### R02 · ходок

Локальный лист: [walker.png](../trailer/refs/walker.png). Для пересборки: [zombie_walking.png](../TD-opus/Assets/_Game/Art/UI/Icons/zombie_walking.png) + **R01 · инженер** как образец материала. Кроп А — прямая кепка, Б — косая.

```text
Extend the store-clerk zombie in image 1 to a full-body turnaround. Borrow only the sculpt finish and line weight from image 2. Olive-green skin, yellow luminous eyes, broad square jaw with small triangular teeth, red paper cap with a white band, cream torn sleeves, red apron with a small blank badge, slate trousers, one dark shoe and a dragging bare left foot. Broad stooped shoulders and heavy reaching forearms. Show front, profile and back at one scale; add two matching head crops, cap level and cap skewed over the left brow. The second crop is a casting variation, same anatomy. Graphic comic menace, clean silhouettes, no exposed injuries, no human outfit transfer, no text.
```

<a id="r03"></a>

### R03 · бегун №13

Локальный лист: [runner.png](../trailer/refs/runner.png). Для пересборки: [zombie_runner.png](../TD-opus/Assets/_Game/Art/UI/Icons/zombie_runner.png) + **R02 · ходок**.

```text
Use image 1 for the runner's identity and image 2 solely for the rendering finish. Design a much leaner, lower silhouette than the clerk. Mint-grey skin, upright yellow hair, red headband with two short tails, amber eyes, torn orange athletic top, white race bib marked “13” front and back, navy shorts, striped socks and acid-yellow running shoes. One landscape sheet with aligned front, side and rear views plus a compressed sprinter's launch pose. Keep both shoes visible and the bib square. Same sharply faceted anatomy as the game. No apron, cap, extra numbers or graphic background.
```

<a id="r22"></a>

### R22 · Директор

Image 1 — [игровой портрет](../TD-opus/Assets/_Game/Art/UI/Icons/zombie_boss.png). Image 2 — **R02 · ходок** ([walker.png](../trailer/refs/walker.png)) для материала и масштаба.

```text
Extend the exact character from Image 1 to a single 16:9 turnaround. A towering broad undead store director with a torn dark plum suit, cream shirt, gold tie, shop badge and a small gold crown. Match the red eyes, moustache and square face. His RIGHT forearm is red and oversized with pale bone-like spikes and an anvil-like fist; his left sleeve and gold cuff remain intact. Keep the asymmetry in every view. Front, right profile, rear and three-quarter at the same photographed scale, aligned soles, each view separated for cropping. Image 2 supplies only the angular sculpt and shadow treatment. Neutral grey studio, matte facets, no environmental effects, weapon, lettering, injuries in close-up or borrowed costume elements.
```

<a id="r23"></a>

### R23 · громила

Image 1 — [игровой портрет](../TD-opus/Assets/_Game/Art/UI/Icons/zombie_tank.png). Image 2 — **R02 · ходок** ([walker.png](../trailer/refs/walker.png)) для материала и масштаба.

```text
Extend the exact character from Image 1 to a single 16:9 turnaround. A wide stocky lilac zombie with deep purple cropped hair, red eyes, a heavy square jaw and two jutting pale tusks. Preserve the torn yellow reflective vest, a black tyre over his left shoulder, a chain at the waist, slate work trousers, thick brown gloves and steel-toe boots. Keep his low heavy stance and broad silhouette. Front, right profile, rear and three-quarter at the same photographed scale, aligned soles, each view separated for cropping. Image 2 supplies only the angular sculpt and shadow treatment. Neutral grey studio, matte facets, no environmental effects, weapon, lettering, injuries in close-up or borrowed costume elements.
```

баг, вот что получаю от llm прежде чем она сделает картинку - "На первом изображении вижу коронованного зомби-директора в бордовом костюме с огромной красной рукой. Но в описании указан другой персонаж — сиреневый зомби в жёлтом жилете с шиной на плече."

Какого персонажа использовать для нового turnaround: директора с первого изображения или сиреневого рабочего из описания?

<a id="r24"></a>

### R24 · проводник

Image 1 — [игровой портрет](../TD-opus/Assets/_Game/Art/UI/Icons/zombie_special.png). Image 2 — **R02 · ходок** ([walker.png](../trailer/refs/walker.png)) для материала и масштаба.

```text
Extend the exact character from Image 1 to a single 16:9 turnaround. A wiry cyan-skinned zombie electrician with white hair pointing straight up, turquoise circular goggles, blue work suit with narrow yellow bands, orange-red gloves and a small glowing split in the chest. A square transformer sits on his back with two capped insulators, a copper coil and red and yellow cables joining the head. Show that pack clearly from behind; keep the glow local. Front, right profile, rear and three-quarter at the same photographed scale, aligned soles, each view separated for cropping. Image 2 supplies only the angular sculpt and shadow treatment. Neutral grey studio, matte facets, no environmental effects, weapon, lettering, injuries in close-up or borrowed costume elements.
```

## Фасад и зоны магазина

<a id="r05"></a>

### R05 · улица и фасад

Локальный лист: [shop.png](../trailer/refs/shop.png). Для пересборки: **R01 · инженер** как стиль; при наличии добавить вид `Environment/retro/Facade`, `Building_a`.

```text
Build one empty sunny street corner in the reference's stylized 3D world. Stage a shop at screen right with a deep mustard canopy, chrome twin glass swing doors, cream tile, orange and avocado horizontal bands. A bold crossed two hammers and shopping basket pictogram hangs above the doors. Include a narrow shaded alley at screen left, a clear sidewalk between it and the shop, and a low curb in the foreground. Bright blue late-morning sky, hard warm sunlight from upper left, cool short shadows. Establish the storefront from the opposite curb at a slight three-quarter angle, with the alley mouth and entrance both visible. No people, text, branding, wreckage or apocalypse dressing.
```

<a id="r06"></a>

### R06 · общий зал

Image 1 — фасад [shop.png](../trailer/refs/shop.png). Image 2 — **скрин существующего Retro-зала из игры**, если доступен. Важнее его полки, материалы и ритм проходов, чем композиция исходной пробы.

```text
One horizontal 16:9 interior location plate for the supermarket behind Image 1. If attached, use Image 2 for the actual angular game meshes, spacing, shelf silhouettes and colour blocks, not its camera. Wide 24 mm lens, standing eye height 1.6 m, inside the entrance looking diagonally across a full supermarket hall. Show the floor all the way back to the cool grey service door; at least four distinct rows visible with gaps between their ends. A broad cross aisle in the foreground connects multiple narrow parallel aisles. Left of centre: orange hardware display with pale price strips. Beyond its right end: an open cross aisle and stocked grocery rows. Deep left: two adjacent upright glass-door refrigerators. Deep right: a crosswise grocery display and a grey service doorway. Cream wall tiles with burnt orange and olive stripes, dark exposed ceiling, cool rectangular fixtures, one daylight shaft in the deep third. Low-poly matte surfaces with bold colour blocks and readable hard edges; chipped paint only in a few large shapes. Keep the whole floor navigable. No faces, weapons, carts, dominant foreground shelf, tiny closet, generic warehouse, cutaway or top-down view. Outside illumination remains sunny; inside has cooler shadows.
```

<a id="r06a"></a>

### R06A · фронтальная полка инструментов

Image 1 — **R06 · общий зал**. Image 2 — **R11 · бита до и после**. Image 3 — **R12 · ручной гвоздомёт**. Image 4 — **R13 · молоток и доски**.

```text
Move inside Image 1. One landscape retail location plate straight-on to the orange hardware rack, camera perpendicular to its front, eye height, straight horizontal rails and vertical uprights. Frame three columns with space to crop in. Left: one pale smooth wooden bat with a black grip and a red stripe, from the LEFT half of Image 2, standing upright in an open U cradle with its lower grip reachable. Centre: one hand-scale orange handheld nailer with yellow front collar and black pistol grip from Image 3, sitting visibly on a shallow shelf with the grip hanging clear over the edge and its metal nose pointing right. Lower right: four pale boards held by a beige loop and one dark claw hammer from Image 4 resting fully inside an open tray. Another stocked row and open floor at the far edges. Keep the same columns and shelf rails even as the camera later moves sideways. No hands, floating tools, wire-mesh cage, tool substitution or duplicate objects.
```

<a id="r06b"></a>

### R06B · генератор и оборона

Image 1 — **R06 · общий зал**. Image 2 — **R10 · генератор**. Здесь площадка для S11, S13 и S14.

```text
One wide 16:9 plate in the inner cross aisle of Image 1, looking diagonally along a stocked grocery gondola from its near left corner. The teal generator with cyan fuse from Image 2 sits on the floor in a recess well to the left. Separate it by a walking gap from a low three-tier steel gondola whose open TOP surface at chest height is empty. Below it show two distinctly lower shelves with blue and cream cartons. Leave clear space immediately over its top surface all the way to the grey service door at deep right. Show both the generator alcove and the opening into a perpendicular aisle beyond the gondola. Same floor tiles, stripes and fluorescent ceiling as Image 1. No tools for sale in this grocery section, separate work table, turret, cart or people.
```

<a id="r06c"></a>

### R06C · ряд холодильников

Image 1 — **R06 · общий зал**.

```text
One 16:9 ground-level plate of the refrigerated aisle of the same store. Look diagonally across two adjoining tall glass-door refrigerators with dark blue frames and cool tube lighting on the left wall. Opposite them, a waist-high grocery island of green cartons and a worn olive base. A perpendicular opening at far right joins the main floor; another side passage on the left leads back toward the generator, out of view. Make two full adult silhouettes fit side by side between the refrigerators and the low island, with the floor and ceiling visible. Cold pools of light, hard readable low-poly edges and the same cream, orange and olive wall bands. No generator, hardware pegboard, exterior glass entrance, cart or characters.
```

<a id="r06d"></a>

### R06D · прямой проход и ниша тележки

Image 1 — **R06 · общий зал**.

```text
One wide horizontal location plate looking from the START of a long grocery aisle in Image 1 towards the far end. The near left wall steps back into a short blind recess behind a square olive-faced endcap, wide enough to conceal a single cart parked parallel to the aisle. At the far end, a yellow price strip identifies the first of three freestanding transverse grocery racks, spaced closely enough to topple into one another. Immediately before rack one, leave a clearly visible exit gap branching to the rider’s LEFT. Above the first two racks a cold rectangular fluorescent light marks the end of the run. Leave a straight clear tile path from the recess past a right-side entry for the horde and up to rack one. Use chunky colourful food boxes, grey uprights and olive toe-kicks from Image 1. Show the lane depth and left exit in the same frame. No actors, cart, floor target, damage, blast, garage equipment or rooftop cutaway.
```

<a id="r07"></a>

### R07 · выставочный верстак в магазине

Image 1 — **R06 · общий зал**. Image 2 — **R06A · фронтальная полка инструментов**. Image 3 — **R15 · башня «Гвоздемёт»** для рисунка на бумаге.

```text
One 16:9 wide three-quarter establishing shot of an actual freestanding WORK TABLE on the sales floor of Image 1. The workbench is the main foreground object: entire thick pale rectangular wooden tabletop, four dark steel legs, a yellow corner guard and clear floor visible beneath. A customer can walk around it on both sides. Camera 24 mm, 1.6 m above the floor, slightly downward, from the open cross aisle. Table occupies roughly the lower middle third, not the entire frame. On the tabletop itself put exactly two display tools at rear left: a compact yellow screwdriver and one open-ended spanner. Flat blue paper pinned at rear right shows a simple white outline of the orange one-barrel tripod turret from Image 3; do not insert a real turret. Leave the near half of the table clear. At left midground identify the orange three-column sales rack of Image 2. Beyond the table show three separate rows of stocked grocery shelves receding into the deep right background, plus the same cream tiles, olive strip and ceiling lights. Preserve big polygon planes and hard low-poly game colour shapes. A full-height view of a table in a real supermarket. No room partition, garage pegboard, wall-mounted shelf in place of the table, missing legs, people or close-up.
```

## Инструменты и реквизит

<a id="r12"></a>

### R12 · ручной гвоздомёт

Image 1 — [nail.png](../trailer/refs/nail.png), существующий ручной инструмент. Это основной дизайн корпуса для будущей башни.

```text
Keep exactly the handheld nailer in Image 1: angular orange rectangular housing, cream tape mark crossing a broad yellow front collar, black pistol grip and short single slotted steel nose. Render one 16:9 two-angle prop sheet on flat neutral grey, side profile on the left and front three-quarter on the right, same scale and direction. Preserve the silhouette and place of the collar and short nose in both views. No tripod, wooden platform, tool case, branding, flash or other tool.
```

<a id="r15"></a>

### R15 · башня «Гвоздемёт»

Image 1 — **R12 · ручной гвоздомёт** ([nail.png](../trailer/refs/nail.png)). Image 2 — [nailgun.png](../trailer/refs/nailgun.png) только для треноги, поддона и сколотой опоры.

```text
Turn the specific orange handheld nailer of Image 1 into one mounted turret. Keep its orange motor housing, taped yellow front collar and short silver slotted nose recognisably unchanged. Replace the removable pistol grip with a black swivel above the three splayed metal legs and pale slatted wooden pallet from Image 2. The tripod feet are bolted to the pallet. Give the PALLET exactly one visibly chipped, short underside support at the front-right corner; keep the metal legs intact. Four quadrants on matte grey: full mounted turret in profile upper left, full turret in front three-quarter upper right, full turret and chipped underside lower left, empty tripod and same pallet lower right. No second barrel, loose nailer in the full views, extra hardware, caption or motion.
```

<a id="r11"></a>

### R11 · бита до и после

Локальный лист: [bat.png](../trailer/refs/bat.png). Для пересборки: 1. [Обычная бита](../TD-opus/Assets/_Game/Art/UI/Icons/item_bat.png). 2. [Игровая бита с шипами](../TD-opus/Assets/_Game/Art/UI/Icons/weapon_spiked_bat.png).

```text
Create one horizontal 16:9 before-and-after weapon sheet on neutral grey. Two equal halves, identical scale, camera and angle, handles low left and barrels high right within each half. LEFT: the plain pale wooden bat of image 1 with black grip and one narrow red stripe. RIGHT: repeat the exact same wood grain, pommel, grip and stripe, adding only the iron collar and short irregular silver nail spikes of image 2. Keep the rounded wood tip visible. Faceted hard surfaces, strong simple shadows. One complete object per half, generous cropping room, no labels, hands or border.
```

<a id="r13"></a>

### R13 · молоток и доски

Локальный лист: [hammer.png](../trailer/refs/hammer.png). Для пересборки: **R15 · башня «Гвоздемёт»** + [ui_hammer.png](../TD-opus/Assets/_Game/Art/UI/Icons/ui_hammer.png).

```text
Separate four short pale boards matching the pallet slats in image 1. Bundle them with one wide canvas loop. Tuck a single dark steel hammer with a brown handle and a red collar through the loop, drawing only on the hammer silhouette in image 2. Show the bundled pickup and one isolated profile of that same hammer for the later insert. Preserve the end grain and one dark knot on the top plank. No wrench, nails, machinery, labels or hands.
```

<a id="r08"></a>

### R08 · диплом

Локальный лист: [diplom.png](../trailer/refs/diplom.png). Для пересборки: **R01 · инженер** для масштаба и отделки.

```text
Design a single small rigid burgundy engineering diploma booklet sized to tuck inside the left breast pocket of the reference character. Soft rubbed corners, thin gilt perimeter, a tiny embossed gear enclosing a drafting compass, two clear blank baselines for later gold type. Show the closed cover square-on, a low edge view revealing its thickness, and a three-quarter view with the lower right corner slightly worn. Keep the cover blank except for the emblem and rule. Neutral studio ground, no figure or writing.
```

<a id="r10"></a>

### R10 · генератор

Локальный лист: [generator.png](../trailer/refs/generator.png). Для пересборки: [ui_generator.png](../TD-opus/Assets/_Game/Art/UI/Icons/ui_generator.png) + **R01 · инженер**; при наличии добавить `Defenses/generator`.

```text
Resolve the exact machine in image 1 into a production prop matching the finish of image 2. A squat teal industrial generator on a dark yellow-edged skid, steel turbine with copper bands, short upright exhaust, orange cable, small control desk and a seated cool cyan fuse in its circular well. Keep the cyan point luminous but contained. Front three-quarter, rear three-quarter and elevated gameplay views, all at one scale. No wheels, gun barrel, hologram, interface, legible type or people.
```

<a id="r17"></a>

### R17 · тележка до и после

Локальный лист: [telega.png](../trailer/refs/telega.png). Для пересборки: 1. [Игровая тележка](../TD-opus/Assets/_Game/Art/UI/Icons/skill_rocket_cart.png). 2. **R01 · инженер** для стиля.

```text
One 16:9 horizontal comparison sheet. Two full side views at exactly the same scale facing right, handle at left. LEFT: ordinary metal supermarket cart with red push handle, open wire basket, four small casters and a clearly visible wide rear lower frame crossbar behind the basket, large enough for two boots. RIGHT: the same cart with the twin red fantasy pods, yellow rings and small toothed front scoop from image 1. Keep the rear footboard and handle identical and entirely unobstructed. The pods sit outboard with stylized exhaust directed away from the standing rider. Use image 2 for the chunky game finish only. Empty baskets, no fire, no characters, no lettering, clear gap between halves, neutral grey background.
```
