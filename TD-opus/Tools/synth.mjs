// A small synthesizer: oscillators, noise, filters, envelopes, reverb and a wav writer. No samples, everything is counted.
import { writeFileSync, mkdirSync } from 'node:fs';
import { dirname } from 'node:path';

export const SR = 44100;
export const TAU = Math.PI * 2;

let seed = 1;
export const reseed = n => { seed = n * 7919 + 13; };
export const rnd = () => { seed = (seed * 1664525 + 1013904223) >>> 0; return seed / 4294967296; };
export const between = (a, b) => a + (b - a) * rnd();
export const clamp = (x, a = 0, b = 1) => Math.min(b, Math.max(a, x));
export const mix = (a, b, k) => a + (b - a) * k;
export const midi = n => 440 * 2 ** ((n - 69) / 12);

/** Sound of the given length made by f(t, i). */
export function make(seconds, f) {
  const out = new Float32Array(Math.ceil(seconds * SR));
  for (let i = 0; i < out.length; i++) out[i] = f(i / SR, i);
  return out;
}

const num = (v, t) => (typeof v === 'function' ? v(t) : v);

/** Oscillator. The pitch may be a function of time. */
export function osc(seconds, freq, shape = 'sine', phase = 0) {
  let p = phase;
  return make(seconds, t => {
    p += num(freq, t) / SR;
    const x = p - Math.floor(p);
    switch (shape) {
      case 'sine': return Math.sin(x * TAU);
      case 'tri': return 1 - 4 * Math.abs(x - 0.5);
      case 'square': return x < 0.5 ? 1 : -1;
      case 'pulse': return x < 0.24 ? 1 : -0.32;
      default: return 2 * x - 1;
    }
  });
}

export const noise = seconds => make(seconds, () => rnd() * 2 - 1);

/** Noise that jumps at a low rate: crackle and electricity. */
export function crackle(seconds, density) {
  let v = 0;
  return make(seconds, t => {
    if (rnd() < num(density, t) / SR) v = (rnd() * 2 - 1) * between(0.4, 1);
    v *= 0.965;
    return v;
  });
}

/** State variable filter: 'low', 'high' or 'band'. The cutoff may move. */
export function filter(x, type, cutoff, q = 0.8) {
  let a = 0, b = 0;
  const out = new Float32Array(x.length);
  for (let i = 0; i < x.length; i++) {
    const g = Math.tan(Math.PI * clamp(num(cutoff, i / SR), 15, SR * 0.45) / SR), k = 1 / q;
    const h = 1 / (1 + g * (g + k));
    const v3 = x[i] - b, v1 = h * a + g * h * v3, v2 = b + g * v1;
    a = 2 * v1 - a;
    b = 2 * v2 - b;
    out[i] = type === 'low' ? v2 : type === 'band' ? v1 * k : x[i] - k * v1 - v2;
  }
  return out;
}

/** Attack, then an exponential fall. */
export function hit(x, attack, fall, gain = 1) {
  for (let i = 0; i < x.length; i++) {
    const t = i / SR;
    x[i] *= gain * Math.min(1, t / attack) * Math.exp(-Math.max(0, t - attack) / fall);
  }
  return x;
}

/** Any envelope: points [time, value] joined by lines. */
export function shape(x, points) {
  let k = 0;
  for (let i = 0; i < x.length; i++) {
    const t = i / SR;
    while (k < points.length - 2 && t > points[k + 1][0]) k++;
    const [t0, v0] = points[k], [t1, v1] = points[k + 1];
    x[i] *= mix(v0, v1, clamp((t - t0) / Math.max(1e-6, t1 - t0)));
  }
  return x;
}

export const gain = (x, k) => { for (let i = 0; i < x.length; i++) x[i] *= k; return x; };
export const drive = (x, k) => { for (let i = 0; i < x.length; i++) x[i] = Math.tanh(x[i] * k); return x; };

