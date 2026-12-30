# Last Shift — context for the agent

## What we're building

**An asymmetric action tower defence set in a procedural supermarket after the zombie apocalypse.** The Engineer runs, fights, loots and builds defences around a generator. The other side commands the horde and can possess any individual zombie. This is not "reverse TD" with units walking a ready-made lane: the horde hunts a living hero, and the store changes right in the middle of the fight.

- Right now we're developing local **PVE for both sides**. Unity **6000.7.1f1**, URP, C#, UI Toolkit. The working Unity project is `TD-opus/`.
- PVP, Supabase, WebGL and deployment come later, by separate agreement once PVE is verified. We keep the architecture ready for them, but don't pile up network code in advance.
- You work only in this directory without peeking into other repositories on the PC.
- Third‑party assets can be added by the user, but you don't search for new ones on your own, primary handmade assets.
- Don't hook up git unless asked. You can log a batch of fresh fixes in a fix plan, `pravki-plan-x.md`, where x is the version of the fixes ("pravki" is Russian for "fixes").
- Communication and in-game texts are in Russian, short and clear. We say "match", "wave", "horde", not "round".

## How to start a new chat

1. Read the current request and check it against the completed items in the latest `Docs/pravki-plan-x.md`. Old lists don't mean everything has to be redone; we work in the latest version of the fixes.
2. `Docs/GameDesign.md` — current rules; `Docs/Architecture.md` — how the code is built. Open the section you need using the map below, not the whole project at once.
3. For balance, `Docs/balance.md` is a must: goals, method, results and known imbalances. For saves — `Docs/Database.md`, for builds — `Docs/BuildAndRelease.md`.
4. `Docs/tower-defence-v1.md` is the **original idea and vibe, not the current spec**. Its in-match XP/BP, some of the skills, the controls and the folder structure are outdated. The README also still has the old controls. Don't bring back cancelled mechanics because of these texts.
5. Documents describe intent; code and data show the implementation. When they disagree, find out why and say so; don't treat any old text or current behaviour as unconditionally right.

## Game design: what to preserve

- **Risk for loot.** Went out for parts — you left the generator to the towers. Stayed home — you have nothing to build with. What matters is decisions about route, time and defence, not standing on one spot.
- **The hero has two weak points:** their own life and the generator. Lose either one and it's a defeat. To win you must kill the Director and survive the final wave; the timer alone is not enough.
- **A compact maze store built from a seed:** narrow aisles, forks, several paths to manoeuvre, no wide loop along the walls. Destruction changes the routes; a blockage must never make the generator unreachable — the obstacle can be broken.
- **Shelves are both a weapon and a foundation.** They fall like dominoes and crush both sides. Shooting towers go on the floor and on shelves; on shelves they are safe from claws, but die together with their support. Spikes are floor only. Four kinds of builds, three levels; towers grow by themselves from kills and need no manual upgrades.
- **The horde is tactics plus personal control.** Four different types: Walker, Runner, Brute, Conductor; the fifth is the Director with three skills. No duplicates in the deck. Different entrances have their own release queues. A reset only returns hordes that are still waiting. Two orders: Hunt and Siege; zombie skills are automatic. Possession remains its own way to influence the fight.
- **Every threat has an answer:** a readable wind-up, a chance to dodge, get around the shield, cut the cable, destroy the support. Zombies look for the hero using the information available to them: sight, noise, tracks. Don't make up for weak AI with omniscience.
- **The finale changes the rules, not just the HP.** Blackout: the Director rips out the fuse, the lights go out, and towers depend on how close the fuse is. The hero brings it back, the horde carries it away. Keep both roles meaningful.
- **Two separate progressions.** A match has five waves. After waves 1–4 both sides level up at the same time and get three picks in a row, each from three cards. When a wave starts, any remaining picks are made at random. The number of picks (`cardsPerLevel`), the offer size (`OfferSize`) and the star weight (`starWeight`) are independent. There is no more XP/BP for in-battle upgrades. Meta unlocks recipes and 1–3★ caps; a run starts its skills at 1★. A new star gives a new property, not just a multiplier.
- **An economy without pointless clicks.** Stashes open when you're standing nearby. Parts are spent on builds and repairs; spent parts turn into scrap, the rest burns up. Workbench: finds + scrap; lab: trophies + brains. The winner gets one item for their side, plus a 25% chance of another one for the death of the Director (hero) or the hero (horde). Ordinary zombies and towers drop no items. Defeat: 0 items, 25% of the currency and 5 XP per completed wave. The old inventory is kept.
- **Vibe:** engineering DIY, a katana wired to a stun gun, a guitar-axe, a zombie with a road sign. Stylized low-poly/isometric 3D, punchy hand-drawn 2D effects in 3D, poster graphics, strong feedback without visual noise. Retro / Cyberpunk / Eco only change the look, never the mechanics. The menu is a visual workbench, not a wall of text: icons, a short new property, comparable stats.

