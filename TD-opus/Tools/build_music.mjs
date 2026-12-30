import { relative } from 'node:path';
import { fileURLToPath } from 'node:url';
import { SR, crackle, drive, filter, finish, hit, make, midi, noise, osc, reseed, reverb, rnd, save, shape } from './synth.mjs';

const folder = process.argv[2] || 'AgentBackup/GeneratedMusic';
if (relative(folder, fileURLToPath(new URL('../Assets/_Game/Audio/', import.meta.url))) === '') {
  throw new Error('Choose a separate output folder to preserve the recorded soundtrack.');
}

/** A loop of a number of bars. Parts put sounds on beats, left and right are apart. */
function track(id, bpm, bars, peak, compose, room = 1.2, wet = 0.35) {
  reseed(id.length * 31);
  const beat = 60 / bpm, length = Math.round(bars * 4 * beat * SR);
  const dry = [new Float32Array(length), new Float32Array(length)], wetBus = [new Float32Array(length), new Float32Array(length)];
  /** at is in beats, pan is -1..1, send is the share for the room. */
  const put = (x, at, level = 1, pan = 0, send = 0.3) => {
    const from = Math.round(at * beat * SR), l = level * Math.min(1, 1 - pan), r = level * Math.min(1, 1 + pan);
    for (let i = 0; i < x.length; i++) {
      const k = (from + i) % length;
      dry[0][k] += x[i] * l; dry[1][k] += x[i] * r;
      wetBus[0][k] += x[i] * l * send; wetBus[1][k] += x[i] * r * send;
    }
  };
  compose(put, beat, bars);
  const out = [0, 1].map(c => {
    const tail = reverb(wetBus[c], c ? room * 1.04 : room, 1, 0, true);
    return drive(make(length / SR, (t, i) => dry[c][i] + (tail[i] - wetBus[c][i]) * wet), 0.9);
  });
  let max = 0;
  for (const c of out) for (const v of c) max = Math.max(max, Math.abs(v));
  for (const c of out) for (let i = 0; i < c.length; i++) c[i] *= peak / max;
  save(`${folder}/${id}.wav`, out);
  console.log(id, (length / SR).toFixed(1) + ' s');
}

// ---- Instruments

const env = (x, a, s, r) => { const end = x.length / SR; return shape(x, [[0, 0], [a, 1], [Math.max(a + 0.001, end - r), s], [end, 0]]); };
/** Soft chord voice of two slightly different saws. */
const pad = (n, seconds, cut = 900) => {
  const a = osc(seconds, midi(n) * 1.003, 'saw', rnd()), b = osc(seconds, midi(n) * 0.997, 'saw', rnd());
  for (let i = 0; i < a.length; i++) a[i] = (a[i] + b[i]) * 0.5;
  return env(filter(a, 'low', t => cut * (1 + 0.35 * Math.sin(t * 0.9 + n)), 0.7), seconds * 0.3, 0.8, seconds * 0.35);
};
const bass = (n, seconds, cut = 520, q = 1.6) => env(filter(osc(seconds, midi(n), 'saw'), 'low', t => 90 + cut * Math.exp(-t * 7), q), 0.005, 0.7, 0.04);
const organ = (n, seconds) => env(make(seconds, t => {
  const w = midi(n) * t * Math.PI * 2, v = 0.004 * Math.sin(t * 36);
  return Math.sin(w + v * 8) * 0.6 + Math.sin(w * 2 + v * 14) * 0.3 + Math.sin(w * 3) * 0.16 + Math.sin(w * 4) * 0.08;
}), 0.012, 0.8, 0.06);
const vibes = (n, seconds = 1.8) => hit(make(seconds, t => (Math.sin(midi(n) * t * Math.PI * 2) + 0.28 * Math.sin(midi(n) * 4 * t * Math.PI * 2) * Math.exp(-t * 6)) * (1 + 0.25 * Math.sin(t * 34))), 0.003, seconds * 0.32);
const pluck = (n, seconds = 0.4, cut = 2600) => hit(filter(osc(seconds, midi(n), 'pulse'), 'low', t => 250 + cut * Math.exp(-t * 11), 1.4), 0.003, seconds * 0.4);
const lead = (n, seconds, cut = 2200) => env(filter(osc(seconds, t => midi(n) * (1 + 0.005 * Math.sin(t * 34) * Math.min(1, t * 4)), 'saw'), 'low', cut, 1.2), 0.02, 0.8, 0.08);
const kick = (power = 1) => drive(hit(osc(0.34, t => 44 + 130 * Math.exp(-t * 30)), 0.001, 0.1), 1 + power);
const snare = () => { const x = hit(filter(noise(0.24), 'high', 1300), 0.001, 0.055), y = hit(osc(0.24, t => 180 + 60 * Math.exp(-t * 40), 'tri'), 0.001, 0.04); for (let i = 0; i < x.length; i++) x[i] += y[i] * 0.9; return x; };
const hat = (fall = 0.016) => hit(filter(noise(0.12), 'high', 7600), 0.001, fall);
const brush = () => env(filter(noise(0.2), 'band', 3600, 0.7), 0.05, 0.3, 0.1);
const tom = n => hit(osc(0.5, t => midi(n) * (1 + 0.6 * Math.exp(-t * 22))), 0.002, 0.14);
const clank = f => { const x = make(0.4, () => 0); [1, 1.51, 2.27, 3.4].forEach((k, i) => { const p = hit(osc(0.4, f * k), 0.001, 0.09 / (1 + i * 0.4)); for (let j = 0; j < x.length; j++) x[j] += p[j] / (1 + i); }); return x; };

