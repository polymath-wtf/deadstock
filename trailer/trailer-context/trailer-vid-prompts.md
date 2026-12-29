# DEADSTOCK · промпты ref2vid v05

[Раскадровка и картинки](trailer-storyboard.md) · [Референсы](trailer-references.md) · [Сборка в Unity](trailer-unity.md)

**Схема.** Футаж из Unity даёт движение и камеру. Картинки F / M / L дают вид в трёх точках. Листы персонажей держат лица и костюмы между ними.

## Что подавать на каждый кадр

1. **Футаж** `trailer/3d-footage/S01_cut.mp4` — ровно монтажный кусок, без запаса. Тогда F и L совпадают с первым и последним кадром. Версия с запасом по 0,5 с лежит рядом как `S01.mp4`, она для монтажа.
2. **F, M, L** из `trailer/shots/v2/`. M (и M2) ставь на указанный кадр.
3. **Листы** из `trailer/refs/` в порядке важности. Если модель берёт меньше картинок, отрезай с конца.
4. **Промпт** = общая часть + строка кадра.

Нет входа для видео? Тогда F / M / L + листы + промпт: движение подробно описано в строке кадра. Нет середины? Раздели кадр: F→M и M→L, склейка по кадру M.

## Тайминги и входы

| Кадр | Длина | Кадров | F | M | M2 | L | Листы по важности |
|---|---:|---:|---:|---:|---:|---:|---|
| S01 | 3,5 с | 84 | 0 | 34 | | 83 | `concept-art-hero` · `concept-art-runner` · `concept-art-walker` · `civilians` · `shop` |
| S02 | 3,0 с | 72 | 0 | 43 | | 71 | `concept-art-hero` · `bat` · `nail` · `hammer` · `hall-rack` |
| S03 | 2,5 с | 60 | 0 | 31 | | 59 | `concept-art-hero` · `nailgun` · `bat` · `hammer` · `bench` |
| S04 | 4,5 с | 108 | 0 | 46 | 62 | 107 | `concept-art-hero` · `nailgun` · `diplom` · `bat` |
| S05 | 3,0 с | 72 | 0 | 14 | | 71 | `nailgun` · `concept-art-walker` · `concept-art-runner` · `hall-doors` |
| S06 | 6,0 с | 144 | 0 | 65 | 106 | 143 | `concept-art-hero` · `concept-art-runner` · `concept-art-walker` · `bat` · `hall-grocery` |
| S07 | 2,5 с | 60 | 0 | 36 | | 59 | `concept-art-hero` · `gas-cart` · `concept-art-boss` · `concept-art-heavy` · `concept-art-electrician` · `concept-art-walker` |
| S08 | 5,0 с | 120 | 0 | 36 | 82 | 119 | `concept-art-hero` · `gas-cart` · `concept-art-walker` · `concept-art-boss` · `bat` |
| S09 | 2,0 с | 48 | 0 | 16 | | 47 | Кадр логотипа из Unity. Проще взять логотип без стилизации |
| S10 | 16,9 с | 406 | — | — | | — | Не стилизуем: живая игра с интерфейсом |

## Общая часть

```text
Restyle the source clip. Keep its camera path, timing, action, silhouettes and object positions exactly. The keyframe images define the final look at the first, middle and last moment; the character sheets define faces, costumes and props, keep them identical in every frame. Painterly stylized 3D game cinematic, clean dark ink outlines, faceted shading, warm bounce light, snappy expressive animation. One continuous shot, no cuts. Bloodless comic action. No added characters, captions or logos.
```

## Строки кадров

### S01 · улица
```text
The engineer strolls toward the camera with a relaxed smile. At 0.5 s a runner bolts from the street behind him and tackles the man in cream, his paper bag bursts; a walker grabs the woman in lavender. At 0.9 s the engineer looks back and recoils; at 1.4 s he turns to the camera, shoots one finger up with a delighted face and a glowing light bulb pops above his head: an idea. A second walker notices him. At 2.4 s he sprints right and shoves the glass doors open while the camera swings after him; a green hand reaches in from the left edge, too late.
```