## Architecture: boundaries you can't go around

```text
MatchConfig → MatchFactory → side controller → CommandPort / Command
    → MatchSim.Submit (rules check) → state + MatchEvent
    → Presentation (display) / App (lifecycle)
```

- **One match, not separate PVE/PVP implementations.** Human and Bot send the same commands; Remote is not implemented yet. Who plays each side lives in `MatchConfig`, with no `if PVP` in combat logic and no secret bot actions.
- `MatchSim` is plain C# without GameObject/Unity Physics, with a fixed 30 Hz step. Keep it reproducible for the same data, seed and commands. In the simulation use `Rng`, not `UnityEngine.Random`, system time or anything frame-dependent. The map has its own random stream.
- Rules change state only in the core. Input sends commands; Presentation reads state and listens to events, but deals no damage and grants no rewards. The UI must not become a second set of rules.
- Modular monolith, one asmdef per large section. Dependencies: `Entities` uses `Shared`; `Features` — `Shared/Entities`; `Infrastructure` — `Shared`; `Presentation` — `Shared/Entities/Features`; `App` ties everything together; `Editor` holds the tools. Exact references are in the asmdefs. Don't add core dependencies on UI, App or Editor.
- Separate **state and definitions** (`Entities`, ScriptableObjects), **actions** (`Features`), **numbers** (`Data`) and **presentation** (`Presentation`, Art/Audio/Prefabs). Extend the existing system; don't introduce a parallel framework for a single feature.
- Saves go through `ISaveStorage`, and the profile is versioned. When you change the format or a content id, think through the migration; don't wipe progress. A historical id may differ from the displayed name.

## Project map

All paths in the table are relative to `TD-opus/Assets/_Game/Scripts/`. Start at the point listed, then follow its dependencies.

| Task | Where to look |
|---|---|
| Launch, menu → match → result | `App/GameApp.cs`, `App/BootEntry.cs`, `App/MenuEntry.cs`, `App/MatchRunner.cs` |
| Match settings, commands, game end | `Features/Match/{MatchConfig,MatchFactory,MatchSim,MatchEvent}.cs`; `Features/SideControl/Commands/` |
| Game entities and definitions | `Entities/{Hero,Zombie,Tower,Weapon,Skill,Generator,Loot,Store}/` |
| Hero, damage, weapons, projectiles, zombie abilities | `Features/Combat/{CombatSystem,HeroSystem,HeroSkills,ProjectileSystem}.cs`; `Features/Horde/{ZombieSystem,ZombieAbilities}.cs` |
| Hordes, placement, door queues, possession | `Features/Horde/{HordeSystem,PackState,PossessionSystem}.cs` |
| Bots and the information available to them | `Features/SideControl/Bots/{HeroBot,HordeBot,Senses}.cs`; `Features/SideControl/Human/` |
| Waves, corpse revival, fuse and blackout | `Features/Waves/{WaveSystem,ClutchSystem,BlackoutSystem}.cs` |
| Generation, aisles, shelf destruction | `Features/LevelGeneration/{StoreGenerator,MazeLayout,FlowField,ShelfSystem}.cs` |
| Builds and loot | `Features/Building/{BuildingSystem,TowerSystem}.cs`; `Features/Looting/InteractionSystem.cs` |
| Run cards / meta, loadout power, rewards / recipes | `Features/WaveProgression/RunProgress.cs`; `Features/MetaProgression/{Loadout,MetaRules,PlayerProfile}.cs`; `Features/Crafting/` |
| Profile storage | `Shared/ISaveStorage.cs`, `Infrastructure/Save/LocalSaveStorage.cs`; `ProfileStore` inside `PlayerProfile.cs` |
| Keys, HUD, menu, tutorial | `Presentation/Input/`; `Presentation/UI/` (`MainMenu`, `MenuHero`, `MenuHorde`, `MenuCraft`, `MatchHud`, `UpgradePanel`, `Tutorial`) |
| Language, translation | `Presentation/UI/Lang.cs`, `Presentation/UI/English.cs`; rules — `Docs/Architecture.md`, "Language and fonts" section |
| World, VFX, camera, sound | `Presentation/World/` (`MatchView`, `StoreView`, `*View`, `MatchFx`, `CameraRig`, `ModelLibrary`) |
| Data and asset generators | `Editor/DefaultContentBuilder.cs`, `Features/Match/{GameDatabase,BalanceDef}.cs`; `Editor/Art/`, `Editor/SceneBuilder.cs` |
| Balance measurement | `Editor/BalanceRunner.cs`; `Features/Match/WaveLog.cs` — damage sources and per-wave stats |
| Trailer: shots, render, match recording | `Presentation/Cinematic/`, `Editor/Cinematic/`; editing — `trailer/edit/make_trailer.py`; instructions — `trailer/trailer-context/trailer-unity.md` |

