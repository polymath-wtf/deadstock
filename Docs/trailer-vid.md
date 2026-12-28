# DEATHSTOCK · MiniMax H3 · v03

[Сценарий](trailer.md) · [Раскадровка](trailer-storyboard.md) · [Референсы](trailer-img.md) · [Гайд Full Reference](VIDEO_PROMPT_WRITING_GUIDE_ref_en.md)

Каждый пакет начинается с `<Video 1>` и `<Picture 1>`. `Video` задаёт механику действий, камера и положение героев берутся из реальной заготовки; `Picture 1` — сверенный с ней старт, а остальные картинки дают внешний вид. Локальные `Subject` начинаются с 1. В одном пакете окружение и неподвижный реквизит можно описать вместе. Дополнительные эскизы с предыдущих планов не нужны после того, как они учтены в первом кадре. 

**Быстрый переход:** [Вход](#act1) · [Сборка](#act2) · [Диплом](#act3) · [Бой](#act4) · [Тележка](#act5) · [Игра](#act6)

Постановочные источники немые. Звуки в промптах — ориентир для черновой синхронизации. В S16 замедление заложено в источнике. S17 открывается попаданием, S21 — заездом с уже подхваченными зомби, S22A — видимым взрывом. Эти события должны совпасть с первыми кадрами соответствующих футажей. Если нужен более длинный исходник для H3, продлить только хвост и обрезать его при монтаже. Указаны длительности мастера. S23–25 монтируются из реальной записи игры; задания H3 для них справочные, генеративную обработку HUD не применять.


<a id="act1"></a>

## Улица и вход

<a id="v01"></a>

### S01 · Солнечное утро

**0–1,5 с · 36 кадров**

**Футаж:** Камера едет вдоль бордюра вместе с героем. Он проходит угол переулка, покупатели продолжают идти, из глубины слышны быстрые шаги. Режем, когда покупатели ещё на линии выхода из переулка.

- `<Video 1>` — **V01 · Солнечное утро**, немой постановочный дубль.
- `<Picture 1>` — **[F01 · Солнечное утро](trailer-storyboard.md#f01)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R05 · улица и фасад](trailer-img.md#r05)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the striped storefront, sunlit sidewalk and its alley from <Picture 3>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2> in the marked positions of the opening frame. Eye-level lateral 28 mm view along the facade of <Picture 3>: shaded alley at left, shut glass doors under the hammer pictogram at right. Place the orange-vest engineer from <Picture 2> centre-right, walking right, with two adult shoppers behind: a man in cream carrying a paper bag and a woman in lavender carrying a red bag. Bright ordinary morning. Keep the alley mouth and the shoppers in view. No zombies in this first panel.

Follow the timing and camera of <Video 1>. Track beside the engineer walking right. Both adults continue along the same curb in the middle distance. Put the dark alley to their left and the closed store door ahead. Approaching footsteps come from the alley just before the cut.

overall_soundscape:
Birds, footsteps and a dry rustle from the alley.

non_diegetic_music:
N/A
```

<a id="v01a"></a>

### S01A · Из переулка

**1,5–3 с · 36 кадров**

**Футаж:** Бегун сбивает мужчину на колено, пакет падает. Ходок цепляет сумку, женщина пытается вырваться вправо. Слышен крик. Режем по нему на лицо инженера, сохраняя нападение в следующем кадре.

- `<Video 1>` — **V01A · Из переулка**, немой постановочный дубль.
- `<Picture 1>` — **[F01A · Из переулка](trailer-storyboard.md#f01a)**, выверенный старт дубля.
- `<Picture 2>` — **[R05 · улица и фасад](trailer-img.md#r05)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R03 · бегун №13](trailer-img.md#r03)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the yellow-haired runner zombie in orange bib 13 from <Picture 4>.
<Subject 2> is the green red-cap clerk walker type from <Picture 3>.
<Subject 3> is the two adult shoppers as blocked in <Picture 1> and <Video 1>.
<Subject 4> is the striped storefront, sunlit sidewalk and its alley from <Picture 2>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. A low 32 mm view aimed at the alley mouth of <Picture 2>. Show the attack already happening. The lean yellow-haired runner with orange bib 13 and yellow shoes from <Picture 4> is fully visible on the sidewalk, grabbing the cream-shirt adult male shopper by the shoulder as his paper bag drops. The green clerk in a red cap and apron from <Picture 3> emerges behind him and catches the red bag of the adult woman in lavender. Both infected have distinct full torsos outside the alley shadow. The glass store entrance stays to the right edge. No gore.

Follow the timing and camera of <Video 1>. Show the runner coming out of the corner with momentum and pushing the adult shopper down onto one knee. The red-apron walker reaches the second shopper’s bag a beat later. Make the two contacts separate and keep the alley visible as their origin.

overall_soundscape:
Shoes on pavement, bag drop, startled wordless cries.

non_diegetic_music:
N/A
```

<a id="v02"></a>

### S02 · Он видит нападение

**3–4,5 с · 36 кадров**

**Футаж:** Герой замирает, глядя прямо на бегуна и прохожего. Затем резко переводит взгляд на дверь, разворачивает плечи к магазину и срывается с места. Камера чуть придвигается, сохраняя нападение в кадре до поворота.

- `<Video 1>` — **V02 · Он видит нападение**, немой постановочный дубль.
- `<Picture 1>` — **[F02 · Он видит нападение](trailer-storyboard.md#f02)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R03 · бегун №13](trailer-img.md#r03)**.
- `<Picture 5>` — **[R05 · улица и фасад](trailer-img.md#r05)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the green red-cap clerk walker type from <Picture 3>.
<Subject 3> is the yellow-haired runner zombie in orange bib 13 from <Picture 4>.
<Subject 4> is the striped storefront, sunlit sidewalk and its alley from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. Medium 40 mm three-quarter view of the sidewalk from the storefront of <Picture 5>. Put the engineer from <Picture 2> in the right foreground, mouth slightly open in shock, both eyes aimed LEFT at the incident visible in the same image. In the left middle ground, the yellow-haired runner in the orange 13 bib from <Picture 4> grips the shoulder of a kneeling adult man in cream; the red-apron walker from <Picture 3> pulls back the red bag of an adult woman in lavender. Keep that action legible, not blurred away. The double glass doors and hammer symbol sit just behind the engineer at far right. Separate all bodies, no gore.

Follow the timing and camera of <Video 1>. Hold the clear eyeline from the engineer to the runner at left. The shoppers recoil in view. The engineer then turns eyes and shoulders towards the hammer sign at right and darts to the door.

overall_soundscape:
A brief breath, pavement scuffle and the approaching door chime.

non_diegetic_music:
N/A
```

<a id="v03"></a>

### S03 · Через порог

**4,5–6,5 с · 48 кадров**

**Футаж:** Герой толкает правую створку внутрь, переносит обе ноги за порог, разворачивается и подтягивает её за внутреннюю ручку. Камера пересекает порог следом и режет по стойке.

- `<Video 1>` — **V03 · Через порог**, немой постановочный дубль.
- `<Picture 1>` — **[F03 · Через порог](trailer-storyboard.md#f03)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R05 · улица и фасад](trailer-img.md#r05)**.
- `<Picture 4>` — **[R06 · общий зал](trailer-img.md#r06)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the striped storefront, sunlit sidewalk and its alley from <Picture 3>; this group also includes the main retail hall with staggered grocery rows from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2> in the marked positions of the opening frame. Back three-quarter 24 mm view from the sidewalk, engineer from <Picture 2> in orange already pressing the right glass leaf of the entrance from <Picture 3>. The door swings inward over the tiled supermarket from <Picture 4>; left leaf remains closed. Make the exterior curb and interior shelf rows visibly separate.

Follow the timing and camera of <Video 1>. Follow behind the engineer through the right glass door as it opens inward. Both boots cross the inner threshold before he turns back, catches its inner pull and draws the leaf shut. Cut as the chrome stile crosses frame.

overall_soundscape:
Short bell, hinge swing, two boots on tile.

non_diegetic_music:
N/A
```

<a id="v04"></a>

### S04 · Баррикада изнутри

**6,5–8 с · 36 кадров**

**Футаж:** Герой кладёт брус, убирает руки. Ходок ударяет о фасад с улицы. Брус подпрыгивает и остаётся в петлях. Герой оборачивается к инструментам. Плечо закрывает половину кадра.

- `<Video 1>` — **V04 · Баррикада изнутри**, немой постановочный дубль.
- `<Picture 1>` — **[F04 · Баррикада изнутри](trailer-storyboard.md#f04)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R05 · улица и фасад](trailer-img.md#r05)**.
- `<Picture 4>` — **[R06 · общий зал](trailer-img.md#r06)**.
- `<Picture 5>` — **[R02 · ходок](trailer-img.md#r02)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the green red-cap clerk walker type from <Picture 5>.
<Subject 3> is the striped storefront, sunlit sidewalk and its alley from <Picture 3>; this group also includes the main retail hall with staggered grocery rows from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. 35 mm oblique camera INSIDE the tiled supermarket of <Picture 4>, looking out towards the entrance from <Picture 3>. Use visible depth layers from nearest to farthest: hero’s visible boots on INTERIOR tile, orange-vest engineer from <Picture 2> in front of the right glass panel partly OCCLUDING its frame, horizontal wooden bar in both interior pull handles, glass plane, bright exterior curb, red-apron walker from <Picture 5> outside. Only the walker is seen through glass. The same hard morning sunlight remains outside; cool retail ceiling lights illuminate the hero. No exterior hero, bar piercing a door or zombie on the sales floor.

Follow the timing and camera of <Video 1>. The engineer stands on camera-side tile, rests the bar across both inside pulls and lets go. The walker strikes the opposite face of the glass. Keep the door plane visible between them. The bar jumps once and holds. The engineer turns toward the sales floor.

overall_soundscape:
Wood clack, glass slap and faint generator hum.

non_diegetic_music:
N/A
```

<a id="act2"></a>

## Инструменты и верстак

<a id="v04a"></a>

### S04A · К отделу инструментов

**8–9,5 с · 36 кадров**

**Футаж:** Инженер быстро идёт от двери к секции. Останавливается прямо напротив биты и опускает взгляд к её рукояти. Склейка с уровня его глаз на ту же стойку.

- `<Video 1>` — **V04A · К отделу инструментов**, немой постановочный дубль.
- `<Picture 1>` — **[F04A · К отделу инструментов](trailer-storyboard.md#f04a)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R06 · общий зал](trailer-img.md#r06)**.
- `<Picture 4>` — **[R06A · фронтальная полка инструментов](trailer-img.md#r06a)**.
- `<Picture 5>` — **[R07 · выставочный верстак в магазине](trailer-img.md#r07)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the main retail hall with staggered grocery rows from <Picture 3>; this group also includes the frontal orange hardware rack, shelf rails and lower tray from <Picture 4>; this group also includes the freestanding pale wood retail workbench with blue drawing and stocked aisles beyond from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2> in the marked positions of the opening frame. Wide 26 mm over-the-shoulder frame behind the orange-vest engineer from <Picture 2>, just inside the store from <Picture 3>. Ahead left, clearly show the front of the hardware rack in <Picture 4> with a pale bat and black grip, orange handheld nailer and low lumber tray. Down the crossing at right leave the freestanding four-leg workbench from <Picture 5> clearly visible. Reveal at least two other retail rows beyond; room to step forward.

Follow the timing and camera of <Video 1>. Follow behind the engineer as he crosses the aisle from the locked door, approaches the rack without touching the tools yet and stops square to the pale bat. Lower his eyeline to its black grip before cutting to POV.

overall_soundscape:
Quick receding footsteps, then a short stop.

non_diegetic_music:
N/A
```

<a id="v05"></a>

### S05 · POV · бита

**9,5–10,5 с · 24 кадров**

**Футаж:** Герой обхватывает рукоять справа, приподнимает биту над держателем и уводит ниже кадра. Камера на прежней высоте сдвигает взгляд вправо.

- `<Video 1>` — **V05 · POV · бита**, немой постановочный дубль.
- `<Picture 1>` — **[F05 · POV · бита](trailer-storyboard.md#f05)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R06A · фронтальная полка инструментов](trailer-img.md#r06a)**.
- `<Picture 4>` — **[R11 · бита до и после](trailer-img.md#r11)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the frontal orange hardware rack, shelf rails and lower tray from <Picture 3>; this group also includes the pale bat sheet: smooth wood on the left, spiked steel collar on the right from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2> in the marked positions of the opening frame. True first-person view from 1.55 m in front of <Picture 3>, face square to the display. <Picture 4> LEFT object only: pale smooth wooden bat with black grip and red band, hanging upright from an open cradle. Adjacent orange nailer visible on the right. The only body part is the right brown glove and blue cuff from <Picture 2> entering bottom right, open fingers below the black grip. 32 mm, horizontal rails, absolutely no side of shelf or visible face or torso.

Follow the timing and camera of <Video 1>. Close the brown right glove on the black grip, lift the bat out of its open cradle and draw it below lens. Keep the point of view at face height rather than following the bat down. Slide the gaze towards the orange tool on the right.

overall_soundscape:
A short wooden tap.

non_diegetic_music:
N/A
```

<a id="v06"></a>

### S06 · POV · гвоздомёт

**10,5–11,5 с · 24 кадров**

**Футаж:** Правая кисть закрывается на чёрной ручке и забирает инструмент на себя. Переводим взгляд вниз вправо на низкий лоток.

- `<Video 1>` — **V06 · POV · гвоздомёт**, немой постановочный дубль.
- `<Picture 1>` — **[F06 · POV · гвоздомёт](trailer-storyboard.md#f06)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R06A · фронтальная полка инструментов](trailer-img.md#r06a)**.
- `<Picture 4>` — **[R12 · ручной гвоздомёт](trailer-img.md#r12)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the frontal orange hardware rack, shelf rails and lower tray from <Picture 3>; this group also includes the orange handheld nailer with taped yellow front collar and black grip from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2> in the marked positions of the opening frame. True first-person 32 mm camera at the same height and perfectly square to the rack in <Picture 3>. Leave the left bat cradle visibly empty. Put one orange handheld tool from <Picture 4> with taped yellow front collar, black pistol grip and slotted silver nose facing right, visibly resting on a shallow shelf. The grip extends clear below the front lip. Only <Picture 2>’s right open brown glove enters from lower right. No floating tool, rifle, tripod or third-person angle.

Follow the timing and camera of <Video 1>. The right glove closes around the hanging grip and lifts the orange tool clear of its shelf. The tool moves with the wrist towards the lens and out of view. Tilt the gaze down and a little right at the end.

overall_soundscape:
One plastic scrape and a metal tap.

non_diegetic_music:
N/A
```

<a id="v07"></a>

### S07 · POV · доски и молоток

**11,5–12,5 с · 24 кадров**

**Футаж:** Одной левой герой приподнимает всю связку за петлю. Молоток остаётся на месте, не выпадает. Торец доски закрывает объектив перед склейкой на подход к столу.

- `<Video 1>` — **V07 · POV · доски и молоток**, немой постановочный дубль.
- `<Picture 1>` — **[F07 · POV · доски и молоток](trailer-storyboard.md#f07)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R06A · фронтальная полка инструментов](trailer-img.md#r06a)**.
- `<Picture 4>` — **[R13 · молоток и доски](trailer-img.md#r13)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the frontal orange hardware rack, shelf rails and lower tray from <Picture 3>; this group also includes the dark hammer and four pale planks in a beige loop from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2> in the marked positions of the opening frame. True first-person view tilted down 25 degrees without turning sideways. Show the low front-facing tray from <Picture 3>, the four pale planks in a beige loop with the dark hammer of <Picture 4> lying flat in it, hammer head at right. <Picture 2>’s single LEFT brown glove reaches up from bottom left to the broad fabric loop. No extra hand, side wall, overhead or third-person shot.

Follow the timing and camera of <Video 1>. The left glove lifts the bundle by its loop as one rigid group. The hammer stays tucked against the boards. Follow the weight slightly with the eye line and use the rising boards to cover the lens.

overall_soundscape:
Wood sliding, then one hammer knock.

non_diegetic_music:
N/A
```

<a id="v08"></a>

### S08 · Два шага до верстака

**12,5–14,5 с · 48 кадров**

**Футаж:** Два шага вправо. Герой кладёт предметы перед собой, видит на синем листе рисунок башни, вынимает молоток из петли. Режем на поднятой кисти к ракурсу из-за плеча.

- `<Video 1>` — **V08 · Два шага до верстака**, немой постановочный дубль.
- `<Picture 1>` — **[F08 · Два шага до верстака](trailer-storyboard.md#f08)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R07 · выставочный верстак в магазине](trailer-img.md#r07)**.
- `<Picture 4>` — **[R11 · бита до и после](trailer-img.md#r11)**.
- `<Picture 5>` — **[R12 · ручной гвоздомёт](trailer-img.md#r12)**.
- `<Picture 6>` — **[R13 · молоток и доски](trailer-img.md#r13)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the freestanding pale wood retail workbench with blue drawing and stocked aisles beyond from <Picture 3>.
<Subject 3> is the pale bat sheet: smooth wood on the left, spiked steel collar on the right from <Picture 4>; this group also includes the orange handheld nailer with taped yellow front collar and black grip from <Picture 5>; this group also includes the dark hammer and four pale planks in a beige loop from <Picture 6>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. 28 mm across the open sales aisle of <Picture 3>. Show the whole freestanding pale wood workbench, all four steel legs, a small screwdriver and spanner, and the flat blue turret drawing. Place the engineer from <Picture 2> two steps left: LEFT smooth pale bat from <Picture 4> and tied planks with hammer from <Picture 6> under his left arm; one orange handheld nailer with black grip from <Picture 5> in his right glove. Distinct grocery rows behind the table. No turret assembled yet.

Follow the timing and camera of <Video 1>. Track two steps sideways with the engineer. He sets the smooth bat and the tied boards on the near edge, lays the handheld nailer next to them and notices the blue drawing. Lift the dark hammer out of the fabric loop; cut before a blow.

overall_soundscape:
Boots, tools clatter and a moment of silence.

non_diegetic_music:
N/A
```

<a id="v09"></a>

### S09 · Два удара · башня

**14,5–16 с · 36 кадров**

**Футаж:** Первый удар приходится по основанию, не по ручному инструменту. Второй проходит перед креплением, на перекрытии появляется собранная башня. Рука отводится. Башня остаётся на дальней левой части стола в следующем плане.

- `<Video 1>` — **V09 · Два удара · башня**, немой постановочный дубль.
- `<Picture 1>` — **[F09 · Два удара · башня](trailer-storyboard.md#f09)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R07 · выставочный верстак в магазине](trailer-img.md#r07)**.
- `<Picture 4>` — **[R12 · ручной гвоздомёт](trailer-img.md#r12)**.
- `<Picture 5>` — **[R13 · молоток и доски](trailer-img.md#r13)**.
- `<Picture 6>` — **[R15 · башня «Гвоздемёт»](trailer-img.md#r15)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the orange handheld nailer with taped yellow front collar and black grip from <Picture 4>.
<Subject 3> is the orange single-barrel tripod turret on a pale slatted pallet with a chipped right pad from <Picture 6>.
<Subject 4> is the freestanding pale wood retail workbench with blue drawing and stocked aisles beyond from <Picture 3>; this group also includes the dark hammer and four pale planks in a beige loop from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. Compose like an elevated 45 mm left over-the-shoulder shot: the back of the engineer from <Picture 2> at frame left, left glove steadying the pale boards, right glove raising the dark claw hammer from <Picture 5> at frame right. On the workbench from <Picture 3> keep the blue drawing above-left and open retail racks in the background. On the centre of the table place the EMPTY dark tripod on a wooden pallet from the LOWER-RIGHT quadrant of <Picture 6>. One orange handheld nailer with a black grip and taped yellow front collar from <Picture 4> lies beside the tripod. Only these unassembled pieces at the start.

Follow the timing and camera of <Video 1>. Strike the pallet bracket twice while the engineer braces the boards. On the second pass of the forearm, follow the exact source cut to the complete single-barrel orange nailer mounted on the iron tripod and pale wood pallet. Maintain the same orange housing, cream tape and yellow collar. Hold the result.

overall_soundscape:
Two hard hammer knocks and a short metal catch.

non_diegetic_music:
N/A
```

<a id="v10"></a>

### S10 · Одно движение · бита с гвоздями

**16–17,5 с · 36 кадров**

**Футаж:** Герой придерживает рукоять, бьёт молотком один раз. На перекрытии меняется только бита. Он поднимает её, в свете видны обойма и гвозди. Башня остаётся в той же точке.

- `<Video 1>` — **V10 · Одно движение · бита с гвоздями**, немой постановочный дубль.
- `<Picture 1>` — **[F10 · Одно движение · бита с гвоздями](trailer-storyboard.md#f10)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R07 · выставочный верстак в магазине](trailer-img.md#r07)**.
- `<Picture 4>` — **[R11 · бита до и после](trailer-img.md#r11)**.
- `<Picture 5>` — **[R13 · молоток и доски](trailer-img.md#r13)**.
- `<Picture 6>` — **[R15 · башня «Гвоздемёт»](trailer-img.md#r15)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the pale bat sheet: smooth wood on the left, spiked steel collar on the right from <Picture 4>.
<Subject 3> is the freestanding pale wood retail workbench with blue drawing and stocked aisles beyond from <Picture 3>; this group also includes the dark hammer and four pale planks in a beige loop from <Picture 5>; this group also includes the orange single-barrel tripod turret on a pale slatted pallet with a chipped right pad from <Picture 6>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. Use the identical elevated 45 mm left over-the-shoulder composition of the tower assembly: back of <Picture 2> at left, right brown glove with dark hammer from <Picture 5> at right, same table and blue drawing from <Picture 3>. Park one COMPLETE orange single-barrel turret on a steel tripod and wooden pallet from the upper half of <Picture 6> by the far-left tabletop. Across the near surface place ONE bat, the LEFT plain pale wood bat with bare rounded head, black grip and red stripe from <Picture 4>. The hammer is raised; hands and tabletop visible from above. No side-on close-up or second bat.

Follow the timing and camera of <Video 1>. Keep the bench camera locked. Strike once while the hammer hides the bat head. Reveal the RIGHT spiked bat from the weapon sheet: same pale wood and red stripe, a dark metal collar and short silver nail spikes. The engineer raises it by its black handle; the assembled turret stays still on the far left of the table.

overall_soundscape:
A heavy knock followed by a bright short steel ring.

non_diegetic_music:
N/A
```

<a id="act3"></a>

## Диплом

<a id="v11"></a>

### S11 · Башня на верхней полке

**17,5–19,5 с · 48 кадров**

**Футаж:** Герой сдвигает поддон на несколько сантиметров внутрь и отпускает. Вся башня дважды покачивается как единое целое на неровном основании. Камера держит неподвижную горизонталь полки. Режем с просевшего ствола на карман.

- `<Video 1>` — **V11 · Башня на верхней полке**, немой постановочный дубль.
- `<Picture 1>` — **[F11 · Башня на верхней полке](trailer-storyboard.md#f11)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R06B · генератор и оборона](trailer-img.md#r06b)**.
- `<Picture 4>` — **[R15 · башня «Гвоздемёт»](trailer-img.md#r15)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the orange single-barrel tripod turret on a pale slatted pallet with a chipped right pad from <Picture 4>.
<Subject 3> is the top steel shelf and cyan generator defence area from <Picture 3>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. 35 mm close medium from just above the top edge of the grocery gondola from <Picture 3>. Show its very TOP exposed chest-high deck and at least two distinct stocked levels BELOW. The engineer in orange from <Picture 2> holds both sides of the ENTIRE turret from the upper-right view of <Picture 4>: orange one-barrel head bolted to three splayed metal legs bolted to a pale wood pallet. The other pallet pads have touched shelf metal; the chipped front-right underside pad has a dark booklet-thick air gap below it. No higher shelf, tabletop, floor mounting, isolated orange gun or standing idle pose. The teal machine stays in the left background.

Follow the timing and camera of <Video 1>. Slide the entire assembly inward on the top shelf; both hands release. Rock the pallet and tripod as one rigid body twice around the two supporting pads. The short front-right wooden pad descends and rises against the level top shelf. Keep the steel tripod legs bolted to the pallet throughout.

overall_soundscape:
Set-down and two uneven wooden knocks.

non_diegetic_music:
N/A
```

<a id="v12"></a>

### S12 · Из кармана

**19,5–20,5 с · 24 кадров**

**Футаж:** Неподвижно. Одно прямое движение вверх. Когда видна обложка, держим её несколько кадров. Надпись «ДИПЛОМ / ИНЖЕНЕР» наложить при монтаже.

- `<Video 1>` — **V12 · Из кармана**, немой постановочный дубль.
- `<Picture 1>` — **[F12 · Из кармана](trailer-storyboard.md#f12)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R08 · диплом](trailer-img.md#r08)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the thin burgundy diploma with gold emblem from <Picture 3>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1> in a frontal 70 mm insert. Crop <Subject 1> to the left orange vest pocket. His brown right glove pinches the gold-edged cover of <Subject 2> while its lower half is still inside the pocket. Hold the bright seam against a soft cool background.

Follow the timing and camera of <Video 1>. Keep the tight frontal crop around the left chest pocket. The right glove pulls the thin burgundy booklet straight up, covers nothing on the front and holds it still for a beat. Do not move the camera or add lettering.

overall_soundscape:
Quiet leather and fabric scrape.

non_diegetic_music:
N/A
```

<a id="v13"></a>

### S13 · Корочка под опорой

**20,5–22 с · 36 кадров**

**Футаж:** Перчатка продвигает закрытый диплом на плоскости полки под сколотую опору. Дальний край поддона не отрывается. Корочка входит, остаётся торчать бордовый край. Ствол выравнивается в той же композиции. За кадром: «Пригодился».

- `<Video 1>` — **V13 · Корочка под опорой**, немой постановочный дубль.
- `<Picture 1>` — **[F13 · Корочка под опорой](trailer-storyboard.md#f13)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R15 · башня «Гвоздемёт»](trailer-img.md#r15)**.
- `<Picture 4>` — **[R08 · диплом](trailer-img.md#r08)**.
- `<Picture 5>` — **[R06B · генератор и оборона](trailer-img.md#r06b)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the orange single-barrel tripod turret on a pale slatted pallet with a chipped right pad from <Picture 3>.
<Subject 3> is the thin burgundy diploma with gold emblem from <Picture 4>.
<Subject 4> is the top steel shelf and cyan generator defence area from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. 55 mm shelf-level close-up from the FRONT-RIGHT side of the same top steel shelf in <Picture 5>. Keep the complete pale wooden pallet, all THREE splayed tripod legs and the lower part of the mounted orange head from the upper-right view of <Picture 3> in frame. Isolate a dark narrow gap specifically BETWEEN the chipped right WOODEN PALLET PAD and the grey TOP SHELF SURFACE. The brown glove of <Picture 2> slides the closed thin burgundy diploma from <Picture 4> flat along that grey surface toward the gap. The booklet has not yet entered; the glove touches the booklet only. The orange head remains joined to its tripod. No floating housing or gap between the head and tripod.

Follow the timing and camera of <Video 1>. Slide the burgundy booklet horizontally under the chipped underside pad. The whole pallet settles onto it without lifting. Hold the dark red cover edge poking out below the wooden base and above the shelf. Show the mounted barrel become level. <Subject 1> (S1), off-screen, says in a dry adult male voice, <d>[Russian] Пригодился.</d>

overall_soundscape:
Leather on metal, one settling click and the engineer’s dry reply.

non_diegetic_music:
N/A
```

<a id="act4"></a>

## По одному

<a id="v14"></a>

### S14 · Башня берёт первого

**22–24 с · 48 кадров**

**Футаж:** Два выстрела в одного ходока. Он теряет равновесие и падает за торец. Поворот камеры к слышимому удару ботинка в перпендикулярном ряду холодильников.

- `<Video 1>` — **V14 · Башня берёт первого**, немой постановочный дубль.
- `<Picture 1>` — **[F14 · Башня берёт первого](trailer-storyboard.md#f14)**, выверенный старт дубля.
- `<Picture 2>` — **[R15 · башня «Гвоздемёт»](trailer-img.md#r15)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R06B · генератор и оборона](trailer-img.md#r06b)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the orange single-barrel tripod turret on a pale slatted pallet with a chipped right pad from <Picture 2>.
<Subject 2> is the green red-cap clerk walker type from <Picture 3>.
<Subject 3> is the top steel shelf and cyan generator defence area from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. 35 mm shelf-height view past the complete orange single-barrel turret from <Picture 2>, including black three-leg stand and pale pallet, installed on the top surface of the steel gondola in <Picture 4>. A thin burgundy closed booklet edge visibly protrudes from UNDER the chipped front-right wood pallet pad; this is a small red shim, not a wooden shelf. At deep right a single green red-apron walker from <Picture 3> enters through the grey service door. Clear firing angle, no discharge yet.

Follow the timing and camera of <Video 1>. Fire twice with tiny returns of the barrel and brief golden streaks to the same walker. Preserve the burgundy shim, stationary pallet and quiet generator to the side. He stumbles out of view beyond an endcap. A second set of footsteps sounds from the perpendicular aisle.

overall_soundscape:
Two dry pneumatic snaps, a fall, a shoe strike from the side.

non_diegetic_music:
N/A
```

<a id="v15"></a>

### S15 · Ходок у холодильников

**24–26 с · 48 кадров**

**Футаж:** Ходок тянется к лицу. Инженер отшагивает и бьёт битой снизу вверх по плечу. Видно, как ходок отлетает к низкому острову справа. Инженер остаётся слева и переводит взгляд на резкий звук из соседнего прохода.

- `<Video 1>` — **V15 · Ходок у холодильников**, немой постановочный дубль.
- `<Picture 1>` — **[F15 · Ходок у холодильников](trailer-storyboard.md#f15)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R06C · ряд холодильников](trailer-img.md#r06c)**.
- `<Picture 5>` — **[R11 · бита до и после](trailer-img.md#r11)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the green red-cap clerk walker type from <Picture 3>.
<Subject 3> is the cold blue refrigerator aisle from <Picture 4>; this group also includes the pale bat sheet: smooth wood on the left, spiked steel collar on the right from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. Waist-height 32 mm three-quarter angle across the REFRIGERATED aisle from <Picture 4>, two dark blue glass refrigerator doors clearly visible behind the engineer on the left. The orange-vest engineer from <Picture 2> holds the RIGHT spiked wooden bat from <Picture 5>, black grip and iron collar with silver spikes, low at his right hip. Exactly one broad green red-cap walker in a red apron from <Picture 3> approaches from the right with an open raised palm, one stride between them. No yellow-haired runner, hardware display, turret or generator in this aisle.

Follow the timing and camera of <Video 1>. Let the walker reach with one arm. The engineer moves half a step away and swings up into his shoulder. Draw one short ivory slash and a few tight sparks only at contact. The walker falls right against the low island; the engineer turns his eyes towards the next sound.

overall_soundscape:
Fast swish, crack and a refrigerator-door rattle.

non_diegetic_music:
N/A
```

<a id="v16"></a>

### S16 · Бегун · прыжок и замах

**26–28 с · 48 кадров**

**Футаж:** Бегун вылетает справа налево. На время около 0,7 с замедляем его пролёт: когти проходят над очками, герой пригибается и ставит правую стопу. Склейка на движении биты вперёд непосредственно перед контактом. Бегун не проходит за спину.

- `<Video 1>` — **V16 · Бегун · прыжок и замах**, немой постановочный дубль.
- `<Picture 1>` — **[F16 · Бегун · прыжок и замах](trailer-storyboard.md#f16)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R03 · бегун №13](trailer-img.md#r03)**.
- `<Picture 4>` — **[R06C · ряд холодильников](trailer-img.md#r06c)**.
- `<Picture 5>` — **[R11 · бита до и после](trailer-img.md#r11)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the yellow-haired runner zombie in orange bib 13 from <Picture 3>.
<Subject 3> is the cold blue refrigerator aisle from <Picture 4>; this group also includes the pale bat sheet: smooth wood on the left, spiked steel collar on the right from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. Low 35 mm side-on view along the blue refrigerator doors from <Picture 4>. Engineer from <Picture 2> at left lifts the RIGHT pale wood bat with steel collar and nail spikes from <Picture 5> behind his right shoulder. At screen right the SAME slim lime runner from <Picture 3> with yellow hair, yellow shoes and orange bib 13 crouches at a perpendicular aisle mouth, looking straight at him, two steps away. Clear jump path. Exactly one opponent, no red apron or walker cap.

Follow the timing and camera of <Video 1>. Launch the slim runner from right to left. Play the middle part in slow motion as one claw passes just above the goggles. The engineer ducks, plants his right boot and starts a forward swing. Cut one frame before contact while the runner is still to the right of the engineer.

overall_soundscape:
Shoe squeal, then stretched air rush.

non_diegetic_music:
N/A
```

<a id="v17"></a>

### S17 · Бегун · контакт

**28–29,5 с · 36 кадров**

**Футаж:** Открываемся в точке контакта с короткой рваной дугой. Бегун отлетает обратно вправо и падает у стеллажа. Инженер опускает биту, поднимает глаза. Из соседнего прохода слышны многие шаги, ведём туда следующий кадр.

- `<Video 1>` — **V17 · Бегун · контакт**, немой постановочный дубль.
- `<Picture 1>` — **[F17 · Бегун · контакт](trailer-storyboard.md#f17)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R03 · бегун №13](trailer-img.md#r03)**.
- `<Picture 4>` — **[R06C · ряд холодильников](trailer-img.md#r06c)**.
- `<Picture 5>` — **[R11 · бита до и после](trailer-img.md#r11)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the yellow-haired runner zombie in orange bib 13 from <Picture 3>.
<Subject 3> is the cold blue refrigerator aisle from <Picture 4>; this group also includes the pale bat sheet: smooth wood on the left, spiked steel collar on the right from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. At the EXACT impact, same axis as the runner’s right-to-left leap, waist-up 50 mm angle. Engineer from <Picture 2> stays at left looking right, both brown gloves physically gripping the black handle of the RIGHT pale bat with metal collar and silver nail spikes from <Picture 5>. The collared end makes visible contact with the near shoulder of the slim airborne runner from <Picture 3> at screen RIGHT; preserve yellow hair, red headband and orange bib 13. Add one tight angular ochre hit mark between the two silhouettes without covering the bat. Same blue coolers from <Picture 4>. No other enemy, no person behind the engineer, no second wind-up.

Follow the timing and camera of <Video 1>. Open on the single impact already established. Remove the small ochre accent immediately as the runner tumbles back to screen right. The engineer follows through, lowers the bat and turns his eyes to the sound of multiple approaching footsteps.

overall_soundscape:
One full-speed wood crack, a sliding impact and rising footsteps.

non_diegetic_music:
N/A
```

<a id="act5"></a>

## Тележка против орды

<a id="v18"></a>

### S18 · Выходят всей ордой

**29,5–31,5 с · 48 кадров**

**Футаж:** Лёгкий отъезд: первая тройка идёт на героя, ещё несколько ходоков из-за неё перекрывают полосу. Он отступает к нише, убирает биту за спину и смотрит влево на угол. Режем на его шаге.

- `<Video 1>` — **V18 · Выходят всей ордой**, немой постановочный дубль.
- `<Picture 1>` — **[F18 · Выходят всей ордой](trailer-storyboard.md#f18)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R06D · прямой проход и ниша тележки](trailer-img.md#r06d)**.
- `<Picture 5>` — **[R11 · бита до и после](trailer-img.md#r11)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the green red-cap clerk walker type from <Picture 3>.
<Subject 3> is the long lane, olive alcove, left escape gap and transverse racks from <Picture 4>; this group also includes the pale bat sheet: smooth wood on the left, spiked steel collar on the right from <Picture 5>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. 26 mm behind the orange-vest engineer from <Picture 2> at the near left of the LONG grocery lane in <Picture 4>. The RIGHT spiked bat from <Picture 5> is low by his side. Three green red-apron walkers from <Picture 3> have already rounded the right-side endcap and are visible HEAD TO TOE, facing the engineer, knees and arms in clear open floor. More walkers advance behind them in staggered depth. Show the olive-faced corner and cart alcove immediately to the engineer’s left, and the yellow-edged transverse rack at the far end. Do not hide the enemies as floating heads behind shelving.

Follow the timing and camera of <Video 1>. Pull back slightly as the front three walkers close down the aisle and more round the same corner. The engineer steps back left, stows the bat and turns towards the blind recess.

overall_soundscape:
Many heavy footfalls and a rising wire squeak.

non_diegetic_music:
N/A
```

<a id="v19"></a>

### S19 · Готовая тележка из ниши

**31,5–33 с · 36 кадров**

**Футаж:** Герой за ручку выкатывает готовую тележку с малой скоростью из-за угла, доворачивает нос вправо по оси длинного ряда, ставит её на старт. Сопла тёмные. Режем, когда он перехватывает ручку обеими руками и поднимает левый ботинок к подножке.

- `<Video 1>` — **V19 · Готовая тележка из ниши**, немой постановочный дубль.
- `<Picture 1>` — **[F19 · Готовая тележка из ниши](trailer-storyboard.md#f19)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R06D · прямой проход и ниша тележки](trailer-img.md#r06d)**.
- `<Picture 4>` — **[R17 · тележка до и после](trailer-img.md#r17)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the RIGHT rocket trolley: wire basket, two red-and-yellow pods, rear footbar and toothed scoop from <Picture 4>.
<Subject 3> is the long lane, olive alcove, left escape gap and transverse racks from <Picture 3>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3> in the marked positions of the opening frame. Low 35 mm three-quarter at the olive endcap of <Picture 3>. The engineer from <Picture 2> is pulling a red handle into view. Use one RIGHT rocket trolley from <Picture 4>: silver wire basket, red handle, low rear steel footbar, TWO red pods with yellow bands and toothed red front scoop. The trolley emerges already equipped from the left recess; foreground corner partly occludes the basket but not the near pod. Bat stowed on pack, no loose booster, no workshop assembly and no active flame.

Follow the timing and camera of <Video 1>. Roll the fully equipped trolley out of the recess by the handle. The engineer pivots its nose towards the far rack, stops it on the aisle centreline, grips with both hands and puts one boot up towards the rear footbar. The pods remain dark.

overall_soundscape:
Wire basket rattle and one squeaky caster.

non_diegetic_music:
N/A
```

<a id="v20"></a>

### S20 · Один пуск · таран

**33–35,5 с · 60 кадров**

**Футаж:** Герой запрыгивает вторым ботинком на раму. Сопла вспыхивают один раз, начинается единственный разгон. Камера едет за тележкой. На ходу отвал врезается в переднюю пару почти подряд; их тела наклоняются на нос и движутся с рамой. Не продолжать увеличивать скорость в следующем плане.

- `<Video 1>` — **V20 · Один пуск · таран**, немой постановочный дубль.
- `<Picture 1>` — **[F20 · Один пуск · таран](trailer-storyboard.md#f20)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R06D · прямой проход и ниша тележки](trailer-img.md#r06d)**.
- `<Picture 5>` — **[R17 · тележка до и после](trailer-img.md#r17)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the RIGHT rocket trolley: wire basket, two red-and-yellow pods, rear footbar and toothed scoop from <Picture 5>.
<Subject 3> is the green red-cap clerk walker type from <Picture 3>.
<Subject 4> is the long lane, olive alcove, left escape gap and transverse racks from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. 16:9 low 28 mm rear-left three-quarter, boots and aisle in frame. The orange-vest engineer from <Picture 2> grips the red handle of the RIGHT rocket trolley in <Picture 5>, one boot already on the rear steel crossbar, the other just above the floor. Use the wire basket, twin red pods with yellow bands and low toothed red scoop. Both pods are unlit, trolley stationary at the start. At least two whole red-cap walkers from <Picture 3> FACE the trolley a few metres ahead. Show the direct lane and yellow-edged rack from <Picture 4>. No running away facing forward; this is a single head-on run.

Follow the timing and camera of <Video 1>. Plant the second boot on the footbar, then ignite the paired stylized jets once. Follow behind without cutting. Accelerate towards red-apron walkers facing the trolley. The toothed scoop strikes and collects the near walker, then the far walker. Both stop moving independently, lean onto opposite front rails and travel with the trolley. End at full speed with two bodies held against the front.

overall_soundscape:
A single rising jet pitch, then two staggered impacts.

non_diegetic_music:
N/A
```

<a id="v21"></a>

### S21 · Зомби уже на тележке

**35,5–37 с · 36 кадров**

**Футаж:** Продолжаем с той же скоростью, одной непрерывной полосой выхлопа. Два ходока остаются на отвале, движение корпуса совпадает с тележкой. Полка быстро растёт. Инженер смотрит в левый выход, сгибает колени и переносит вес. Режем до того, как отпустит руки.

- `<Video 1>` — **V21 · Зомби уже на тележке**, немой постановочный дубль.
- `<Picture 1>` — **[F21 · Зомби уже на тележке](trailer-storyboard.md#f21)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R06D · прямой проход и ниша тележки](trailer-img.md#r06d)**.
- `<Picture 5>` — **[R17 · тележка до и после](trailer-img.md#r17)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the RIGHT rocket trolley: wire basket, two red-and-yellow pods, rear footbar and toothed scoop from <Picture 5>.
<Subject 3> is the green red-cap clerk walker type from <Picture 3>.
<Subject 4> is the long lane, olive alcove, left escape gap and transverse racks from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. Low 24 mm rear-left three-quarter like a tracking view from behind the already moving trolley, offset enough to see the scoop at right. Engineer from <Picture 2> STANDS with two boots on the rear footbar and two gloves on the red push handle of the RIGHT wire rocket trolley from <Picture 5>. Twin red and yellow pods already firing. BOTH red-apron walkers from <Picture 3> are already caught against the OUTSIDE FRONT of the basket and toothed red scoop, one each side; leaning torsos, trailing feet, no gap between their bodies and front rails. None running in front, none lagging. Use the left escape gap and the upright yellow-edged rack ahead from <Picture 4>. Capture cruising, not launch.

Follow the timing and camera of <Video 1>. Track alongside the rear quarter at the established speed. Keep both walkers locked to their contact positions on the scoop, with trailing feet. The upright shelf grows ahead. The engineer turns his eyes to the left opening and sinks into his knees, gloves still on the handle until the cut.

overall_soundscape:
Steady rocket note, mesh rattling and feet dragging.

non_diegetic_music:
N/A
```

<a id="v22"></a>

### S22 · Прыжок с подножки

**37–38,25 с · 30 кадров**

**Футаж:** Инженер спрыгивает в ближний левый проём, касается плитки и уходит за торец. Тележка продолжает прямо, ходоков не бросает. Заканчиваем за миг до касания жёлтой полки.

- `<Video 1>` — **V22 · Прыжок с подножки**, немой постановочный дубль.
- `<Picture 1>` — **[F22 · Прыжок с подножки](trailer-storyboard.md#f22)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R06D · прямой проход и ниша тележки](trailer-img.md#r06d)**.
- `<Picture 5>` — **[R17 · тележка до и после](trailer-img.md#r17)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 2> is the RIGHT rocket trolley: wire basket, two red-and-yellow pods, rear footbar and toothed scoop from <Picture 5>.
<Subject 3> is the green red-cap clerk walker type from <Picture 3>.
<Subject 4> is the long lane, olive alcove, left escape gap and transverse racks from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. Wide side 32 mm at the end of the long lane in <Picture 4>. Show the yellow-edged upright first rack on the right, a narrow visible gap before impact. The RIGHT propelled wire trolley from <Picture 5> still rolls right, with twin banded red pods and BOTH green apron walkers of <Picture 3> caught on its toothed front scoop, torsos touching the frame. The engineer from <Picture 2> has just opened both gloves and pushes off the rear footbar into the CLEAR left aisle, away from the rack. No collision, flame ball or shelves already falling.

Follow the timing and camera of <Video 1>. Follow the engineer’s lateral jump from the rear bar into the left escape gap. He lands and rolls behind the endcap. The unsteered trolley, still carrying both stuck walkers, continues right. Hold a last narrow clearance to the rail before the cut.

overall_soundscape:
Boot push, rolling wheels and a dip in the jet note.

non_diegetic_music:
N/A
```

<a id="v22a"></a>

### S22A · Взрыв и домино

**38,25–40,75 с · 60 кадров**

**Футаж:** Огненный шар расширяется локально у точки остановки, разлетаются картон и мелкий реквизит. Первая секция ударяет вторую, та — третью. Держим камеру достаточно долго, чтобы различить все три падения и отделённого от взрыва инженера. Склейка с диагонали третьей полки на игровой ракурс.

- `<Video 1>` — **V22A · Взрыв и домино**, немой постановочный дубль.
- `<Picture 1>` — **[F22A · Взрыв и домино](trailer-storyboard.md#f22a)**, выверенный старт дубля.
- `<Picture 2>` — **[R01 · инженер](trailer-img.md#r01)**.
- `<Picture 3>` — **[R02 · ходок](trailer-img.md#r02)**.
- `<Picture 4>` — **[R06D · прямой проход и ниша тележки](trailer-img.md#r06d)**.
- `<Picture 5>` — **[R17 · тележка до и после](trailer-img.md#r17)**.

```text
subject_definitions:
<Video 1> is the silent source take to edit, including its camera, poses and action timing.
<Picture 1> is the exact opening frame of [Shot 1].
<Subject 1> is the RIGHT rocket trolley: wire basket, two red-and-yellow pods, rear footbar and toothed scoop from <Picture 5>.
<Subject 2> is the green red-cap clerk walker type from <Picture 3>.
<Subject 3> is the engineer in orange (use only the gloves where cropped) from <Picture 2>.
<Subject 4> is the long lane, olive alcove, left escape gap and transverse racks from <Picture 4>.

summary:
[video editing + reference generation + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> as the opening and preserve the action involving <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4>.

retention_analysis:
<Video 1> (whole shot): partially_preserved - retain framing, timing, locations, contacts and cuts; restyle surfaces and light.
<Picture 1> (opening): fully_preserved - reproduce the first frame’s composition and state.
<Subject 1> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 2> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 3> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.
<Subject 4> (in [Shot 1]): fully_preserved - retain the specified designs, scene roles and silhouettes.

detailed_description:
Use one horizontal 16:9 stylized 3D shot with clear low-poly silhouettes, controlled texture and hard directional shadows.
[Shot 1] Begin on <Picture 1>. Use <Subject 1>, <Subject 2>, <Subject 3>, <Subject 4> in the marked positions of the opening frame. Wide 24 mm elevated side angle at the crash site of <Picture 4>. Show all three transverse racks, aligned to fall right. At centre the RIGHT wire rocket trolley from <Picture 5>, identifiable by red twin pods and toothed scoop, is ALREADY in collision with the yellow-edged first rack. A clearly visible compact bright orange fireball with warm core is ALREADY growing at the point of contact, below shelf height. First rack beginning to lean right, second and third still upright. Two red-apron walkers from <Picture 3> separate from the scoop as silhouettes; others deeper behind the racks. At far left the orange shoulder of the engineer from <Picture 2> is low behind the safe endcap. No gore, no camera engulfed by smoke.

Follow the timing and camera of <Video 1>. Begin with visible flame at the contact. Expand the small orange burst at floor level and let cardboard scatter, then reveal the first rack hitting the second and the second hitting the third in readable sequence. Keep the engineer outside the collapse path and the trolley stopped. Hold the final falling diagonal before the cut to real gameplay.

overall_soundscape:
Compact boom, then three separate shelf crashes decaying into room tone.

non_diegetic_music:
N/A
```

<a id="act6"></a>

## Геймплей и финал

<a id="v23"></a>

### S23 · Игра за инженера

**40,75–43,75 с · 72 кадров**

**Футаж:** Игрок подтверждает постройку и уходит от башни в проход. Виден результат действия и расход запчастей. Не закрывать титром ресурсы и стройку.

- `<Video 1>` — **V23 · Игра за инженера**, реальная запись матча со звуком.
- `<Picture 1>` — **[F23 · Игра за инженера](trailer-storyboard.md#f23)**, первый кадр записи или пластины.
- `<Audio 1>` — синхронный звук записи.

```text
subject_definitions:
<Video 1> is the 72-frame source take to edit, providing the entire camera path, action and timing.
<Picture 1> is the exact first frame of [Shot 1], fixing the initial staging and crop.
<Audio 1> is the enabled synchronized game audio from <Video 1>.

summary:
[video editing + audio reuse + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> to anchor the live shelf placement with the original <Audio 1>.

retention_analysis:
<Video 1> (entire shot): fully_preserved - retain the complete source framing, timing and pixels.
<Picture 1> ([Shot 1] first frame): fully_preserved - match the exact opening composition.
<Audio 1>: fully_copy - keep the entire synchronized track unchanged.

detailed_description:
Keep the original horizontal game capture completely intact.
[Shot 1] Start exactly on <Picture 1>. Follow the motion of <Video 1>. Keep the original overhead hero camera. The player confirms the shelf placement beside the generator; the real nail turret appears and the parts count updates. Follow the engineer a few steps away. Keep the existing game lighting, interface and screen proportions. Keep <Audio 1> synchronized throughout.

overall_soundscape:
<Audio 1> is copied in full. Preserve the building click and movement sounds.

non_diegetic_music:
N/A
```

<a id="v24"></a>

### S24 · Игра за орду

**43,75–46,75 с · 72 кадров**

**Футаж:** Поставить орду у входа во время подготовки. Показать, как меняется очередь двери. Склейка по той же двери к начавшейся волне.

- `<Video 1>` — **V24 · Игра за орду**, реальная запись матча со звуком.
- `<Picture 1>` — **[F24 · Игра за орду](trailer-storyboard.md#f24)**, первый кадр записи или пластины.
- `<Audio 1>` — синхронный звук записи.

```text
subject_definitions:
<Video 1> is the 72-frame source take to edit, providing the entire camera path, action and timing.
<Picture 1> is the exact first frame of [Shot 1], fixing the initial staging and crop.
<Audio 1> is the enabled synchronized game audio from <Video 1>.

summary:
[video editing + audio reuse + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> to anchor the live horde deployment with the original <Audio 1>.

retention_analysis:
<Video 1> (entire shot): fully_preserved - retain the complete source framing, timing and pixels.
<Picture 1> ([Shot 1] first frame): fully_preserved - match the exact opening composition.
<Audio 1>: fully_copy - keep the entire synchronized track unchanged.

detailed_description:
Keep the original horizontal game capture completely intact.
[Shot 1] Start exactly on <Picture 1>. Follow the motion of <Video 1>. Hold the live commander view of the entrance. Preserve the selected walker card, the player’s placement and the actual door queue update during preparation. Keep the store lights and original HUD exactly as captured. Keep <Audio 1> synchronized throughout.

overall_soundscape:
<Audio 1> is copied in full. Preserve the original interface and placement sounds.

non_diegetic_music:
N/A
```

<a id="v25"></a>

### S25 · Вселение

**46,75–49,25 с · 60 кадров**

**Футаж:** Двойной клик по ходоку. Видно смену HUD и переход к слежению сверху. Игрок сворачивает этим зомби вбок от толпы.

- `<Video 1>` — **V25 · Вселение**, реальная запись матча со звуком.
- `<Picture 1>` — **[F25 · Вселение](trailer-storyboard.md#f25)**, первый кадр записи или пластины.
- `<Audio 1>` — синхронный звук записи.

```text
subject_definitions:
<Video 1> is the 60-frame source take to edit, providing the entire camera path, action and timing.
<Picture 1> is the exact first frame of [Shot 1], fixing the initial staging and crop.
<Audio 1> is the enabled synchronized game audio from <Video 1>.

summary:
[video editing + audio reuse + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> to anchor the possession camera transition with the original <Audio 1>.

retention_analysis:
<Video 1> (entire shot): fully_preserved - retain the complete source framing, timing and pixels.
<Picture 1> ([Shot 1] first frame): fully_preserved - match the exact opening composition.
<Audio 1>: fully_copy - keep the entire synchronized track unchanged.

detailed_description:
Keep the original horizontal game capture completely intact.
[Shot 1] Start exactly on <Picture 1>. Follow the motion of <Video 1>. Start on the active wave at the same door. Preserve the actual double click, interface change and camera follow on one walker. He turns away from the others under player control. Keep the visible fluorescent light and original camera pitch transition. Keep <Audio 1> synchronized throughout.

overall_soundscape:
<Audio 1> is copied in full. Preserve the game’s footsteps and camera handoff ambience.

non_diegetic_music:
N/A
```

<a id="v26"></a>

### S26 · DEATHSTOCK

**49,25–52,25 с · 72 кадров**

**Футаж:** За первые 6 кадров появляется DEATHSTOCK. На 12-м — «Выбери сторону». Обе строки держим до конца. Текст добавляем в редакторе.

- `<Video 1>` — **V26 · DEATHSTOCK**, графическая пластина.
- `<Picture 1>` — **[F26 · DEATHSTOCK](trailer-storyboard.md#f26)**, первый кадр записи или пластины.

```text
subject_definitions:
<Video 1> is the 72-frame source take to edit, providing the entire camera path, action and timing.
<Picture 1> is the exact first frame of [Shot 1], fixing the initial staging and crop.

summary:
[video editing + keyframe completion] The target video is an edited version of <Video 1>. Use <Picture 1> to anchor the title entrance and the closing hold.

retention_analysis:
<Video 1> (entire shot): fully_preserved - retain the complete source framing, timing and pixels.
<Picture 1> ([Shot 1] first frame): fully_preserved - match the exact opening composition.

detailed_description:
Use a flat horizontal screen-print graphic treatment.
[Shot 1] Start exactly on <Picture 1>. Follow the motion of <Video 1>. Keep both edge accents stationary against the charcoal field. Preserve the source timing of a six-frame title entrance and the second line appearing at frame 12. Hold both lines still to the end. One dry mechanical snap, then a short quiet tail.

overall_soundscape:
One dry mechanical snap, then a short quiet tail.

non_diegetic_music:
N/A
```
