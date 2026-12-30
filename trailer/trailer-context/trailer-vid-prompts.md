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
| S01 | 3,75 с | 90 | 0 | 44 | | 89 | `concept-art-hero` · `concept-art-runner` · `concept-art-walker` · `civilians` · `shop` |
| S02 | 3,0 с | 72 | 0 | 43 | | 71 | `concept-art-hero` · `bat` · `nail` · `hammer` · `hall-rack` |
| S03 | 3,2 с | 77 | 0 | 20 | 48 | 76 | `concept-art-hero` · `nailgun` · `bat` · `hammer` · `bench` |
| S04 | 4,5 с | 108 | 0 | 46 | 62 | 107 | `concept-art-hero` · `nailgun` · `diplom` · `bat` |
| S05 | 3,0 с | 72 | 0 | 14 | | 71 | `nailgun` · `concept-art-walker` · `hall-doors` |
| S06 | 6,5 с | 156 | 0 | 65 | 106 | 155 | `concept-art-hero` · `concept-art-runner` · `concept-art-walker` · `bat` · `hall-grocery` |
| S07 | 7,5 с | 180 | 0 | 36 | 96, 142 | 179 | `concept-art-hero` · `gas-cart` · `concept-art-walker` · `concept-art-boss` · `concept-art-heavy` · `bat` |
| S09 | 2,3 с | 55 | 0 | 16 | | 54 | Кадр логотипа из Unity. Проще взять логотип без стилизации |
| S10 | 25,3 с | 608 | — | — | | — | Не стилизуем: живая игра с интерфейсом и вставка S08 |

## Общая часть

```text
Restyle the source clip. Keep its camera path, timing, action, silhouettes and object positions exactly. The keyframe images define the final look at the first, middle and last moment; the character sheets define faces, costumes and props, keep them identical in every frame. Painterly stylized 3D game cinematic, clean dark ink outlines, faceted shading, warm bounce light, snappy expressive animation. One continuous shot, no cuts. Bloodless comic action. No added characters, captions or logos.
```

## Строки кадров

### S01 · улица
```text
Sunny street corner with a real sidewalk, curb, marked road, crosswalk and parked cars. The engineer walks toward camera. At 0.5 s a runner with bib 13 knocks the man in the cream shirt down, at 0.7 s a walker grabs the woman in lavender; both attacks stay clearly readable side by side behind him. The engineer turns back to them and jumps high in fright, facing them the whole time. He lands at 1.4 s and in the same flowing move, without any pause, turns to us with one arm up at 1.6 s as a glowing light bulb pops above his head. At 2.4 s he sprints to the glass doors on the right.
```

### S02 · стеллаж
```text
Side tracking shot moving right with the engineer, who runs along an orange tool wall and grabs things without stopping: the orange nailer at 0.6 s, the strapped planks with a hammer at 1.2 s, the smooth bat at 1.8 s. Each item leaves its place on the wall and stays in his arms. At 2.5 s he skids on the tiles and spots the workbench. Small tools rattle and fall behind him.
```

### S03 · верстак
```text
View across the workbench, slow push in. The orange nailer lies on the tripod, two hammer blows at 0.3 and 0.7 s with sparks turn it into a finished turret. Then three quick blows at 1.5, 1.8 and 2.0 s drive nails into the bat on the bench. At 2.3 s he lifts the spiked bat onto his shoulder and stands proud, hammer in the other fist.
```

### S04 · диплом
```text
Slow quarter-orbit. He sets the turret on the shelf and lets go; at 0.7 s it tips and wobbles. He catches it with one hand and pats his pockets, more and more nervous, then at 1.9 s pulls out a small burgundy booklet and holds it to the camera; its gold word stays sharp and unchanged. At 2.6 s he slides it under the short support, the turret stands level. He puts his hands on his hips and says one short proud line. The turret turns its barrel by itself. He keeps looking proudly to the right until the end and never turns back to the left.
```

### S05 · прорыв
```text
Over-the-turret shot of the glass doors, handheld shake. Dark silhouettes pound on the glass, one heavy blow, at 0.5 s both doors fly off their hinges and glass sprays inward. The horde pours through the sunlight. The turret fires short bursts with crisp yellow flashes, walkers topple over each other. Only slow walkers come in; they fall closer and closer to the camera, the last one right in front of the lens. The heap grows, but at the end a few walkers are still climbing over it.
```

### S06 · бита
```text
One uncut fight, low camera circling the engineer. A slow heavy walker shambles in, he spins and bats it into a shelf at 1.0 s, tins rain down. At 1.8 s a runner crosses the whole aisle in a second and leaps: time slows to a crawl, claws pass over his ducked head, dust hangs in the air. Speed snaps back at 3.6 s and the bat catches the runner from behind. At 4.4 s an overhead smash flattens the last walker. A short low swing ends it. He straightens, breathes out and calmly looks along the aisle toward a low rumble.
```

### S07 · толпа, тележка и таран
```text
One uncut take. From behind the engineer: the far end of the aisle is filled by marching walkers, the crowned director towering behind them. He looks at a shopping cart; from 1.0 s two red gas cylinders slam into place, tape whips around them, he hits the valve, gas hisses and a spark catches. At 2.5 s he jumps on, two jets of fire roar and the cart launches into the horde: walkers stick to its front, others fly aside. At 5.0 s slow motion: he leaps off, the cart rams the crowned director in the centre of the aisle and carries him on its nose. Full speed at 5.8 s: a huge stylized fireball, bodies and shelves topple. At the end he rises against the fire, swings the spiked bat onto his shoulder, rests a fist at his belt, chest out, and proudly looks up to the right. No enemy is left standing.
```

### S09 · логотип
```text
Dark smoke lit by fire. The block letters of DEADSTOCK fly out of the lens one after another and settle by 0.8 s. At 0.96 s a spiked bat slams into the last letter K and stays there. The word stays perfectly still, sharp and correctly spelled until the end.
```

## Проверка результата

- [ ] Первый и последний кадр совпали с F и L, склейка с соседом не прыгает.
- [ ] Бита одна: гладкая до S03, с гвоздями после.
- [ ] У ходоков красные кепки и фартуки, у бегуна номер 13 спереди.
- [ ] «ДИПЛОМ» читается в S04 минимум 12 кадров. Поплыл — вернуть корочку из футажа маской.
- [ ] Замедление в S06 и S07 на месте, модель его не «выровняла».
- [ ] На тележке баллоны, а не ракеты.