### S02 · стеллаж
```text
Side tracking shot moving right with the engineer, who runs along an orange tool wall and grabs things without stopping: the orange nailer at 0.6 s, the strapped planks with a hammer at 1.2 s, the smooth bat at 1.8 s. Each item leaves its place on the wall and stays in his arms. At 2.5 s he skids on the tiles and spots the workbench. Small tools rattle and fall behind him.
```

### S03 · верстак
```text
View across the workbench, slow push in. Two hammer blows at 0.3 and 0.7 s with orange sparks, and the turret stands assembled at left. He drags the bat in front of him and strikes once at 1.3 s: a star-shaped flash, crooked nails pop out of the bat. At 1.8 s he swings it onto his shoulder and grins.
```

### S04 · диплом
```text
Slow quarter-orbit. He sets the turret on the shelf and lets go; at 0.7 s it tips and wobbles. He catches it with one hand and pats his pockets, more and more nervous, then at 1.9 s pulls out a small burgundy booklet and holds it to the camera; its gold word stays sharp and unchanged. At 2.6 s he slides it under the short support, the turret stands level. He puts his hands on his hips and says one short proud line. The turret turns its barrel by itself toward the camera, his smile fades.
```

### S05 · прорыв
```text
Over-the-turret shot of the glass doors, handheld shake. Dark silhouettes pound on the glass, one heavy blow, at 0.5 s both doors fly off their hinges and glass sprays inward. The horde pours through the sunlight. The turret fires short bursts with crisp yellow flashes, walkers topple over each other. From 1.8 s a much faster runner leaps over the fallen ones, races at the camera and is knocked down in mid-air right in front of the lens at the end.
```

### S06 · бита
```text
One uncut fight, low camera circling the engineer. A slow heavy walker shambles in, he spins and bats it into a shelf at 1.0 s, tins rain down. At 1.8 s a runner crosses the whole aisle in a second and leaps: time slows to a crawl, claws pass over his ducked head, dust hangs in the air. Speed snaps back at 3.6 s and the bat catches the runner from behind. At 4.4 s an overhead smash flattens the last walker. He straightens, breathes out, the tins on the shelves tremble and he slowly looks toward a low rumble.
```

### S07 · толпа и тележка
```text
From behind the engineer: the whole far end of the aisle is filled by the marching horde, the crowned director towering in the middle, cyan sparks around the electrician. He lowers the bat, looks at a shopping cart and red gas cylinders beside him. At 1.0 s the camera drops to the cart: cylinders slam into place, yellow tape whips around them, he hits the valve at 2.2 s, gas hisses and a spark catches. His face goes from fear to a mad grin.
```

### S08 · таран
```text
One uncut chase, low camera behind and left of the cart. He jumps on, two jets of fire roar from the gas cylinders, the cart launches into the horde. From 0.6 s two walkers stick to its front and ride along with round surprised eyes, a runner bounces into the refrigerators, the purple brute spins away. At 2.5 s slow motion: he leaps off to the left and rolls, the cart flies on. Full speed at 3.3 s: it hits the shelf, a huge stylized fireball bursts, three shelves topple one onto another and bury the horde with the director. The camera stops with the engineer, who gets up against the fire and straightens his goggles.
```

### S09 · логотип
```text
Dark smoke lit by fire fills the frame. The block letters of DEADSTOCK slam in one after another and settle by 0.8 s; each hit pushes the smoke away. A thin spark runs along the edges. The word stays perfectly still, sharp and correctly spelled until the end.
```

## Проверка результата

- [ ] Первый и последний кадр совпали с F и L, склейка с соседом не прыгает.
- [ ] Бита одна: гладкая до S03, с гвоздями после.
- [ ] У ходоков красные кепки и фартуки, у бегуна номер 13 спереди.
- [ ] «ДИПЛОМ» читается в S04 минимум 12 кадров. Поплыл — вернуть корочку из футажа маской.
- [ ] Замедление в S06 и S08 на месте, модель его не «выровняла».
- [ ] На тележке баллоны, а не ракеты.
