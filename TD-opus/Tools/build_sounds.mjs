import { relative } from 'node:path';
import { fileURLToPath } from 'node:url';
import { between, crackle, drive, filter, finish, gain, hit, make, midi, mix, noise, osc, reseed, reverb, rnd, save, shape, sum, throat } from './synth.mjs';

const folder = process.argv[2] || 'Assets/_Game/Audio', prefix = process.argv[3] || '';
const production = relative(folder, fileURLToPath(new URL('../Assets/_Game/Audio/', import.meta.url))) === '';
const recorded = new Set([
  'tower/nail', 'zap', 'tower/freeze', 'hero/saw',
  'zombie/groan', 'zombie/growl', 'zombie/screech', 'crash',
  'power_down', 'power_up', 'hit/flesh', 'hero/step',
  'zombie/die', 'hero/bow', 'hero/swing', 'zombie/attack',
  'hero/dash', 'tower/build', 'loot', 'generator/hit'
]);
const sounds = {};
/** A sound with a number of variants. The recipe gets the number of the variant. */
const add = (id, variants, recipe, peak = 0.9) => { sounds[id] = { variants, recipe, peak }; };

const slide = (a, b, seconds, power = 1) => t => a * (b / a) ** (Math.min(1, t / seconds) ** power);
const note = (n, seconds, kind = 'tri', fall = 0.25) => hit(osc(seconds, midi(n), kind), 0.004, fall);
const bell = (n, seconds, fall = 0.5) => sum([hit(osc(seconds, midi(n)), 0.002, fall)], [hit(osc(seconds, midi(n) * 2.76), 0.001, fall * 0.35), 0, 0.35], [hit(osc(seconds, midi(n) * 5.4), 0.001, fall * 0.15), 0, 0.15]);
const thump = (from, to, seconds, fall) => hit(osc(seconds, slide(from, to, seconds * 0.4, 0.5)), 0.002, fall);
const dust = (seconds, type, cut, q, attack, fall) => hit(filter(noise(seconds), type, cut, q), attack, fall);
/** Resonant metal: many partials without harmony. */
const metal = (base, seconds, fall, partials = [1, 1.48, 2.09, 2.83, 3.61, 4.77]) =>
  sum(...partials.map((k, i) => [hit(osc(seconds, base * k * between(0.99, 1.01)), 0.001, fall / (1 + i * 0.45)), 0, 1 / (1 + i * 0.6)]));
const splinter = (seconds, count, low, high) => {
  const parts = [];
  for (let i = 0; i < count; i++) parts.push([dust(0.06, 'band', between(low, high), 4, 0.001, between(0.006, 0.02)), (i / count) ** 1.5 * seconds, between(0.4, 1)]);
  return sum(...parts);
};

// ---- Interface

add('ui/tick', 1, () => sum([hit(osc(0.09, 1250), 0.001, 0.014)], [hit(osc(0.09, 2500), 0.001, 0.006), 0, 0.4]), 0.55);
add('ui/hover', 1, () => sum([dust(0.05, 'band', 3400, 2, 0.002, 0.008)], [hit(osc(0.05, 1900), 0.001, 0.008), 0, 0.3]), 0.16);
add('ui/click', 2, v => sum([dust(0.08, 'band', 2300 + v * 300, 3, 0.001, 0.008)], [thump(420, 180, 0.09, 0.022), 0, 0.8], [dust(0.05, 'high', 5000, 1, 0.001, 0.004), 0.028, 0.5]), 0.5);
add('ui/no', 1, () => sum([shape(filter(osc(0.11, 165, 'saw'), 'low', 900), [[0, 0], [0.005, 1], [0.09, 0.8], [0.11, 0]])], [shape(filter(osc(0.17, 123, 'saw'), 'low', 800), [[0, 0], [0.005, 1], [0.13, 0.8], [0.17, 0]]), 0.12]), 0.45);
add('ui/good', 1, () => reverb(sum([bell(76, 0.4, 0.12)], [bell(83, 0.6, 0.2), 0.085]), 0.7, 0.35, 0.4), 0.5);
add('ui/deal', 2, v => sum([shape(filter(noise(0.17), 'band', slide(900, 4200 + v * 500, 0.14), 1.6), [[0, 0], [0.09, 1], [0.17, 0]])], [dust(0.05, 'band', 1700, 2, 0.001, 0.009), 0.13, 1.3]), 0.5);
add('ui/card', 1, () => reverb(sum([dust(0.12, 'band', 1500, 1.5, 0.001, 0.02), 0, 1.2], [thump(260, 90, 0.2, 0.06)], [bell(69, 0.5, 0.18), 0.05, 0.6], [bell(76, 0.5, 0.2), 0.11, 0.6], [bell(81, 0.8, 0.3), 0.17, 0.7]), 0.8, 0.4, 0.5), 0.7);