/** Sum of parts [sound, start seconds, gain]. */
export function sum(...parts) {
  let length = 0;
  for (const [x, at = 0] of parts) length = Math.max(length, Math.round(at * SR) + x.length);
  const out = new Float32Array(length);
  for (const [x, at = 0, k = 1] of parts) {
    const from = Math.round(at * SR);
    for (let i = 0; i < x.length; i++) out[from + i] += x[i] * k;
  }
  return out;
}

/** Room sound. The loop flag bends the tail back to the start. */
export function reverb(x, size, wet, seconds = 0.6, loop = false) {
  const length = loop ? x.length : x.length + Math.round(seconds * SR);
  const out = new Float32Array(length), total = new Float32Array(length);
  const passes = loop ? 2 : 1;
  for (const d of [1557, 1617, 1491, 1422, 1277, 1356]) {
    const n = Math.round(d * size), line = new Float32Array(n);
    let at = 0, low = 0;
    for (let pass = 0; pass < passes; pass++)
      for (let i = 0; i < length; i++) {
        const y = line[at];
        low = y * 0.72 + low * 0.28;
        line[at] = (x[i] || 0) + low * (0.76 + 0.06 * Math.min(1.6, size));
        at = (at + 1) % n;
        if (pass === passes - 1) total[i] += y / 6;
      }
  }
  let y = total;
  for (const n of [225, 556]) {
    const line = new Float32Array(n), next = new Float32Array(length);
    let at = 0;
    for (let i = 0; i < length; i++) {
      const v = line[at], w = y[i] + v * 0.5;
      next[i] = v - w * 0.5;
      line[at] = w;
      at = (at + 1) % n;
    }
    y = next;
  }
  for (let i = 0; i < length; i++) out[i] = (x[i] || 0) + y[i] * wet;
  return out;
}

/** Fades both ends a little, so nothing clicks, and sets the peak. */
export function finish(x, peak = 0.9, fade = 0.012) {
  let max = 1e-6;
  for (const v of x) max = Math.max(max, Math.abs(v));
  const n = Math.round(fade * SR);
  for (let i = 0; i < x.length; i++) x[i] *= (peak / max) * Math.min(1, (i + 1) / 40, (x.length - i) / n);
  return x;
}

/** A voice: a rough throat through three moving resonances. vowel(t) gives their frequencies. */
export function throat(seconds, pitch, vowel, rough = 0.3, breath = 0.2) {
  let wobble = 0, p = 0;
  const source = make(seconds, t => {
    wobble = wobble * 0.9985 + (rnd() - 0.5) * 0.06 * rough;
    p += (num(pitch, t) * (1 + wobble)) / SR;
    const x = p - Math.floor(p);
    // Every second pulse is weaker: the voice breaks.
    const weak = Math.floor(p) % 2 ? 1 - rough * 0.8 : 1;
    return (Math.exp(-x * 5) * 2 - 0.4) * weak + (rnd() * 2 - 1) * breath * (0.4 + Math.exp(-x * 3));
  });
  const out = new Float32Array(source.length);
  [[0, 5, 1], [1, 7, 0.7], [2, 8, 0.35]].forEach(([k, q, level]) => {
    const f = filter(source, 'band', t => vowel(t)[k], q);
    for (let i = 0; i < out.length; i++) out[i] += f[i] * level;
  });
  return out;
}

export function save(path, channels) {
  const n = channels[0].length, c = channels.length, b = Buffer.alloc(44 + n * c * 2);
  b.write('RIFF', 0); b.writeUInt32LE(36 + n * c * 2, 4); b.write('WAVEfmt ', 8);
  b.writeUInt32LE(16, 16); b.writeUInt16LE(1, 20); b.writeUInt16LE(c, 22);
  b.writeUInt32LE(SR, 24); b.writeUInt32LE(SR * c * 2, 28); b.writeUInt16LE(c * 2, 32); b.writeUInt16LE(16, 34);
  b.write('data', 36); b.writeUInt32LE(n * c * 2, 40);
  for (let i = 0; i < n; i++)
    for (let k = 0; k < c; k++) b.writeInt16LE(Math.round(clamp(channels[k][i], -1, 1) * 32767), 44 + (i * c + k) * 2);
  mkdirSync(dirname(path), { recursive: true });
  writeFileSync(path, b);
}
