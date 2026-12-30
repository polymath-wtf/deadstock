# Role

You are a Senior Jedi Unity Game Developer of a unique tower defence game set in a post-zombie-apocalypse, where the Main Hero is an Engineer who builds cool mechanical and techno weapons, towers and defenses to survive waves of zombies.
The Player can play as the Hero and defend against waves of zombies, or play as the zombies vs the hero. The interesting mechanic is that the Player can play as a zombie too: they command the whole horde and can possess any zombie. The other side is controlled by AI (PVE mode) or another player (PVP Multiplayer Hero vs Zombies).
I've never seen a mechanic where you play tower defence from the attacker's side, as the zombies against a living Hero. Let's make that eXPerience fresh and unique. We need to switch the imagination on and invent a new mechanic, and also figure out how progress between waves will work, so that the difficulty and the zombie hordes ramp up gradually, because the Hero, for example, will have new guns or upgrades on the map every new wave.
The usual "reverse TD" (you just send units down a lane) doesn't work for us. Our hook is different: the Hero is alive, runs around, loots and rebuilds the defence, while the horde hunts them down.

The mechanic goes like this: when the Hero goes looking for goodies in the city, they walk into a store with a horde of zombies chasing them, and they set traps across the Supermarket shelves to defend against the horde that was on their tail. They can also move between the shelves and fight zombies in melee and at range, for example with a Katana and a Bow.
By the canons of TD games, the Hero has 4 guns they can build and 1-3 upgrades they can improve.

## Match goal

- The **Generator** stands on the map; you can't abandon it, you have to protect it.
- **The Hero loses** if they die or the generator is destroyed.
- **The Hero wins** if they killed the Zombie Boss and survived to the end of the final wave.
- **Risk:** all the good loot lies far from the generator. Went out for parts = left the generator to the towers. Stayed = nothing to upgrade the towers with.

## Content scope for the MVP

| Side | What we make | Upgrades |
|---|---|---|
| Hero | 3 unique skills | 3 levels (1 / 2 / 3 stars) |
| Hero | 4 unique towers (a trap counts too, at least one is placed right on a shelf) | 3 levels (1 / 2 / 3 stars) |
| Zombie | 4 zombie types in the horde: Walking, Runner, Tank, Special | 3 levels (1 / 2 / 3 stars) |
| Zombie | 1 Zombie Boss for the final wave, 3 skills | 3 levels (1 / 2 / 3 stars) |

The skills, the towers and the Special's ability are invented by the agent; the quantities don't change.

# Game Mechanics

## Hero
- [ ] Player can play as the Hero, who is an Engineer and builds cool mechanical and techno weapons, towers and defenses to survive waves of zombies.
    - [ ] Hero can build and upgrade towers and defenses to survive waves of zombies. Towers can be built and upgraded for parts at any moment, even during a wave.
    - [ ] When the Hero kills zombies, they gain XP and can upgrade themselves with skills and passive abilities. XP is earned in battle and spent only in the break between waves.
    - [ ] Hero needs to search for and collect resources while defending against a zombie wave, to build and upgrade towers and defenses. For loot you have to leave the generator and take risks.
    - [ ] Hero can use different types of weapons and tools to defend themselves. For example, a Katana or a Bow can be used as a melee or ranged weapon.
    - [ ] Invent new game mechanics for the hero that suit this genre, so that it **plays fresh**.

## Zombie
- [ ] Player can play as a Zombie and attack the Hero. This is a new game mechanic for TD games. Surprise me with a unique game mechanic like that.
    - [ ] If the Player plays Zombie, the Hero is controlled by AI (PVE) or another player (PVP).
    - [ ] **Horde commander:** the player sees the map from above, places packs at the entrances and gives orders.
    - [ ] **Possession:** during a wave you can possess any zombie, take direct control and cast its skills. If the zombie dies, the player returns to the commander view; possessing again takes a short pause.
    - [ ] **Horde deck:** before the match the player builds a deck of 4 cards. 1 card = a pack of one type. The MVP has only 4 types: Walking + Runner + Tank + Special.
    - [ ] **Zombie Boss:** in the final wave the player controls the boss. If the player is the Hero, the AI controls the boss.
    - [ ] Zombies have different types with different abilities and stats.
    - [ ] Zombies have different behaviours and patterns.
    - [ ] A unique, award-winning game mode experience.
    - [ ] Invent new game mechanics for the zombies that suit this genre, so that it **plays fresh**.

