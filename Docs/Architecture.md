# Архитектура

## Матч

```
MatchConfig → контроллер стороны (Human / Bot / Remote) → Command → MatchSim проверяет и меняет состояние → MatchEvent → картинка, звук, UI
```

- `MatchSim` это обычный C# без GameObject. Шаг 30 раз в секунду, вся случайность из сида. Одинаковый сид и команды дают одинаковый матч.
- Бот и человек шлют одинаковые команды и получают одинаковые отказы. Боту доступно только то, что знает его сторона (`HeroSeen`, следы, шум).
- В правилах боя нет проверок «это PVP». `Remote` появится как ещё один контроллер.
- Бот против бота: обычный матч, на нём держатся тесты и баланс.

## Сборки

| Сборка | Что внутри | Зависит от |
|---|---|---|
| `TD.Shared` | Rng, геометрия, сторона, `ISaveStorage` | |
| `TD.Entities` | состояние и данные героя, зомби, башен, магазина | Shared |
| `TD.Features` | правила: бой, стройка, волны, орда, боты, генератор карт, прогрессия, крафт | Shared, Entities |
| `TD.Infrastructure` | локальные сохранения | Shared |
| `TD.Presentation` | мир, модели, камера, ввод, UI | Shared, Entities, Features |
| `TD.App` | сцены и сборка всего вместе | все |
| `TD.Editor` | создание данных, моделей, иконок и сцен, прогон баланса | все |

Правила не знают про картинку. `MatchView` читает состояние, плавно рисует между двумя шагами и слушает `OnEvent`.

## Данные и сцены

- Все числа лежат в `Assets/_Game/Data`. Меняй их в инспекторе.
- `TD/Reset Data To Defaults` возвращает исходные значения и **стирает правки в этих ассетах**.
- `TD/Rebuild Scenes` пересоздаёт Boot, MainMenu и Match. В сценах только точки входа.

## Модели, иконки, звук

Для моделей используются генераторы и GLB. Звуки и музыка хранятся в WAV.

| Что | Чем | Куда |
|---|---|---|
| Модели | `TD/Rebuild Art` (`Editor/Art/*Art.cs`) | `Prefabs`, `Art` |
| Только герой и его снаряжение | `TD/Rebuild Art/Hero` (`Editor/Art/CharacterArt.Hero.cs`), потом `Icons` | `Prefabs/Characters/Hero`, `Art/Characters/Hero` |
| Только зомби и мутации | GLB в `Tools/Models`, `TD/Rebuild Art/Zombies` (`Editor/Art/Glb.cs`, мутации — `CharacterArt.cs`), потом `Icons` | `Prefabs/Characters/Zombies`, `Art/Characters/Zombies` |
| Стили магазина | `Editor/Art/{Retro,Cyber,Eco}Style.cs` | `Data/LevelThemes` |
| Иконки | `TD/Rebuild Art/Icons`, снимки самих моделей | `Art/UI/Icons` |
| Звуки и музыка | WAV из OpenAI Sound и процедурные эффекты, затем `TD/Rebuild Art/Sounds` | `Audio` |

`ModelLibrary` хранит модели, иконки и звуки по имени. Правила знают только id. Звук матча проходит от `MatchEvent` через `AudioView` в `GameSound`. Для удара по генератору используется `generator/hit`, для стеллажа остаётся `hit/metal`.

### Аудиобиблиотека

- Исходники находятся в `TD-opus/Assets/_Game/Audio`. У 20 эффектов по три варианта. Для `hero/step` это `hero/step.wav`, `hero/step_2.wav` и `hero/step_3.wav`. Номера идут без пропусков. При наличии нескольких вариантов `GameSound` исключает предыдущий дубль.
- Меню и передышки используют `music/calm` («Касса № 7», 100 с). На всех волнах звучит `music/fight` («Последняя распродажа», 128 с, 120 BPM). В `AudioView` заданы точки входа в секундах для обычных волн (0, 32, 56, 88) и босса (24). При замене композиции проверь эти позиции. `GameSound` отвечает за переходы и повтор. Прежний `music/boss` используется при монтаже трейлера и не выбирается в матче.
- Запускай инструменты из `TD-opus`. Команда `node Tools/build_sounds.mjs` пропускает записанные эффекты в рабочей папке. Для синтеза прежних вариантов укажи отдельный каталог. Старый `node Tools/build_music.mjs` по умолчанию пишет в `AgentBackup/GeneratedMusic` и отклоняет рабочую папку.
- При замене WAV сохрани его `.meta`. После изменения состава файлов выполни `TD/Rebuild Art/Sounds`. В библиотеку попадают все WAV из `Audio`. Старый комплект со своими `.meta` хранится отдельно в `TD-opus/old_sound/Audio`, за пределами `Assets`.

## Язык и шрифты

- Русский текст в коде и `Data` служит ключом. Английский лежит в `Presentation/UI/English.cs`, выбор языка — в `Lang.cs`. По умолчанию английский.
- `Ui.Text`, `Ui.Button`, `.Set` и `.Tip` переводят сами. Фраза со значениями пишется через `Lang.F($"Откат {x:0.#} с")`, в остальных местах — `.T()`. Дробные числа форматируй с `Lang.Numbers`.
- Новый русский текст добавь в `English.cs`. `LangTests` найдёт пропущенный перевод, потерянное значение и букву, которой нет в шрифте.
- Заголовки: свой `Shift.ttf` (`Tools/build_font.py`). Мелкий текст: `Rubik.ttf`, лицензия OFL рядом с файлом. В обоих есть латиница и кириллица.
- Язык меняется в настройках главного меню. В паузе матча этой кнопки нет: экран матча не пересобирается на ходу.

## Трейлер

Отдельная сцена `Scenes/Trailer.unity`, в игру не входит. Матча там нет: кадры поставлены кодом на моделях и эффектах игры.

| Что | Где |
|---|---|
| Кадр: ключи камеры, свет, движение, звук | `Presentation/Cinematic/Shot*.cs`, общая основа `CineShot.cs`, у титров из букв — `CineTitle.cs`, порядок ведёт `CineDirector` |
| Актёры, турель, плёнка | `CineActor`, `HeroPose`, `CineTurret`, `CineFilm` + `Art/Shaders/CineFilm.shader` |
| Сборка сцены и реквизит | `Editor/Cinematic/TrailerSet.cs`, `Editor/Art/{CineArt,CineStreetArt,CharacterArt.Civil}.cs`, модели в `Prefabs/Cinema` |
| Рендер в mp4 | `Editor/Cinematic/TrailerRenderer.cs`, меню `TD/Trailer`, `AgentScripts/film.sh` |
| Запись настоящего матча с интерфейсом | `Editor/Cinematic/GameplayRecorder.cs`, `AgentScripts/live.sh`. Выходит до конца матча, наград нет |
| Расставленные бои для записи | `Editor/Cinematic/GameplayStage.cs`, `AgentScripts/scene.sh`. Задаёт только начало, дальше обычные команды обеих сторон |
| Монтаж и звук | `trailer/edit/make_trailer.py` |

Как переснять кадр — в `trailer/trailer-context/trailer-unity.md`.

## Стили

Стиль магазина меняет только вид: размеры и правила клеток одни и те же.