// ---- Match

const siren = (seconds, low, high, rate) => filter(osc(seconds, t => mix(low, high, 0.5 - 0.5 * Math.cos(t * rate * Math.PI * 2)), 'saw'), 'band', 1100, 0.9);
add('wave_start', 1, () => reverb(sum([shape(siren(2, 300, 520, 0.75), [[0, 0], [0.12, 1], [1.4, 0.8], [2, 0]])], [thump(90, 38, 1.2, 0.35), 0, 1.4], [shape(filter(osc(1.6, 55, 'saw'), 'low', slide(200, 1400, 1.4)), [[0, 0], [0.1, 0.6], [1.6, 0]]), 0, 0.8]), 1.3, 0.6, 1), 0.85);
add('wave_end', 1, () => reverb(sum(...[57, 64, 69, 73, 76].map((n, i) => [hit(filter(osc(1.6, midi(n), 'saw'), 'low', 1900), 0.03, 0.55), i * 0.09, 0.5]), [bell(88, 1.4, 0.5), 0.45, 0.5]), 1.2, 0.5, 1), 0.7);
add('boss_wave', 1, () => {
  const horn = n => shape(drive(filter(sum([osc(2.4, midi(n), 'saw')], [osc(2.4, midi(n) * 1.008, 'saw')], [osc(2.4, midi(n) / 2, 'square'), 0, 0.7]), 'low', slide(300, 1700, 0.5)), 1.6), [[0, 0], [0.15, 1], [1.5, 0.8], [2.4, 0]]);
  return reverb(sum([horn(38)], [horn(39), 0, 0.6], [horn(45), 0, 0.6], [thump(75, 28, 2, 0.6), 0, 2], [dust(1.2, 'low', 500, 0.8, 0.002, 0.25)], [horn(37), 1.7, 1.1], [thump(70, 26, 2, 0.7), 1.7, 2]), 1.5, 0.7, 1.4);
});
add('win', 1, () => reverb(sum(...[[57, 0], [61, 0.14], [64, 0.28], [69, 0.42], [73, 0.7], [76, 0.7], [81, 0.7], [45, 0.7]].map(([n, at]) => [shape(filter(sum([osc(2, midi(n), 'saw')], [osc(2, midi(n) * 1.005, 'saw')]), 'low', 2300), [[0, 0], [0.02, 1], [at < 0.7 ? 0.2 : 1.3, 0.5], [at < 0.7 ? 0.5 : 2, 0]]), at, 0.4]), ...[88, 93, 97].map((n, i) => [bell(n, 1.2, 0.4), 0.9 + i * 0.12, 0.35])), 1.3, 0.55, 1.2));
add('lose', 1, () => reverb(sum(...[[57, 0], [56, 0.4], [53, 0.8], [51, 1.3], [39, 1.3]].map(([n, at]) => [shape(filter(osc(2.2, t => midi(n) * (1 - 0.012 * t + 0.004 * Math.sin(t * 30)), 'saw'), 'low', slide(1500, 280, 2)), [[0, 0], [0.04, 1], [0.6, 0.6], [2.2, 0]]), at, 0.6]), [thump(80, 25, 1.6, 0.6), 1.3, 1.6]), 1.5, 0.7, 1.4));
add('level_up', 1, () => reverb(sum(...[69, 73, 76, 81, 85].map((n, i) => [sum([bell(n, 0.9, 0.3)], [hit(filter(osc(0.9, midi(n), 'pulse'), 'low', 3000), 0.004, 0.16), 0, 0.4]), i * 0.065, 0.6]), [shape(filter(noise(0.6), 'high', 6000), [[0, 0], [0.3, 0.25], [0.6, 0]]), 0.1]), 1, 0.5, 0.8), 0.75);
add('power_down', 1, () => reverb(sum([shape(filter(osc(2.4, slide(220, 24, 2.2, 0.8), 'saw'), 'low', slide(2400, 90, 2.2)), [[0, 0], [0.01, 1], [1.8, 0.7], [2.4, 0]])], [hit(crackle(1, 900), 0.002, 0.25), 0, 1.2], [thump(120, 30, 1, 0.3), 0, 1.3], [metal(180, 1, 0.3), 0.02, 0.4]), 1.4, 0.6, 1.2));
add('power_up', 1, () => reverb(sum([shape(filter(osc(1.9, slide(28, 200, 1.5, 1.4), 'saw'), 'low', slide(120, 2600, 1.6)), [[0, 0], [0.2, 0.8], [1.5, 1], [1.9, 0]])], [hit(crackle(0.5, 700), 0.002, 0.12), 1.3], [bell(69, 1, 0.4), 1.45, 0.7], [bell(76, 1, 0.4), 1.52, 0.7], [bell(81, 1.2, 0.5), 1.59, 0.7]), 1.2, 0.5, 1));
add('possess', 1, () => reverb(sum([shape(filter(noise(0.9), 'band', slide(300, 3400, 0.7), 5), [[0, 0], [0.6, 1], [0.9, 0]])], [shape(osc(0.9, slide(60, 240, 0.8), 'saw'), [[0, 0], [0.6, 0.4], [0.9, 0]])], [thump(140, 36, 0.7, 0.2), 0.68, 1.6], [shape(throat(0.6, slide(90, 60, 0.5), () => [420, 950, 2400], 0.7, 0.4), [[0, 0], [0.1, 1], [0.6, 0]]), 0.7, 1.2]), 1.2, 0.5, 0.8), 0.85);
add('release', 1, () => reverb(sum([shape(filter(noise(0.6), 'band', slide(2800, 260, 0.55), 5), [[0, 0], [0.05, 1], [0.6, 0]])], [hit(osc(0.6, slide(260, 70, 0.5), 'tri'), 0.01, 0.2), 0, 0.5]), 1, 0.45, 0.6), 0.6);