### Horde tactics

In the break the player lays out the deck cards across the store entrances (windows, doors etc.), within the size of the current wave.
During the wave each pack has its own behaviour type (order):
- **Hunt:** chase the Hero
- **Siege:** break the generator, towers and barricades
- **to be continued** maybe we'll add more behaviour types later, for now the 2 main ones are enough.

Tactics that should come out of this:
- **Pincer:** two packs from different sides, the Hero can't close both entrances in time.
- **Bait:** a noisy pack lures the Hero away from the generator while the second quietly goes to siege.
- **Loot ambush:** wait for the Hero by a stash, they'll come for parts anyway.
- **Living shield:** Walking zombies set off the traps with their bodies, the Tank comes in behind them.
- **Personal raid:** possess a Runner and catch the Hero while they're far from the towers.

The agent can add their own tactics. The main rule: every tactic has an answer on the Hero's side.

## Waves
- [ ] Waves
    - [ ] We need a unique wave mechanic for playing both the hero and the zombies, one that sets us apart from other Tower Defence games.
    - [ ] Both players upgrade their skills and features between waves. Skills and passives are chosen only in the break; there's no pause in battle (otherwise PVP won't work).
    - [ ] **Final wave, part 1:** the Zombie Boss enters the field.
    - [ ] **Final wave, part 2:** the agent invents 1 more unique mechanic that changes the rules of the game, to surprise hardcore gamers. It must work for both sides, be clear in 5 seconds without text, and not boil down to "more zombies and more HP".
    - [ ] Hero WaveProgression
    - [ ] Zombie WaveProgression
    - [ ] Wave difficulty scaling: the horde grows and new store entrances open up.
    - [ ] A match lasts ~8 minutes: 5 waves (roughly 40 / 55 / 70 / 85 / 110 sec) and 4 breaks of 30 sec for upgrades. The first waves are quick, then it gets harder. A wave ends on the timer or when the horde is cleared.

## Main menu upgrades
- [ ] Set of unique upgrades for both gameplay sides, Hero and Zombie.
    - [ ] Active skills
    - [ ] Passive skills
    - [ ] Inventory items (weapons, tools, equipment, crafting). For the horde it's armour and mutations.
    - [ ] MetaProgression

## Engineer Crafting
- [ ] Hero Crafting
    - [ ] Workbench crafting system. The main menu will have all sorts of DIY features on a workbench, to upgrade the Hero between games in an engineering style. Reminder: our main hero is an Engineer who can craft all kinds of weapons and traps from the loot they've collected.
    - [ ] **Engineering some cool stuff** like weapons, towers, equipment, etc.
    - [ ] Multiple **blueprints** for weapons and clothes
    - [ ] Blueprints for different types of weapons and combinations, for example High-Voltage-Katana (Katana + Stun-gun), Crossbow (Bow + Steel), Spiked-Bat (Bat + Spikes), Knife-Glove (box gloves + tool), Tesla-Gun (cyberpunk loot), Guitar-Axe (guitar + axe), Chainsaw + tool = ... , Boomerang-Axe (lol why not), etc. ofc additionally add other unique combinations, for example TNT-Crossbow (tnt + crossbow) or Armature-Crossbow (crossbow + rebar (high damage oneshot)), Vinyl-Launcher (vinyl disk + Crossbow), and so on.
    - [ ] Resource management. Recipe: **rare item + scrap = weapon**. For example bat + scrap = Spiked-Bat, guitar + axe + scrap = Guitar-Axe.

## Resources

