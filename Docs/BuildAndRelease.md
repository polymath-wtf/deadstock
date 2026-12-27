# Сборка

[Deadstock v0.2.0 для Windows x64](https://github.com/polymath-wtf/deadstock/releases/tag/v0.2.0) доступна в GitHub Releases. Распакуй ZIP целиком и запусти `Deadstock.exe`. У сборки нет цифровой подписи, поэтому Windows может показать предупреждение.

Локальные сборки лежат в `TD-opus/Builds/Windows/` и исключены из Git. WebGL отложен.

## Проверка перед сборкой

1. EditMode тесты: `unity command test run --mode editor --async-tests true --wait --project-path TD-opus`
2. Баланс: `TD.Editor.BalanceRunner.Run(матчей, первый сид, очки)`, цель около 50% побед героя.
3. Boot → меню → матч за каждую сторону, консоль без ошибок.

## WebGL позже

1. Поставить модуль WebGL для 6000.7.1f1.
2. Проверить размер, память и сохранения в браузере.
3. Vercel только после одобрения PVE-версии.

Отладочные команды работают только в Editor и Development Build.