// ---- Hero

add('hero/step', 4, v => sum([dust(0.12, 'low', 700 + v * 110, 1, 0.002, 0.018)], [thump(130 + v * 8, 70, 0.1, 0.022), 0, 0.8], [dust(0.06, 'band', 3000 + v * 200, 1.5, 0.004, 0.01), 0.022, 0.35]), 0.6);
add('hero/swing', 3, v => shape(filter(noise(0.24), 'band', t => 700 + 2600 * Math.sin(Math.min(1, t / 0.2) * Math.PI) * (1 + v * 0.12), 2.2), [[0, 0], [0.09, 1], [0.24, 0]]), 0.65);
add('hero/saw', 2, v => shape(drive(filter(sum([osc(0.4, t => 95 + v * 6 + 22 * Math.sin(t * 40), 'saw')], [osc(0.4, t => 190 + 40 * Math.sin(t * 57), 'square'), 0, 0.5], [noise(0.4), 0, 0.35]), 'band', 1500, 0.7), 3), [[0, 0], [0.03, 1], [0.32, 0.9], [0.4, 0]]), 0.62);
add('hero/bow', 3, v => sum([hit(osc(0.2, slide(260 + v * 20, 150, 0.1), 'saw'), 0.001, 0.028)], [dust(0.1, 'high', 2400, 1, 0.001, 0.012), 0, 0.9], [shape(filter(noise(0.22), 'band', slide(3800, 1500, 0.2), 3), [[0, 0], [0.03, 0.8], [0.22, 0]]), 0.01]), 0.7);
add('hero/vinyl', 2, v => sum([shape(osc(0.34, t => 520 + 200 * Math.sin(t * 95 + v), 'tri'), [[0, 0], [0.01, 0.7], [0.34, 0]])], [shape(filter(noise(0.3), 'band', t => 2600 + 1400 * Math.sin(t * 95), 4), [[0, 0], [0.02, 1], [0.3, 0]])], [thump(200, 80, 0.1, 0.03)]), 0.7);
add('hero/throw', 2, v => shape(filter(noise(0.42), 'band', t => 700 + 500 * Math.sin(t * (75 + v * 8)) + 900 * Math.sin(t / 0.42 * Math.PI), 2.4), [[0, 0], [0.1, 1], [0.42, 0]]), 0.75);
add('hero/dash', 2, v => sum([shape(filter(noise(0.32), 'band', slide(500 + v * 80, 2600, 0.25), 1.3), [[0, 0], [0.06, 1], [0.32, 0]])], [thump(150, 60, 0.12, 0.035), 0, 0.9]), 0.65);
add('hero/hurt', 3, v => sum([shape(throat(0.26, slide(210 - v * 18, 130, 0.24), t => [mix(760, 500, t * 4), 1250, 2600], 0.25, 0.22), [[0, 0], [0.02, 1], [0.26, 0]]), 0, 1.4], [thump(180, 60, 0.14, 0.04)], [dust(0.08, 'low', 1300, 1, 0.001, 0.015)]), 0.75);
add('hero/heal', 1, () => reverb(sum(...[72, 76, 79, 84].map((n, i) => [hit(osc(0.6, midi(n)), 0.03, 0.2), i * 0.05, 0.5]), [shape(filter(noise(0.4), 'high', 7000), [[0, 0], [0.2, 0.12], [0.4, 0]])]), 0.9, 0.5, 0.5), 0.55);