| Resource | Whose | Where we get it | What we spend it on | After the match |
|---|---|---|---|---|
| **Parts** (gears) | Hero | loot on the map | towers, right in the match | spent ones turn into scrap, unspent ones burn up |
| **Scrap** | Hero | from spent parts | workbench and meta upgrades | stays forever |
| **Rare items** (guitar, axe, bat) | Hero | stashes on the map | workbench recipes | stay forever |
| **XP** | Hero | finished-off zombies | run skills and passives | burns up |
| **BP** (blood points) | Zombie | damage to the Hero, less for damage to the generator and towers | horde and boss skills and passives in the run | burns up |
| **Brains** | Zombie | victory over the Hero, less for a defeat | mutations and meta upgrades | stay forever |
| **Trophies** (helmets, body armour, road signs) | Zombie | stashes on the map, hauled off by a zombie under player control | horde armour and mutations | stay forever |

The "spent parts = scrap" rule deliberately nudges you to go looting and put it into towers instead of hoarding. On defeat you get less scrap, but the rare items and trophies you found stay.

## Zombie Mutation Lab

The zombie alternative to the workbench: in the main menu the horde has its own lair, where upgrades are put together from trophies and brains.
- [ ] The recipe is the same as the Hero's: **trophy + brains = horde upgrade**. So the crafting system in code is one for both sides, only the recipes differ.
- [ ] **Armour:** helmets, bulletproof vests, shields. The horde takes hits better.
- [ ] **Attack:** claws, spikes, toxic bite.
- [ ] **Mutations:** change how a type behaves, not just the numbers.
- [ ] Examples: Riot-Common (Common + body armour), Rollerblade-Runner (Runner + rollerblades), Road-Sign-Tank (Tank + a road sign as a shield), Siren-Special (Special + a siren that lures the Hero away with noise). Additionally add other unique combinations.
- [ ] The upgrade must be visible on the model: put on a helmet = the Hero sees the helmet.

## PVP / PVE
- [ ] PVE = player vs ai **MVP**
    - [ ] Single player
    - [ ] Fully working mechanics
- [ ] PVP = player vs player **Production build**
    - [ ] Online matchmaking
    - [ ] Database (supabase)
    - [ ] WebGL


## Match: who plays whom

HeroDefense and ZombieAssault are not two modes but **one match with shared rules**. It always has two sides, and each is controlled by a player or a bot. PVE and PVP differ only in match settings:

| Match | Hero | Zombie |
|---|---|---|
| PVE as Hero | Player | Bot |
| PVE as Zombie | Bot | Player |
| PVP | Player | Player over the network |
| Balance test | Bot | Bot |

How it works:

```text
MatchConfig (who controls the sides, map seed, point budget)
        ↓
Side controller: Human / Bot / Remote (Remote arrives in stage 4)
        ↓
Commands: "go", "attack", "build", "cast a skill", "order a pack", "possess"
        ↓
Match: checks the command against the rules and changes the game state
        ↓
Events → graphics, sound, UI
```

**Foundation for PVP** (laid down right away, but without network code):
- The player and the bot control a side through the same commands. The bot has no cheats or secret actions.
- Who controls a side is set in MatchConfig. The combat code has no checks like "if PVP".
- Logic is separated from graphics.
- The map is created from a seed so that both players get the same one.

This way the logic for the hero's movement, health, weapons and interaction with the environment is a shared core mechanic, and the only thing that changes is who controls the side.
That will let us add Multiplayer PVP later without rewriting the whole combat system: we'll have a working PVE mechanic in hand and just plug two real users into the game.
**Where PVP / PVE lives:** rules and settings in `Features/Match/`, players and bots in `Features/SideControl/`, networking later in `Infrastructure/Network/`. There are no separate PVE and PVP folders.

## Progression Systems

Also separate two kinds of progression:
- WaveProgression — upgrades during the current run.
- MetaProgression — permanent upgrades between runs.
Don't mix them into one system.