Other folders:
- `TD-opus/Assets/_Game/{Data,Art,Audio,Prefabs,Scenes,Settings}/` — game resources. Scenes: `Boot`, `MainMenu`, `Match`; the normal entry point is Boot. `Trailer` is only for shooting the video. `Data/GameDatabase.asset` links the definitions, `Data/ModelLibrary.asset` — visual/audio resources by id.
- `TD-opus/Assets/_Game/Tests/EditMode/` — `MatchTests`, `MetaTests`, `StarTests`, `LangTests`.
- `TD-opus/AgentScripts/` — Unity CLI wrappers and check scripts; `TD-opus/Tools/` — resource generators. Don't run old patches as "installation steps".
- `TD-opus/BalanceReports/` — results of match series; `TD-opus/AgentBackup/` — backups and service files. The nested `AgentBackup/lab/` is an old archive, not a working project. Don't delete it unless asked.
- `Library/`, `Temp/`, `Logs/`, `obj/` — Unity service folders: don't read or edit them as sources.

## Balance: why they won, not just how often

- Before a change, read Docs/balance.md and take a per-wave measurement.
- Fix the cause, not the overall win rate. Change one thing at a time: a wave, the Director or the hero.
- Check on 100 matches and on a second set of maps. A difference of fewer than 10 wins may be random.
- Write down what you changed, why, and what came of it.

**Tension curve:** the first wave already demands action, the second almost never kills, the third allows rare defeats, the fourth sometimes ends the match, the fifth decides the outcome. Target defeats as a share of all matches started: 0% / up to 3% / 5–10% / 10–20% / the rest. Exact targets and the latest measurement are in `Docs/balance.md`; don't duplicate constantly changing numbers here.

The overall target is 45–55% hero wins with both sides at equal power, not a mandatory 50% in every sample. The win rate over the whole match and the win rate among those who reached the finale are different metrics. Don't make the early waves empty and compensate with Director HP and a crowd at the end.

**Questions to ask the report and the match replay:**
1. On which wave and at what time was everything decided? Did the hero die or was the generator destroyed? Who landed the last hit, and who dealt most of the total damage? The last hit isn't necessarily the reason for the defeat.
2. How did hero health, generator health and tower losses change wave by wave? Where did the losses become irrecoverable? Damage per wave can exceed 100% once healing is counted — it's not remaining HP.
3. Which zombie type, order, skill or mutation creates the imbalance? What did the sides have: weapons, gear, star caps, cards actually picked? Is the price in power points worth it?
4. Was there a readable answer: a wind-up, an escape route, a fuse interception, a way to protect the support? Did they lose because of numbers, a broken mechanic, bot behaviour, a bad map or unclear feedback?
5. Does the conclusion hold on other seeds and budgets? Is the average hiding one dominant loadout? Mind the subsample size: an item with ten appearances is not a proven imbalance, and win rate correlation doesn't prove causation.
6. Is it fun for a human to play both sides? Bots are a comparison rig, not a replacement for a live playtest and not a model of good tactics.

**Order:** baseline → one hypothesis → one group of changes → rerun on the same seeds → second set of maps → conclusion. At least 100 matches per variant; 400–1500 for confidence, 1000+ for items. Check seed sets starting at 9000 and 500, with equal budgets of 0/40/100. Don't change bots and combat numbers in the same comparison. If the diagnostics aren't enough, add them to `WaveLog`/`BalanceRunner` first.