add('skill/whirl', 1, () => reverb(sum(...[0, 0.33, 0.66, 1, 1.33, 1.66].map((at, i) => [shape(filter(noise(0.34), 'band', slide(500 + i * 40, 2300 + i * 90, 0.3), 1.6), [[0, 0], [0.14, 1], [0.34, 0]]), at, 0.9]), [metal(1500, 0.5, 0.12), 0, 0.35]), 0.6, 0.2, 0.3), 0.75);
add('skill/repair', 1, () => reverb(sum(...[0, 0.11, 0.22, 0.33].map((at, i) => [metal(760 + i * 60, 0.09, 0.02), at, 0.7]), [thump(150, 60, 0.25, 0.07), 0.45, 1], [bell(76, 0.8, 0.3), 0.46, 0.6], [bell(83, 0.9, 0.35), 0.58, 0.6]), 0.8, 0.3, 0.35), 0.8);
add('skill/rocket_cart', 1, () => reverb(sum([shape(filter(noise(1.5), 'low', t => 700 + 3600 * Math.exp(-t * 2.4)), [[0, 0], [0.03, 1], [0.9, 0.7], [1.5, 0]])], [shape(osc(1.5, slide(180, 60, 1.2), 'saw'), [[0, 0], [0.03, 0.5], [1.5, 0]])], [thump(130, 32, 0.8, 0.22), 0, 1.5], [shape(gain(metal(410, 1.4, 1), 0.3), [[0, 0], [0.1, 0.4], [1.4, 0]])]), 1.1, 0.35, 0.6));

// ---- Hits