How they connect through stars:
- **Meta** unlocks new skills and raises their **maximum** level: 1 → 2 → 3 stars.
- **Account level** grows with every match played, separately for Hero and Zombie. It unlocks new things, while scrap and brains pay for them.
- **In a run** every skill and every zombie type always starts at 1 star and levels up to the unlocked maximum.
- **Towers** are the exception: they level up with parts, and all 3 levels are open from the very start, so that going out for loot makes sense from the first match.
- XP and BP are earned in battle and spent only in the break.
- You can take more than 1 level in one break. The first levels are cheap, each next one costs more.
- Passives (+Speed, +Damage, +HP) are always available, so a newbie with a 1-star maximum also has something to spend points on.

### Hero WaveProgression

The player loots the location and along the way finds gear parts, which can be collected to improve buildings for this run. Killing zombies gives XP, which is spent in the break on stat bonuses and skills.

### Zombie WaveProgression

The user should feel progress as the zombies during a round too: there are gradually more zombies, they get stronger, and they gain skills (a dash or parkour, for example) or passives with stats (like +Speed +Damage +HP and so on). For damage dealt, the horde gets BP (blood points) and uses them in the break to gain levels.
The choice every break: strengthen the horde now or invest in the boss's skills for the final wave.
The zombies' job is to bite the hero down bit by bit, building up pressure from the horde, considering that every wave the hero upgrades their traps + damage + skills, and can also move between the shelves. Beating the Hero won't be easy, so we need to find the perfect combination of Balance and Fun.

### MetaProgression

The player collects resources in runs, which can be spent between runs on improving the hero, their skills, weapons, towers etc.
For example, the Engineer Workbench crafting system with the loot they've brought back.
Plus all sorts of skills, passive attributes, weapon and tower upgrades and **blueprints** for account LVLUP.
For Zombie mode everything is mirrored: for brains and trophies the zombies gain permanent useful skills and unlock combat styles, mutations and armour in the Mutation Lab.
We need to find a balance where the Hero levels up and gets stronger over time, and the Zombies get stronger too.

### Power balance and matchmaking

Upgrades primarily give **more loadout options**, not endless power.
- Every weapon, armour piece, mutation and unlocked star has a price in **power points**. The cooler the thing, the more it costs.
- Before a match both sides put together a loadout within **the same budget**, for example 100 points. A mighty Tesla-Gun will fit, but there'll be less left for everything else.
- **PVP matchmaking:** we look for an opponent with a close rating and close loadout power. Ratings are separate for Hero and Zombie.
- **PVE:** the bot gets a loadout worth as many points as the player's.
- We verify the points with bot vs bot matches: neither side should win noticeably more often.

## Level Design

- **Procedural Supermarkets**, with shelves of different goods that can act as barriers on the map: the rows are obstacles for the zombies, and you can also build traps and towers on the shelves.
- **Where the zombies come from:** a decently sized location, 6-8 entrances from different sides: windows, doors, ventilation, the storeroom, a hole in the roof and other unexpected places. Windows are boarded up by default, and zombies break them gradually. 2 entrances are open on the first wave, more later.
- **Order of work:** first generation with simple grey blocks (blockout), and only when it plays well do we lay styles on top. A style is a set of replacements "grey block → pretty prop" of the same size; it doesn't touch the mechanics.
- 3 styles of procedural supermarkets:
  - **Retro aesthetic**, 1970s grocery store, vintage shop, nostalgic consumer culture
  - **Cyberpunk aesthetic**, neon lights, holograms, digital displays, vertical neon signs, kanji typography, katakana signage, glowing lightboxes.
  - **Eco-futurism aesthetic**, a post-future where nature reclaimed the city, solarpunk, biophilic architecture, overgrown city, ruins of a futuristic metropolis.
  p.s. The work of creating these styles should be delegated in stage 2 to a subagent, who will generate the game props on top of the finished mechanics.