// ---- Menu: tired night shift music from the ceiling speaker, slightly wrong

track('music/menu', 84, 16, 0.8, (put, beat, bars) => {
  const chords = [[57, 60, 64, 67], [53, 57, 60, 64], [50, 57, 60, 65], [52, 56, 62, 65]];
  const roots = [33, 29, 38, 40];
  const tune = [[0, 76, 1.5], [1.5, 74, 0.5], [2, 72, 1], [3, 69, 1], [4, 72, 1.5], [5.5, 71, 0.5], [6, 69, 2], [8.5, 69, 0.5], [9, 72, 1], [10, 77, 1.5], [11.5, 76, 0.5], [12, 74, 1.5], [13.5, 71, 0.5], [14, 68, 2]];
  for (let bar = 0; bar < bars; bar++) {
    const c = chords[bar % 4], r = roots[bar % 4], at = bar * 4, late = bar >= 8;
    c.forEach((n, i) => put(pad(n, beat * 4.6, 620), at, 0.1, i % 2 ? 0.4 : -0.4, 0.5));
    // Bossa bass and an organ that answers off the beat.
    [[0, r], [1.5, r + 7], [2, r + 7], [3.5, r + 12]].forEach(([b, n]) => put(bass(n, beat * 0.9, 330), at + b, 0.42, 0, 0.05));
    [0.5, 1.5, 3].forEach(b => c.slice(1).forEach(n => put(organ(n, beat * 0.32), at + b, 0.07, 0.3, 0.4)));
    for (let k = 0; k < 8; k++) put(brush(), at + k * 0.5 + (k % 2 ? 0.06 : 0), k % 4 === 2 ? 0.16 : 0.07, -0.25, 0.2);
    [0, 2.5].forEach(b => put(kick(0), at + b, 0.3, 0, 0));
    [1, 3].forEach(b => put(hit(filter(noise(0.05), 'band', 1900, 5), 0.001, 0.012), at + b, 0.5, 0.2, 0.4));
    if (late && bar % 4 === 3) put(clank(330), at + 3.5, 0.06, -0.6, 1);
  }
  for (const start of [0, 32]) tune.forEach(([b, n, d]) => {
    put(vibes(n, 0.5 + d * beat * 1.6), start + b, 0.2, -0.15, 0.7);
    if (start) put(vibes(n - 12, 0.6 + d * beat), start + b, 0.09, 0.35, 0.7);
  });
  [[16, 81], [18, 79], [20, 77], [22, 76], [24, 74], [26, 77], [28, 76], [30, 80], [48, 84], [50, 81], [52, 81], [54, 77], [56, 77], [58, 74], [60, 76], [62, 68]].forEach(([b, n]) => put(vibes(n, 2.4), b, 0.13, 0.3, 0.9));
  put(filter(crackle(bars * 4 * beat, 26), 'high', 900), 0, 0.05, 0, 0);
}, 1.3, 0.5);