Results: `TD-opus/BalanceReports/last.md` gets overwritten, so save the reports you want to compare separately. In `Docs/balance.md` record the date, hypothesis, before/after values, number of matches, seed, budget, per-wave distribution and verdict. Don't pass off a failed try-out as an accepted change.

## How to work with a batch of fixes

First check the request against the current code and data, then create `Docs/pravki-plan-vN.md`: keep the original items, group related tasks into small stages by shared systems, and list dependencies, checkboxes and acceptance criteria. Separate confirmed causes from hypotheses, and existing behaviour from desired behaviour; flag ambiguities before implementation. Present the plan to the user first; if they asked only for a plan, don't touch the code. Once agreed, work one stage at a time: rules → data → UI/input → tests/playtest, and for balance also a comparative measurement. Mark `[x]` only for what is actually done and verified, record results and open questions, and keep the current documentation up to date. The latest plan is the source of current tasks; new requirements may replace old rules, but planned doesn't mean implemented.

## Work cycle and verification

- Make changes in small, complete stages; mark task status in `pravki-plan-x.md`/the relevant plan. Don't rewrite neighbouring systems or run old patches without need.
- **Before changing files that trigger a Unity refresh, check who owns Play Mode.** `guard.sh` must return `free`. Don't stop someone else's match or break it with a recompile; if the user is playing, hold off. Don't fake `AgentBackup/mine.txt` to get around the protection.
- Default numbers are set by `Editor/DefaultContentBuilder.cs`; the match reads ScriptableObject data from `Data`. When you change defaults, sync the data deliberately. `Data`/`TD/Reset Data To Defaults` resets **all** game values, not a single parameter: check and save manual settings first. `TD/Rebuild Scenes` recreates the scenes; it's not a mandatory step after every change.
- Keep the `.meta` files and GUIDs of existing assets. Don't edit generated resources instead of their source if the next generation will wipe the edit.

The commands below are run **from `TD-opus/`**, not from the repository root:

```bash
bash AgentScripts/guard.sh                    # who owns Play Mode
bash AgentScripts/build.sh                    # stop only your own Play Mode, recompile
bash AgentScripts/test.sh                     # EditMode tests
bash AgentScripts/tune.sh "100 9000 100"       # baseline: matches, seed, power points
bash AgentScripts/tune.sh "100 500 100"        # second set of maps
```

To try values without saving them, add lines as `tune.sh` arguments, for example `"w3 12 0.7 1.18"` or `"boss 0.9 0.8 0.8 0.8"`; the syntax is in `Docs/balance.md` and `AgentScripts/Tune.cs`. `tune.sh` itself doesn't check the owner: run guard and finish your own test match first. Before starting a new series, save the previous report if you need it.

- **Windows: don't create files through bash heredoc** (`cat > file <<'EOF'`, `python - <<'EOF'`): long commands fail with `ENAMETOOLONG` or `unexpected EOF`. Create new files with Write, make changes with Edit. Save a long script with Write first, then run it with a short command. Bash is for short commands only.

**Profile check and manual run:**
- Before your own Play Mode, take a snapshot of `td.profile` with `bash AgentScripts/ev.sh SaveBackup`. It writes `AgentBackup/profile.json`: if a backup is already there, check it and save it separately first; don't overwrite the only backup.
- Use `bash AgentScripts/play.sh menu` to start and `bash AgentScripts/play.sh stop` to stop; don't bypass guard with direct stop commands.
- Go through Boot → menu → match for the affected side → result → menu. If shared rules/rewards changed, check both sides, victory/defeat and that progress is preserved. UI/VFX must be viewed in Play Mode; compiling alone is not enough.
- After a test run, stop your Play Mode and restore **your own fresh snapshot** with `bash AgentScripts/ev.sh SaveRestore`; don't restore an old backup over the user's new progress. Don't reset PlayerPrefs for testing convenience.
- After code — a build; after rules/profile — the relevant tests and EditMode tests; after balance — match series. A documentation-only change doesn't need Unity. Shell wrapper output is shortened: if the outcome is unclear, look at the full result through the Unity CLI; don't take a missing error line as proof of success.

**Closing a stage:** briefly report what changed and why, what was actually verified and with what result, and what wasn't verified or remains. Update the affected current documents, and the map above if files moved. Don't declare tests passed just because they were launched, and don't record a feature as implemented just because it appeared in a plan.
