# Сборка

**v0.5.0, Windows x64** — `TD-opus/Builds/Windows/Deadstock-v0.5.0-Windows-x64.zip`. Обновлены звуки матча, музыка меню и волн. EditMode: 144/144. Сборка успешна, 210 предупреждений шейдеров. После распаковки сверены версия и хеши всех 215 файлов. Запуск и матч в этой сборке не проверялись. Не опубликована.

**v0.4.0, Windows x64** — локальный архив `TD-opus/Builds/Windows/Deadstock-v0.4.0-Windows-x64.zip`. Новые модели героя и орды, анимации, иконки. Распаковать целиком и запустить `Deadstock.exe`. Из распакованного архива проверены запуск и главное меню, матч в самой сборке не проверялся. Сборка не опубликована.

v0.3.0 — предыдущий локальный архив, `Deadstock-v0.3.0-Windows-x64.zip`.

[Deadstock v0.2.0 для Windows x64](https://github.com/polymath-wtf/deadstock/releases/tag/v0.2.0) доступна в GitHub Releases. Распакуй ZIP целиком и запусти `Deadstock.exe`. У сборки нет цифровой подписи, поэтому Windows может показать предупреждение.

Локальные сборки лежат в `TD-opus/Builds/Windows/` и исключены из Git. WebGL отложен.

Для версии X.Y.Z использовать `TD-opus/Builds/Windows/Deadstock-vX.Y.Z/Deadstock.exe` и рядом `Deadstock-vX.Y.Z-Windows-x64.zip`. Номер плана правок в имени релиза не использовать.

По умолчанию — «Без рамки» и «Авто». Режим и разрешение меняются в главном меню и через Esc → Настройки. Выбор хранится локально в `td.screen.windowed` и `td.screen.height`, отдельно от профиля.

## Проверка перед сборкой

1. EditMode тесты: `unity command test run --mode editor --async-tests true --wait --project-path TD-opus`
2. Баланс: `TD.Editor.BalanceRunner.Run(матчей, первый сид, очки)`, цель около 50% побед героя.
3. Boot → меню → матч за каждую сторону, консоль без ошибок.

## WebGL позже

1. Поставить модуль WebGL для 6000.7.1f1.
2. Проверить размер, память и сохранения в браузере.
3. Vercel только после одобрения PVE-версии.

Отладочные команды работают только в Editor и Development Build.