// ---- Preparation: empty aisles, a pulse and drops

track('music/calm', 92, 16, 0.72, (put, beat, bars) => {
  const roots = [33, 33, 36, 31], chords = [[57, 64, 71], [57, 60, 67], [55, 60, 64], [55, 59, 62]];
  for (let bar = 0; bar < bars; bar++) {
    const r = roots[(bar >> 1) % 4], c = chords[(bar >> 1) % 4], at = bar * 4;
    if (bar % 2 === 0) c.forEach((n, i) => put(pad(n, beat * 9, 720), at, 0.13, (i - 1) * 0.5, 0.7));
    for (let k = 0; k < 8; k++) put(bass(r + (k === 6 ? 7 : 0), beat * 0.4, 240 + 60 * Math.sin(bar)), at + k * 0.5, k % 4 ? 0.22 : 0.34, 0, 0.05);
    put(kick(0.2), at, 0.42, 0, 0.1);
    if (bar % 2) put(kick(0.2), at + 2.5, 0.3, 0, 0.1);
    if (bar >= 4) for (let k = 0; k < 4; k++) put(hat(0.012), at + k + 0.5, 0.09, k % 2 ? 0.4 : -0.4, 0.2);
    if (bar >= 8) [0.75, 1.75, 2.5, 3.25].forEach((b, i) => put(pluck(c[i % 3] + 12, 0.5, 1500), at + b, 0.11, i % 2 ? 0.55 : -0.55, 0.8));
    if (bar % 4 === 2) put(vibes(c[2] + 12, 2.6), at + 1, 0.16, 0.3, 1);
    if (bar % 4 === 3) { put(vibes(c[1] + 12, 2.6), at + 0.5, 0.13, -0.4, 1); put(clank(210), at + 3, 0.07, 0.7, 1); }
  }
}, 1.6, 0.6);

// ---- Fight: machines, a running bass and a stubborn riff

track('music/fight', 132, 16, 0.86, (put, beat, bars) => {
  const roots = [33, 33, 36, 31, 33, 33, 41, 40], riff = [0, 12, 0, 7, 0, 10, 0, 12, 0, 12, 3, 7, 0, 10, 7, 3];
  for (let bar = 0; bar < bars; bar++) {
    const r = roots[bar % 8], at = bar * 4, second = bar >= 8;
    for (let k = 0; k < 16; k++) {
      put(bass(r + (riff[k] >= 10 && k % 4 ? 12 : 0), beat * 0.22, 700 + 500 * Math.sin(bar * 0.8 + k * 0.2), 2.4), at + k * 0.25, k % 4 ? 0.24 : 0.36, 0, 0.04);
      put(hat(k % 4 === 2 ? 0.045 : 0.012), at + k * 0.25, k % 4 === 2 ? 0.16 : 0.08, 0.25, 0.1);
      if (second || bar % 4 > 1) put(pluck(r + 24 + riff[(k + bar) % 16], 0.26, 2200), at + k * 0.25, 0.1, k % 2 ? 0.6 : -0.6, 0.5);
    }
    [0, 1, 2, 3].forEach(b => put(kick(1.2), at + b, 0.6, 0, 0.04));
    [1, 3].forEach(b => put(snare(), at + b, 0.42, 0, 0.3));
    if (bar % 2) put(snare(), at + 3.75, 0.2, 0, 0.3);
    put(clank(270), at + 2.5, 0.08, -0.6, 0.5);
    if (bar % 4 === 3) [2, 2.5, 2.75, 3.25, 3.5, 3.75].forEach((b, i) => put(tom(50 - i * 2), at + b, 0.4, (i - 2.5) * 0.2, 0.3));
    [r + 24, r + 31, r + 36].forEach((n, i) => put(pad(n, beat * 4.3, 1100), at, second ? 0.09 : 0.05, (i - 1) * 0.6, 0.4));
  }
  const tune = [[32, 69, 1.5], [33.5, 72, 0.5], [34, 71, 1], [35, 67, 1], [36, 69, 3], [40, 72, 1.5], [41.5, 76, 0.5], [42, 74, 1], [43, 71, 1], [44, 67, 3], [48, 69, 1.5], [49.5, 72, 0.5], [50, 76, 1], [51, 79, 1], [52, 77, 2], [54, 76, 2], [56, 77, 1.5], [57.5, 76, 0.5], [58, 72, 2], [60, 71, 2], [62, 68, 2]];
  tune.forEach(([b, n, d]) => { put(lead(n, d * beat * 0.95), b, 0.13, -0.1, 0.5); put(lead(n - 12, d * beat * 0.95, 1300), b, 0.1, 0.2, 0.4); });
}, 1, 0.35);