add('hit/flesh', 4, v => sum([dust(0.16, 'low', 900 + v * 160, 1.2, 0.001, 0.024)], [thump(170 - v * 12, 55, 0.14, 0.034)], [dust(0.12, 'band', between(1400, 2300), 5, 0.004, 0.018), 0.012, 0.6]), 0.8);
add('hit/metal', 3, v => reverb(sum([metal(340 + v * 70, 0.5, 0.09)], [dust(0.06, 'high', 3000, 1, 0.001, 0.01), 0, 0.9], [thump(150, 70, 0.1, 0.03), 0, 0.8]), 0.6, 0.2, 0.2), 0.7);
add('hit/wood', 3, v => sum([hit(filter(noise(0.14), 'band', 420 + v * 70, 5), 0.001, 0.024), 0, 2.4], [thump(210 + v * 14, 95, 0.12, 0.028)], [splinter(0.05, 4, 1500, 3600), 0.01, 0.4]), 0.75);

// ---- Zombies

const moan = (v, seconds, base, rough) => {
  const bend = between(0.75, 0.95), open = between(0.2, 0.6);
  return shape(throat(seconds, t => base * (1 + 0.22 * Math.sin(t / seconds * Math.PI)) * mix(1, bend, t / seconds) * (1 + 0.02 * Math.sin(t * 27)),
    t => [mix(330, 640, open * Math.sin(t / seconds * Math.PI)), mix(780, 1150, open), 2300], rough, 0.25), [[0, 0], [seconds * 0.25, 1], [seconds * 0.7, 0.7], [seconds, 0]]);
};
add('zombie/groan', 5, v => reverb(moan(v, between(0.9, 1.4), 84 + v * 11, 0.45), 0.8, 0.25, 0.3), 0.7);
add('zombie/growl', 3, v => reverb(drive(sum([moan(v, 1.3, 46 + v * 5, 0.8)], [moan(v, 1.3, 62 + v * 4, 0.7), 0.03, 0.5]), 2), 1, 0.3, 0.4), 0.8);
add('zombie/attack', 4, v => shape(drive(throat(0.42, slide(125 + v * 16, 80, 0.4), t => [mix(420, 820, Math.sin(t / 0.42 * Math.PI)), 1300, 2500], 0.6, 0.45), 1.6), [[0, 0], [0.05, 1], [0.25, 0.8], [0.42, 0]]), 0.75);
add('zombie/die', 4, v => sum([shape(throat(0.7, slide(150 + v * 14, 55, 0.65), t => [mix(700, 320, t / 0.7), mix(1200, 760, t / 0.7), 2300], 0.6, 0.35), [[0, 0], [0.03, 1], [0.4, 0.6], [0.7, 0]])], [dust(0.25, 'low', 700, 2, 0.004, 0.05), 0.28, 0.8], [thump(110, 45, 0.2, 0.06), 0.34, 0.9]), 0.75);
add('zombie/die_big', 2, v => reverb(sum([shape(drive(throat(1.3, slide(82 - v * 8, 30, 1.2), t => [mix(560, 260, t / 1.3), 850, 2100], 0.9, 0.4), 2), [[0, 0], [0.06, 1], [0.8, 0.7], [1.3, 0]])], [thump(85, 28, 0.8, 0.22), 0.85, 1.8], [dust(0.5, 'low', 420, 1, 0.003, 0.12), 0.85, 1.1]), 1.1, 0.4, 0.6));
add('zombie/screech', 2, v => reverb(drive(sum([shape(throat(0.95, t => 520 + 260 * Math.sin(t * 3.2) + 40 * Math.sin(t * 160), () => [1500 + v * 150, 2700, 3900], 0.7, 0.5), [[0, 0], [0.08, 1], [0.6, 0.9], [0.95, 0]])], [shape(filter(noise(0.9), 'band', slide(2200, 4800, 0.4), 3), [[0, 0], [0.1, 0.35], [0.9, 0]])]), 2.4), 1.1, 0.5, 0.7), 0.7);
add('zombie/roar', 3, v => reverb(drive(sum([shape(throat(1.3, t => (68 + v * 5) * (1 + 0.5 * Math.sin(Math.min(1, t / 0.9) * Math.PI)), t => [mix(380, 860, Math.sin(Math.min(1, t) * Math.PI)), 1250, 2600], 0.9, 0.5), [[0, 0], [0.12, 1], [0.8, 0.9], [1.3, 0]])], [shape(osc(1.3, t => 44 + 8 * Math.sin(t * 60), 'saw'), [[0, 0], [0.12, 0.35], [1.3, 0]])]), 2.2), 1.2, 0.45, 0.7));