- **Where will the loot be?** We need to come up with interesting places for loot. In the post-apocalypse the shelves were cleaned out long ago and only scarce goods are left, so improvise and invent lots of different loot stashes that the player has to search for while defending against zombies and fighting them off at the same time.
- Note that we need **interesting procedural locations**, not just shelves one after another like in a library lol. We need unique terrain situations, for example a random generator of store shelves, which, by the way, can also deform or fall during the game. But there's always a path to the generator: if an aisle gets blocked, the zombies can break the obstacle.

## Multiplayer PVP

The first goal is to build the **MVP PVE**; only after an **approved PVE build** will we start building PVP mode with multiplayer.
Multiplayer, and therefore the database, comes after the MVP if we do it at all. First we need a working game, the **MVP PVE**, and only then will we think about how to let users in and set up matchmaking. For the MVP a local game is enough.
- **Database Supabase**: once we have a finished PVE build, the next stage is a production-ready build that we'll roll out on vercel, but first we'll need to create a database in supabase and set it up to work with the game in the WebGL build.
- **Multiplayer PVP** without rewriting the whole combat system: with a working PVE mechanic in hand, we plug two real users into the game, because we prepared the architecture for the future PVP mode in advance.

## Crossplatform controls

- Make a mobile version of the controls with multi-touch in mind, plus a PC version with wasd keys and a mouse.
- We need to work out the best key controls for the game, so that they're comfortable and intuitive.
- The horde needs two schemes: commander view (camera, pack selection, orders) and possession (controls like the Hero's).

# Assets

All assets are handmade, without third-party models.
Asset generation should be delegated to a subagent who is a professional designer.

## Models

6 character models in total: 1 human + 5 zombies (4 horde, 1 boss).
Plus models for locations, weapons, towers etc.

### Hero model

- 1 human, survival engineer, animations for melee and ranged combat, running, walking, repair.

### Zombie models

- Model 5 unique zombies and make animations for them.
- We need 5 game-ready lowpoly zombie models: Walking, Runner, Tank, Special, Boss
- For the Special, invent a unique mechanic: a new zombie unlike the others.

## Environment

Various objects, in various styles.

### Weapons

We also need to generate lowpoly models for weapons, towers and so on.
VFX for the skills are needed too.

### Style

Stylized isometric 3d, modern poster design, grainy gradient vibe.

### Crafting table

A proper engineer's desk with blueprints for every weapon. No overengineering and no stuffiness with a pile of text.

# Build Architecture

In Unity it's more important to separate:
- Game entities.
- Game mechanics.
- Visual assets.
- Game data and balance.
- Platform integrations.
- Builds and deployment.
I'd call it Modular Monolith + Vertical Slices.
And one more important principle: the architecture must let us add new mechanics without rewriting the ones that already work.
For example, later, **after the MVP**, **multiplayer** will appear, but right now the game must run beautifully locally.

```text
tower-defence/
│
├── Game/                           # Unity project
│   ├── Assets/
│   │   └── _Game/
│   │       ├── Scripts/
│   │       ├── Art/
│   │       ├── Audio/
│   │       ├── Prefabs/
│   │       ├── Scenes/
│   │       ├── Data/
│   │       ├── Settings/
│   │       └── Tests/
│   │
│   ├── Packages/
│   └── ProjectSettings/
│
├── Builds/                         # Local build exports
│   └── WebGL/
│
├── Deploy/
│   └── Web/                         # Vercel deployment root
│       ├── index.html
│       ├── Build/
│       ├── TemplateData/
│       └── vercel.json
│
├── Database/                        # Supabase: tables and access rules (SQL)
│
├── Docs/
│   ├── Architecture.md
│   ├── GameDesign.md
│   ├── Database.md
│   └── BuildAndRelease.md
│
├── .gitignore
├── .gitattributes
└── README.md
```

I'd separate the Unity project from the finished WebGL build altogether.

Game/ — the source project you open in Unity.

Builds/ — temporary build results. They must not end up in Unity Assets or get mixed with the sources.

Deploy/Web/ — the finished static version of the game that Vercel serves to users.

This way Vercel doesn't need to know that the Unity Editor, C# sources or Blender models exist at all.

## Unity Architecture

```text
Game/Assets/
│
├── _Game/                          # everything that's ours
│   │
│   ├── Scripts/
│   │   ├── App/                    # game launch, screen transitions
│   │   ├── Shared/                 # common bits: events, interfaces, utilities
│   │   │
│   │   ├── Entities/               # WHO and WHAT is in the game
│   │   │   ├── Hero/
│   │   │   ├── Zombie/             # one codebase for 4 types + Boss
│   │   │   ├── Generator/
│   │   │   ├── Tower/              # towers and traps
│   │   │   ├── Weapon/
│   │   │   ├── Skill/
│   │   │   └── Loot/
│   │   │
│   │   ├── Features/               # WHAT HAPPENS in the game
│   │   │   ├── Match/              # MatchConfig, rules, victory and defeat
│   │   │   ├── SideControl/
│   │   │   │   ├── Commands/       # shared commands for player and bot
│   │   │   │   ├── Human/          # player controls: Hero and Horde
│   │   │   │   └── Bots/           # AI: Hero and Horde
│   │   │   ├── Horde/              # deck, orders, possession
│   │   │   ├── Waves/              # waves and the final wave
│   │   │   ├── Combat/
│   │   │   ├── Building/
│   │   │   ├── Looting/
│   │   │   ├── LevelGeneration/
│   │   │   ├── WaveProgression/    # XP, BP, upgrades within a run
│   │   │   ├── MetaProgression/    # account, stars, power points
│   │   │   └── Crafting/           # Workbench and Mutation Lab
│   │   │
│   │   ├── Presentation/           # WHAT YOU SEE: UI, camera, effects, sound
│   │   │
│   │   ├── Infrastructure/
│   │   │   ├── Save/               # local for now, Supabase in stage 4
│   │   │   └── Network/            # arrives in stage 4
│   │   │
│   │   └── Platform/
│   │       └── WebGL/
│   │
│   ├── Data/                       # numbers and balance (ScriptableObjects)
│   │   ├── Heroes/
│   │   ├── Zombies/
│   │   ├── Towers/
│   │   ├── Weapons/
│   │   ├── Skills/
│   │   ├── Recipes/
│   │   ├── Waves/
│   │   └── LevelThemes/            # Blockout, Retro, Cyberpunk, EcoFuturism
│   │
│   ├── Art/                        # sources: models, textures, animations
│   │   ├── Characters/
│   │   │   ├── Hero/
│   │   │   └── Zombies/            # Walking, Runner, Tank, Special, Boss
│   │   ├── Environment/            # Blockout, Retro, Cyberpunk, EcoFuturism
│   │   ├── Defenses/
│   │   ├── Weapons/
│   │   ├── VFX/
│   │   └── UI/
│   │
│   ├── Prefabs/                    # assembled objects, ready for the game
│   │   ├── Characters/
│   │   ├── Environment/
│   │   ├── Defenses/
│   │   ├── Weapons/
│   │   ├── Loot/
│   │   ├── VFX/
│   │   └── UI/
│   │
│   ├── Audio/
│   ├── Scenes/                     # Boot, MainMenu, Match
│   ├── Settings/
│   └── Tests/
│
└── ThirdParty/                     # other people's assets, we don't edit anything inside
```

How not to get lost, 5 questions:
- Is it a **who or a what**? → *Entities*
- Is it an **action or a rule**? → *Features*
- Is it a **number**? → *Data*
- Is it a **picture, model, sound**? → *Art* / *Audio*
- Is it an **assembled object** you can drop into a scene? → *Prefabs*

Example, where the Runner lives:
- code: `Scripts/Entities/Zombie/` (shared by all zombies)
- HP, speed, price: `Data/Zombies/Runner`
- model: `Art/Characters/Zombies/Runner/`
- finished zombie: `Prefabs/Characters/Zombies/Runner`

A new zombie type = new data + model + prefab. We don't rewrite combat code that already works.

Why are *Art* and *Prefabs* separate?
- *Art* — source visual resources.
- *Prefabs* — finished game objects with components, colliders, settings and behaviour.
- For example, one zombie model can be used in several Prefab Variants: regular, fast, armoured. The model itself isn't duplicated.

Dependency rules:
- Entities and Features know nothing about Presentation, Network and Supabase.
- Presentation only listens to events and shows them.
- Each large section of Scripts is in its own assembly (asmdef), so that Unity catches violations by itself.

## Saves and database

We lay the foundation right away and bring up the database itself in stage 4:
- **Stage 1:** local saves through a common interface (`ISaveStorage`). A save has a version number.
- **Stage 3:** saves are verified, the Supabase table schema is ready in `Database/`.
- **Stage 4:** we bring up Supabase and plug it in instead of the local storage. The game code doesn't change.

Tables:

| Table | What it stores |
|---|---|
| profiles | username, account level for Hero and for Zombie |
| wallets | scrap, brains |
| inventory | rare items, trophies, crafted weapons and armour |
| unlocks | unlocked skills, types, blueprints and star maximum |
| loadouts | saved Hero loadouts and horde decks |
| stats | wins, losses and rating, separately for Hero and for Zombie |
| matches | history: who played, who won, seed, duration, game version |

Parts, XP and BP aren't written to the database; they live only inside a match.
Security: a player reads and changes only their own data. Wins, rating and resources are written by the server, not by the game in the browser, otherwise they're easy to fake.

# Working with subagents

The main chat holds the core and makes the decisions. A subagent gets a short brief, works in its own folder and returns a short report, to keep the main chat's context lean.

**Can be delegated once the mechanics already work:**
- [ ] 3 store styles, one style at a time (`Art/Environment/`, `Data/LevelThemes/`)
- [ ] Weapons and recipes for the Workbench and Mutation Lab (`Data/Recipes/`, `Data/Weapons/`)
- [ ] Effects and sound (`Art/VFX/`, `Audio/`)
- [ ] UI look (`Art/UI/`)
- [ ] Running bot vs bot matches and a balance report
- [ ] Checking the build against a checklist: finds bugs, but doesn't fix them

**Not delegated:** architecture, match rules, commands, bots, map generation.

Rule: two agents never edit the same scene or the same prefab at the same time.

# Roadmap

We do **1 stage per request**; stage 4 is big, so we split it into 4 requests. Right now the main thing is to put together a working prototype you can play locally.
At the end of each stage the agent gives an honest list: **what works, what doesn't, what hasn't been verified, what's next**.

1. [ ] **Core Mechanics** = everything works on placeholders
    - [ ] Put together the Architecture, MatchConfig, shared commands for player and bot
    - [ ] Generator, victory and defeat
    - [ ] Hero: movement, combat, building, loot
    - [ ] Zombie: horde, deck, orders, possession, Boss
    - [ ] Bots for both sides
    - [ ] 8 waves, breaks, the final wave
    - [ ] Procedural store made of blocks, boarded-up entrances, seed
    - [ ] WaveProgression (XP, BP) and MetaProgression (stars, power points)
    - [ ] Resources, Workbench and Mutation Lab mechanics (1-2 test recipes each)
    - [ ] Local saves
    - [ ] Simple Game UI and a debug menu (skip wave, grant resources)
    - [ ] A trial Windows build opens in the browser

2. [ ] **Content** = filling the game world
    - [ ] 6 models with animations
    - [ ] Hero: 3 skills, 4 towers, all with 3 levels
    - [ ] Zombie: 4 horde types and 1 Boss, 3 skills each
    - [ ] The unique final wave mechanic
    - [ ] A variety of weapons for the Crafting System, armour and mutations for the horde
    - [ ] 3 store styles (subagent)
    - [ ] Loot stashes, effects, sound

3. [ ] **Game Ready MVP PVE BUILD**
    - [ ] For both sides you can go the whole way: menu → match → victory/defeat → menu
    - [ ] No compile errors and no console errors
    - [ ] Tutorial, pause (PVE only), restart
    - [ ] Controls on PC and on the phone
    - [ ] Balance verified with bot vs bot matches
    - [ ] The game doesn't lag with 60 zombies on screen
    - [ ] Progress is kept after a restart, the database schema is ready
    - [ ] **PVE Build approved by the admin**, only then can stage 4 begin

4. [ ] **Multiplayer PVP, database, Vercel deploy**
    - [ ] 4.1 Network battle: two browser windows, join by code. Splitscreen or two windows for PVP Debug
    - [ ] 4.2 Supabase: registration, stats, inventory, resources, *guest mode* for fast pve without registration.
    - [ ] 4.3 PVP Matchmaking. No opponent found = play against a bot. Opponent left = a bot finishes the match for their side
    - [ ] 4.4 Production WebGL build up to 50 MB and deployment to Vercel

5. [ ] **Trailer**
    - [ ] Footages, etc.
    - [ ] AAA Storytelling Trailer, with core mechanics and features
    - [ ] Carousel threads (we need to pick suitable videos and descriptions for each slide)

## Stage 4. Multiplayer PVP WebGL Build Deploy.

We do simple web: deploy an already finished build to vercel, with a working database and PVP.

But first we need to put together a working local MVP PVE, and only after the admin has checked the build can we move on to PVP and the vercel release.

Who is responsible for what:
- **Vercel** serves the game.
- **Supabase** stores accounts and progress.
- **Unity Relay** carries the battle itself between players. One of the players' browsers can host the match, and their game checks all the commands.

### WebGL build

HTML + JavaScript + WebAssembly + game resources = WebGL build. The scheme is right.
1. Make the WebGL build in Unity into the `Builds/WebGL/` folder.
2. Check it locally in the browser.
3. Copy it to `Deploy/Web/`.
4. In `vercel.json` set the headers for compressed files (`Content-Encoding`), otherwise the game may not load.
5. Size: the target is up to 50 MB, the free Vercel limit is 100 MB.

P.S. We don't have the WEBGL software on the local computer yet, so for now we'll be making a Windows build for PC.

### Vercel

First we need to put the game together and pack it into a working build.
Then I can do the Vercel deployment by hand; prepare the build for production.
The MVP database can be built on supabase, with a simple registration (username, password), and then we'll store the user's win stats, inventory and resources (scrap, brains), keeping in mind that we'll have separate stats for playing Hero and Zombie.
Supabase usually expects an email, so username-only login needs separate thought: for example, the game itself turns the username into a technical email. The downside: password recovery by email won't work, so warn about it at registration.

## Stage 5. Trailer

After a successful Multiplayer PVP deployment on vercel, we can move on to the next step = creating a trailer for our game.
At the start we'll need some epic Storytelling backstory, showing how everything gradually slides into the zombie apocalypse and the player starts defending against zombies.
Ofc we need to show off what's special about playing as the zombies.
In total we'll have 2 video results:
1. AAA Storytelling trailer
2. Carousel threads: a cut of the shots we used in the trailer, with a text explanation of each killer-feature mechanic.

### AAA Storytelling Trailer

An epic trailer with a backstory and a gradual reveal of the game's mechanics.
Where to make it: we shoot gameplay and scenes right in Unity (Timeline + Cinemachine + Recorder) with our Assets, and edit in any video editor. Blender is needed only if there aren't enough animations for the Storytelling; Three.js isn't needed.

### Carousel

A carousel of several videos with the main mechanics, so that you can swipe through the thread and immediately see a video of the mechanic + an explanation of the killer feature.
We can reuse the footage from the AAA Storytelling Trailer, split into solo shot + description.

### After Effects

Not needed for the game itself: we do UI and post-processing in Unity. It'll only come in handy for titles and text overlays in the trailer.

### Montage
- [ ] AAA Trailer
    - [ ] Footages
    - [ ] Music
    - [ ] Action packed transitions
    - [ ] Text overlays
    - [ ] Final cut
- [ ] Carousel
    - [ ] Footages
    - [ ] Music
    - [ ] Text overlays