// ---- Boss: slower and heavier, a horn over drums

track('music/boss', 116, 16, 0.9, (put, beat, bars) => {
  const roots = [26, 26, 27, 26, 26, 29, 27, 25];
  const horn = (n, d) => { const x = lead(n, d, 1000), y = lead(n + 0.08, d, 1000); for (let i = 0; i < x.length; i++) x[i] = Math.tanh((x[i] + y[i]) * 1.5); return x; };
  for (let bar = 0; bar < bars; bar++) {
    const r = roots[bar % 8], at = bar * 4, second = bar >= 8;
    [0, 0.5, 0.75, 1.5, 2, 2.5, 2.75, 3.5].forEach((b, i) => put(drive(bass(r + 12 + (i === 7 ? 1 : 0), beat * 0.4, 900, 2.2), 2), at + b, 0.3, 0, 0.05));
    put(osc(beat * 3.9, midi(r + 12) / 2), at, 0.12, 0, 0);
    [0, 0.75, 2, 2.75].forEach(b => put(kick(2), at + b, 0.62, 0, 0.08));
    [1, 3].forEach(b => { put(snare(), at + b, 0.45, 0, 0.5); put(clank(180), at + b, 0.12, 0.3, 0.6); });
    for (let k = 0; k < 8; k++) put(tom(k % 3 ? 38 : 43), at + k * 0.5, second ? 0.24 : 0.13, k % 2 ? 0.45 : -0.45, 0.4);
    for (let k = 0; k < 16; k++) put(hat(0.01), at + k * 0.25, k % 2 ? 0.05 : 0.1, -0.3, 0.1);
    if (second) for (let k = 0; k < 16; k++) put(pluck(r + 36 + [0, 1, 0, 7, 6, 1, 0, 3][k % 8], 0.22, 2400), at + k * 0.25, 0.09, k % 2 ? 0.7 : -0.7, 0.4);
    [r + 24, r + 31, r + 32].forEach((n, i) => put(pad(n, beat * 4.4, 800), at, 0.09, (i - 1) * 0.6, 0.5));
  }
  for (const start of [0, 16, 32, 48])
    [[0, 50, 2.5], [2.5, 51, 0.5], [3, 50, 1], [4, 45, 3.5], [8, 53, 2.5], [10.5, 51, 0.5], [11, 50, 1], [12, start % 32 ? 49 : 56, 3.5]].forEach(([b, n, d]) => {
      put(horn(n, d * beat * 0.96), start + b, 0.16, -0.2, 0.6);
      if (start >= 32) put(horn(n + 12, d * beat * 0.96), start + b, 0.1, 0.3, 0.6);
    });
}, 1.4, 0.4);