// ---- World

add('slam', 2, v => reverb(sum([thump(120, 28, 0.9, 0.2), 0, 1.8], [dust(0.5, 'low', 900, 1, 0.001, 0.08)], [splinter(0.3, 9, 500, 2400), 0.03, 0.6]), 1.1, 0.35, 0.5));
add('boom', 3, v => reverb(drive(sum([thump(140 - v * 12, 24, 1.1, 0.26), 0, 1.8], [dust(1, 'low', slide(3800, 180, 0.6), 0.9, 0.001, 0.2), 0, 1.4], [crackle(0.8, t => 500 * Math.exp(-t * 4)), 0.06, 0.6]), 1.6), 1.2, 0.4, 0.8));
add('emp', 1, () => reverb(sum([shape(filter(osc(1, slide(1900, 60, 0.7), 'square'), 'low', slide(5000, 200, 0.7)), [[0, 0], [0.01, 1], [1, 0]])], [hit(crackle(0.9, 1400), 0.002, 0.25), 0, 1.2], [thump(100, 30, 0.8, 0.22), 0, 1.6]), 1.2, 0.5, 0.8), 0.85);
add('zap', 4, v => sum([hit(crackle(0.34, 3200 - v * 300), 0.001, 0.08), 0, 1.6], [hit(filter(osc(0.34, t => 110 + 900 * rnd() * Math.exp(-t * 6), 'saw'), 'high', 700), 0.001, 0.07), 0, 0.5], [dust(0.05, 'high', 3500, 1, 0.001, 0.008)]), 0.7);
add('gas', 1, () => shape(sum([filter(noise(1.3), 'band', t => 2400 + 700 * Math.sin(t * 9), 0.8)], [filter(noise(1.3), 'low', 420, 2), 0, 0.8]), [[0, 0], [0.06, 1], [0.4, 0.6], [1.3, 0]]), 0.55);
add('fire', 1, () => sum([shape(filter(noise(1.1), 'low', t => 600 + 1500 * Math.sin(Math.min(1, t / 0.7) * Math.PI)), [[0, 0], [0.12, 1], [0.5, 0.6], [1.1, 0]])], [crackle(1.1, 90), 0, 0.9]), 0.75);
add('crash', 2, v => {
  const parts = [[thump(110, 34, 0.7, 0.16), 0, 1.6], [dust(0.6, 'low', 1300, 0.8, 0.001, 0.1), 0, 1]];
  for (let i = 0; i < 16; i++) parts.push([metal(between(260, 1500), 0.4, between(0.03, 0.12)), (i / 16) ** 1.3 * 0.7, between(0.12, 0.4)]);
  return reverb(sum(...parts), 1.1, 0.35, 0.5);
});
add('wood_break', 3, v => reverb(sum([splinter(0.24, 14, 700, 4200), 0, 1], [thump(190, 60, 0.25, 0.06)], [hit(filter(noise(0.3), 'band', 520 + v * 60, 3), 0.001, 0.05), 0, 1.6]), 0.8, 0.25, 0.3), 0.85);

