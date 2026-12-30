# Design

## Goal

- The hero wins by killing the Director and surviving to the end of the fifth wave.
- The hero loses if they die or the generator is destroyed.
- 5 waves: 8/12/16/20/24 hordes before bonuses. Timers 55/75/95/115/135 s. Clearing a wave ends it early. The finale requires a dead Director; if the Director is still alive after the timer, the generator loses health. There are 30 s breaks between waves. Before the first wave there are 25 s of preparation, plus another 40 s with the tutorial on.
- On the fourth wave the zombie health multiplier is ×1.45. On the fifth it's ×1.23, with horde size at ×0.65 of the base: 5 Walkers, 3 Runners, 1 Brute or 2 Conductors.

## What makes the game different

- **Shelves are a weapon.** The Ram and the Rocket Cart knock them over, neighbours fall like dominoes and crush both the hero and the horde. The rubble changes the paths.
- **Cart scoop.** One hit per ride. The Director takes damage but isn't grabbed or stunned by the scoop. The cart carries the Brute along with everyone else; in the explosion the Brute keeps their knockback resistance. Possession is kept: body control is locked until drop-off, but you can leave the body. At the end of a wave or match the ride is cancelled without an extra explosion.
- **Maze store.** A 32×24 hall with narrow aisles and forks, no dead ends and no free loop along the walls.
- **Towers on shelves.** They shoot over the rows and claws can't reach them, but the tower dies with its shelf. Spikes go on the floor only. Towers grow to level 3 by themselves from kills.
- **Pillars.** Three on different sides, 3.5–5 cells from the centre of the generator, and five random ones from 10 cells out. The margin from the edge of the hall is two cells, and between pillars at least four. One shooting tower can be placed on the pillar itself. A pillar survives the Ram and falling shelves. Under Siege the horde skips such a tower and goes for other targets. A Conductor in range can hijack or cut the power to the tower, and in a blackout it needs the fuse nearby.
- **The Director.** 1500 base HP, ×1.23 on the fifth wave = 1845 before horde bonuses.
- **The horde searches, it doesn't know.** Zombies follow scent, noise and sight.
- **Sprouts.** Corpses can sprout. Burn them before they get up.
- **Blackout.** In the second part of the finale the Director rips out the fuse. The lights go out, and towers only work near the fuse. The hero returns it to the generator. An ordinary zombie picks it up automatically and can carry it out through an open entrance. The Director doesn't carry it.

## Horde tactics and the hero's answer

| Horde | Answer |
|---|---|
| Hunt (looks for the engineer) | Whirl, a dash through a shelf, a change of route |
| Siege (breaks buildings) | towers by the generator, Repair, Rocket Cart |
| Hordes from several doors | red arrows show the doors in advance, each has its own queue |
| Living shield of Walkers | a falling shelf breaks through; the shield is short and slows them down |
| Runner's leap | dash on the wind-up, Freezer |
| Brute's Ram | lure them into a wall: they'll stun themselves |
| Tower hijack | kill the Conductor, cut the cable or yank it out with Repair (R) |
| Guard Walker | get around the shield, drop a shelf, tear the shield off with Whirl |
| Rollerblade Runner | force them to turn |

## Hero skills

| | What it does |
|---|---|
| Whirl (Q) | spins with the weapon and hits everyone around, tears off shields and helmets; 2★ pulls zombies in, 3★ throws them back and stuns at the end |
| Rocket Cart (E) | the hero is invulnerable, scoops up the zombies ahead and blows them up where the cart stops; a dash ends the ride at once. 2★ fire trail, 3★ a second ride within 3 seconds |
| Repair (R) | fixes towers and the generator, yanks out cables; 2★ heals the hero, 3★ overclocks towers |

Zombie skills fire automatically. The commander chooses who to send, through which door and with which order. During possession, active skills are on Q, E, R; passive ones are marked "Auto".

In the horde menu, clicking a type on the left opens its stats and upgrades. Hold LMB and drag one card onto another to swap them. Esc, or releasing outside the slots, cancels the swap. Stars and mutations stay with the type. The Director opens separately and doesn't take a slot.

For the engineer, HP, dash readiness and parts are shown at the top left. Weapons, skills and building are at the bottom.

A star always gives a new property, not just numbers. Full tables of stars, mods and passives: `pravki-plan-v2.md`.

## Controlling the horde

- 1 2 3 4 pick a zombie card, Q is the Hunt order, E is the Siege order, WASD moves the camera.
- A new wave copies the placement from the start of the previous one. Clicking a queue icon returns one waiting horde; "Reset placement" returns all waiting ones at once. A horde that has started coming out comes out in full, and the door cooldown is kept. Resetting a non-empty queue restarts the reserve timer.
- When the break runs out, the reserve lines up at the entrances by itself. If the wave was started early with Enter, the reserve stays, but after 15 seconds of inactivity it comes out by itself.
- 2/3/5/7/9 entrances are open. They work in parallel; the first readiness of doors with neighbouring numbers is offset by 0.13 s. The interval between horde starts at one door is 5 s, between zombies within a horde 0.5 s, rounded to the simulation step.

## Levels in a match

- After waves 1–4 both sides get one level and three upgrades each at the same time. By the finale you can take 12 upgrades. Nothing is dealt before the first wave or after the finale. There are no experience points in a match.
- Picks go in turn: you take one card, then see the next three. When a wave starts, early start included, each skipped pick is drawn at random from its own deal.
- Usually the three cards are two skill or type upgrades and one passive. Upgrade subjects don't repeat within the three. If there are few options, the deal shrinks; if they run out, the pick closes. Skill mods become available once the skill is learned.
- Weights within a group: star 3.5, learning a skill 2.2, mod 1. A star is only available below the loadout cap. Weight doesn't guarantee a drop.
- Hero cards cover skills and passives; horde cards cover zombie types, their skills, the Director and Reinforcements (+1 horde per wave).
- The bot picks from the same kind of random cards.
- All skills start at 1★. The cap (up to 3★) is unlocked in the main menu.

## Resources

| | Where from | What for |
|---|---|---|
| Parts | stashes (open by themselves if you stand nearby), burning sprouts | towers and repairs in the match; spent parts become scrap |
| Account XP | match result | side level, unlocks stars and recipes |
| Scrap, brains | match result | recipes and unlocking stars |
| Finds | 1 for a hero victory, 25% chance of a second for killing the Director | hero recipes |
| Trophies | 1 for a horde victory, 25% chance of a second if the hero dies | mutations |

On defeat: 5 XP for each completed wave, 25% of the currency and 0 new items, even if the Director is already dead. Old items are kept. Ordinary zombies and towers drop no items.

The bonus is rolled once, when the match ends. If the generator is destroyed but the hero is alive, the horde gets only one trophy. If the hero and the generator fall at the same moment, the horde has a chance at a second one. The maximum is two items. Leaving before the end of the match gives no rewards.

Between waves the hero recovers 35% of maximum health, up to the maximum. This recovery doesn't affect the generator.

## Power points

100 per side: gear, mutations, star caps. The bot gets a loadout worth as many points as the player spent. All four types in the horde's deck are different.

Balance goals, measurements and history: `balance.md`.