add('loot', 3, v => sum(...[0, 0.05, 0.11, 0.15].map(at => [metal(between(1300, 2600), 0.16, 0.025), at + between(0, 0.02), 0.4]), [dust(0.2, 'band', 1700, 1.4, 0.03, 0.05), 0, 0.8], [bell(76 + v * 2, 0.4, 0.12), 0.15, 0.5]), 0.6);
add('rare', 1, () => reverb(sum(...[76, 80, 83, 88, 92, 95].map((n, i) => [bell(n, 1, 0.35), i * 0.07, 0.5]), [shape(filter(noise(0.9), 'high', 7500), [[0, 0], [0.4, 0.2], [0.9, 0]])]), 1.2, 0.6, 1), 0.75);
add('core', 1, () => reverb(sum([shape(osc(0.9, t => midi(57) + 60 * Math.sin(t * 50) * Math.exp(-t * 3), 'saw'), [[0, 0], [0.05, 0.5], [0.9, 0]])], [bell(64, 0.9, 0.3), 0, 0.8], [bell(71, 0.9, 0.35), 0.1, 0.8], [hit(crackle(0.4, 600), 0.002, 0.12), 0, 0.6]), 1, 0.5, 0.6), 0.75);

// ---- Towers

add('tower/build', 2, v => sum(...[0, 0.11, 0.22].map((at, i) => [sum([metal(720 + i * 60 + v * 50, 0.14, 0.02), 0, 0.5], [thump(210, 90, 0.1, 0.025), 0, 0.9], [dust(0.04, 'high', 2500, 1, 0.001, 0.006), 0, 0.7]), at]), [shape(filter(osc(0.22, slide(240, 520, 0.2), 'saw'), 'band', 1500, 1), [[0, 0], [0.03, 0.4], [0.22, 0]]), 0.33]), 0.75);
add('tower/upgrade', 1, () => reverb(sum([shape(filter(osc(0.4, slide(180, 760, 0.36), 'saw'), 'band', 1700, 1), [[0, 0], [0.05, 0.6], [0.4, 0]])], [metal(660, 0.4, 0.06), 0.36, 0.7], [thump(170, 60, 0.2, 0.05), 0.36], ...[69, 76, 81].map((n, i) => [bell(n, 0.8, 0.25), 0.4 + i * 0.06, 0.6])), 0.9, 0.4, 0.5), 0.8);
add('tower/nail', 3, v => sum([dust(0.06, 'high', 1800 + v * 200, 1, 0.001, 0.009)], [thump(320 + v * 25, 110, 0.08, 0.016)], [hit(osc(0.06, 2600 + v * 180), 0.001, 0.008), 0, 0.3]), 0.6);
add('tower/spikes', 2, v => sum([metal(900 + v * 120, 0.2, 0.035)], [dust(0.06, 'high', 3000, 1, 0.001, 0.012), 0, 1], [thump(190, 70, 0.12, 0.04), 0, 0.9]), 0.7);
add('tower/freeze', 2, v => sum([shape(filter(noise(0.55), 'band', slide(5200, 2600, 0.5), 1.2), [[0, 0], [0.04, 0.9], [0.55, 0]])], ...[0, 0.05, 0.12].map(at => [bell(96 + v + between(0, 6), 0.3, 0.07), at, 0.25])), 0.5);
add('tower/hijack', 1, () => reverb(sum(...[0, 0.08, 0.16, 0.24, 0.32].map((at, i) => [hit(osc(0.1, 300 + (i * 377) % 900, 'square'), 0.001, 0.03), at, 0.5]), [hit(crackle(0.7, 1200), 0.002, 0.2), 0, 1], [shape(filter(osc(0.8, slide(500, 70, 0.7), 'saw'), 'low', 1600), [[0, 0], [0.05, 0.7], [0.8, 0]]), 0.05]), 1, 0.4, 0.5), 0.75);

let made = 0;
Object.entries(sounds).forEach(([id, { variants, recipe, peak }], index) => {
  if (!id.startsWith(prefix) || (production && recorded.has(id))) return;
  for (let v = 0; v < variants; v++) {
    reseed(index * 17 + v + 1);
    save(`${folder}/${id}${v > 0 ? '_' + (v + 1) : ''}.wav`, [finish(recipe(v), peak)]);
    made++;
  }
});
console.log(`${made} sounds`);
