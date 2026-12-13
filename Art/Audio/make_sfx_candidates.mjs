// マシュマロの効果音の候補を WAV で作る（聞き比べ用）。
// 使い方: node Art/Audio/make_sfx_candidates.mjs  → docs/design/m5/sounds/*.wav
//
// 「やわらかい・もちもち」に聞こえる作り方（調査レポートより）:
//  - 鳴り始めをゆっくり（15〜40ms）。一瞬で鳴り始めると「叩いた音」になる
//  - 低め〜中くらいの音（150〜800Hz）が中心。高い音は削る
//  - 口の形が変わるような響き（フィルターの中心が 400→900→500Hz のように動く）＝「ぽふ」「むにゅ」
//  - ずっと同じ「サー」という雑音ではなく、小さな粒がぷちぷち鳴る雑音（湿った感じ）
//  - 少しだけ揺らす（6〜10Hz）、余韻は 100〜200ms
import fs from "node:fs";
import path from "node:path";

const RATE = 44100;
const OUT = path.resolve(path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1")), "../../docs/design/m5/sounds");
fs.mkdirSync(OUT, { recursive: true });

// ---------------------------------------------------------------- 部品
let seed = 1;
const rand = () => ((seed = (seed * 16807) % 2147483647) / 2147483647) * 2 - 1;

/** RBJ のバイクアッド（周波数を時間で変えられる）。type: "bp" | "lp" */
function biquad(input, type, freqAt, q) {
  const out = new Float32Array(input.length);
  let x1 = 0, x2 = 0, y1 = 0, y2 = 0;
  for (let n = 0; n < input.length; n++) {
    const f = Math.min(freqAt(n / RATE), RATE * 0.45);
    const w = (2 * Math.PI * f) / RATE, cs = Math.cos(w), sn = Math.sin(w), a = sn / (2 * q);
    let b0, b1, b2;
    if (type === "lp") { b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = (1 - cs) / 2; }
    else { b0 = a; b1 = 0; b2 = -a; }
    const a0 = 1 + a, a1 = -2 * cs, a2 = 1 - a;
    const y = (b0 * input[n] + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2) / a0;
    x2 = x1; x1 = input[n]; y2 = y1; y1 = y;
    out[n] = y;
  }
  return out;
}

/** なめらかな山型の音量（attack 秒で立ち上がり、全体 len 秒で消える） */
const env = (t, attack, len, curve = 2) =>
  t < attack ? Math.sin((t / attack) * Math.PI / 2) ** 2 : Math.max(0, 1 - (t - attack) / (len - attack)) ** curve;

/** 3点を通る折れ線（t: 0〜1） */
const sweep = (a, b, c, k) => (k < 0.35 ? a + (b - a) * (k / 0.35) : b + (c - b) * Math.min(1, (k - 0.35) / 0.65));

function tone({ len, f0, f1, f2 = null, attack, wobble = 0, wobbleHz = 8, curve = 2 }) {
  const n = Math.floor(len * RATE), out = new Float32Array(n);
  let ph = 0;
  for (let i = 0; i < n; i++) {
    const t = i / RATE, k = t / len;
    let f = f2 == null ? f0 + (f1 - f0) * Math.sqrt(k) : sweep(f0, f1, f2, k);
    f *= 1 + wobble * Math.sin(2 * Math.PI * wobbleHz * t);
    ph += f / RATE;
    // 正弦に少しだけ2倍音を足して、丸いけれど芯のある音に
    out[i] = (Math.sin(2 * Math.PI * ph) + 0.18 * Math.sin(4 * Math.PI * ph)) * env(t, attack, len, curve);
  }
  return out;
}

/** 口の形の響き：雑音をバンドパスで「ぽ・ふ」と動かす */
function breath({ len, fa, fb, fc, q = 2.2, attack }) {
  const n = Math.floor(len * RATE), src = new Float32Array(n);
  for (let i = 0; i < n; i++) src[i] = rand();
  const f = biquad(src, "bp", (t) => sweep(fa, fb, fc, t / len), q);
  for (let i = 0; i < n; i++) f[i] *= env(i / RATE, attack, len) * 2.2;
  return f;
}

/** 湿った粒：数ミリ秒の小さな雑音の粒を、ランダムな間隔で散らす */
function grains({ len, count, center, spread = 0.6, size = 0.006 }) {
  const n = Math.floor(len * RATE), out = new Float32Array(n);
  for (let g = 0; g < count; g++) {
    const start = Math.floor(Math.abs(rand()) * spread * len * RATE);
    const glen = Math.floor(size * (0.6 + Math.abs(rand())) * RATE);
    const fc = center * (0.7 + 0.6 * Math.abs(rand()));
    const buf = new Float32Array(glen);
    for (let i = 0; i < glen; i++) buf[i] = rand() * Math.sin((i / glen) * Math.PI);
    const fb = biquad(buf, "bp", () => fc, 4);
    const amp = 0.5 + 0.5 * Math.abs(rand());
    for (let i = 0; i < glen && start + i < n; i++) out[start + i] += fb[i] * amp * 3;
  }
  return out;
}

function mix(len, layers) {
  const n = Math.floor(len * RATE), out = new Float32Array(n);
  for (const [buf, gain] of layers) for (let i = 0; i < Math.min(n, buf.length); i++) out[i] += buf[i] * gain;
  return out;
}

function finishSound(buf, lpHz = 4500) {
  let out = biquad(buf, "lp", () => lpHz, 0.7);
  // 最後 5ms はかならず 0 に（プツッと切れないように）
  const fade = Math.floor(0.005 * RATE);
  for (let i = 0; i < fade; i++) out[out.length - 1 - i] *= i / fade;
  let peak = 0;
  for (const v of out) peak = Math.max(peak, Math.abs(v));
  const g = 0.85 / (peak || 1);
  return out.map((v) => v * g);
}

function writeWav(name, buf) {
  const data = Buffer.alloc(buf.length * 2);
  buf.forEach((v, i) => data.writeInt16LE(Math.round(Math.max(-1, Math.min(1, v)) * 32767), i * 2));
  const h = Buffer.alloc(44);
  h.write("RIFF", 0); h.writeUInt32LE(36 + data.length, 4); h.write("WAVE", 8);
  h.write("fmt ", 12); h.writeUInt32LE(16, 16); h.writeUInt16LE(1, 20); h.writeUInt16LE(1, 22);
  h.writeUInt32LE(RATE, 24); h.writeUInt32LE(RATE * 2, 28); h.writeUInt16LE(2, 32); h.writeUInt16LE(16, 34);
  h.write("data", 36); h.writeUInt32LE(data.length, 40);
  fs.writeFileSync(path.join(OUT, name + ".wav"), Buffer.concat([h, data]));
}

// ---------------------------------------------------------------- 今の音（比較用）
function current(len, f0, f1, noise, attack) {
  const n = Math.floor(len * RATE), out = new Float32Array(n);
  let ph = 0, lp = 0;
  for (let i = 0; i < n; i++) {
    const t = i / RATE, k = t / len;
    ph += (f0 + (f1 - f0) * Math.sqrt(k)) / RATE;
    lp += (rand() - lp) * 0.08;
    const e = Math.min(1, t / attack) * (1 - k) * (1 - k);
    out[i] = (Math.sin(2 * Math.PI * ph) * (1 - noise) + lp * 3 * noise) * e;
  }
  return out;
}

const sounds = [];
const add = (name, label, buf, lp) => { writeWav(name, finishSound(buf, lp)); sounds.push({ name, label }); };

add("land_00_now", "着地：今の音（比較用）", current(0.13, 150, 80, 0.75, 0.004), 20000);
add("press_00_now", "押す：今の音（比較用）", current(0.16, 210, 120, 0.35, 0.05), 20000);

// ---------------------------------------------------------------- 着地「ぽふっ」
seed = 11;
add("land_01", "着地1：ぽふっ（基本）", mix(0.22, [
  [tone({ len: 0.22, f0: 150, f1: 105, attack: 0.02 }), 0.9],
  [breath({ len: 0.2, fa: 480, fb: 900, fc: 450, attack: 0.015 }), 0.5],
]));
seed = 12;
add("land_02", "着地2：ふわっ（空気多め）", mix(0.25, [
  [tone({ len: 0.2, f0: 130, f1: 100, attack: 0.025 }), 0.6],
  [breath({ len: 0.25, fa: 380, fb: 760, fc: 420, q: 1.6, attack: 0.02 }), 0.9],
]), 3500);
seed = 13;
add("land_03", "着地3：もちっ（湿った粒つき）", mix(0.22, [
  [tone({ len: 0.2, f0: 160, f1: 110, attack: 0.018 }), 0.8],
  [breath({ len: 0.18, fa: 500, fb: 950, fc: 480, attack: 0.015 }), 0.35],
  [grains({ len: 0.22, count: 9, center: 1100, spread: 0.45 }), 0.35],
]));
seed = 14;
add("land_04", "着地4：ぽよん（少し弾む）", mix(0.26, [
  [tone({ len: 0.26, f0: 140, f1: 190, f2: 130, attack: 0.02, wobble: 0.05, wobbleHz: 9 }), 0.9],
  [breath({ len: 0.16, fa: 450, fb: 850, fc: 500, attack: 0.012 }), 0.4],
]));
seed = 15;
add("land_05", "着地5：もふっ（低く大きめ）", mix(0.28, [
  [tone({ len: 0.28, f0: 110, f1: 80, attack: 0.03, curve: 1.6 }), 1.0],
  [breath({ len: 0.24, fa: 300, fb: 620, fc: 340, attack: 0.025 }), 0.6],
]), 3000);
seed = 16;
add("land_06", "着地6：ぷにっ（小さく軽い）", mix(0.16, [
  [tone({ len: 0.16, f0: 240, f1: 170, attack: 0.012 }), 0.8],
  [breath({ len: 0.14, fa: 700, fb: 1300, fc: 800, attack: 0.01 }), 0.4],
  [grains({ len: 0.16, count: 4, center: 1500, spread: 0.3 }), 0.25],
]), 5500);

// ---------------------------------------------------------------- 押す「むにゅ」
seed = 21;
add("press_01", "押す1：むにゅ（基本）", mix(0.24, [
  [tone({ len: 0.24, f0: 170, f1: 120, attack: 0.04, wobble: 0.04, wobbleHz: 10 }), 0.8],
  [breath({ len: 0.24, fa: 320, fb: 600, fc: 820, q: 3, attack: 0.04 }), 0.45],
]));
seed = 22;
add("press_02", "押す2：ぎゅむ（湿った粒）", mix(0.26, [
  [tone({ len: 0.26, f0: 150, f1: 110, attack: 0.035 }), 0.7],
  [grains({ len: 0.26, count: 14, center: 900, spread: 0.8, size: 0.008 }), 0.5],
  [breath({ len: 0.22, fa: 350, fb: 520, fc: 700, q: 3, attack: 0.03 }), 0.3],
]), 4000);
seed = 23;
add("press_03", "押す3：むぎゅー（ゆっくり高くなる）", mix(0.32, [
  [tone({ len: 0.32, f0: 120, f1: 150, f2: 200, attack: 0.05, wobble: 0.03, wobbleHz: 7 }), 0.8],
  [breath({ len: 0.32, fa: 300, fb: 500, fc: 900, q: 3.5, attack: 0.05 }), 0.4],
]));
seed = 24;
add("press_04", "押す4：ふにっ（短く軽い）", mix(0.14, [
  [tone({ len: 0.14, f0: 220, f1: 170, attack: 0.025 }), 0.7],
  [breath({ len: 0.12, fa: 600, fb: 1000, fc: 700, attack: 0.02 }), 0.4],
]), 5000);

// ---------------------------------------------------------------- ジャンプ「ぴょん」
seed = 31;
add("jump_01", "ジャンプ1：ぽんっ（上がる）", mix(0.16, [
  [tone({ len: 0.16, f0: 260, f1: 520, attack: 0.012 }), 0.8],
  [breath({ len: 0.1, fa: 600, fb: 1100, fc: 900, attack: 0.01 }), 0.3],
]), 5000);
seed = 32;
add("jump_02", "ジャンプ2：ぴょん（弾む）", mix(0.2, [
  [tone({ len: 0.2, f0: 300, f1: 620, f2: 480, attack: 0.012, wobble: 0.04, wobbleHz: 12 }), 0.8],
]), 5000);
seed = 33;
add("jump_03", "ジャンプ3：ふわっ（空気）", mix(0.22, [
  [tone({ len: 0.18, f0: 240, f1: 420, attack: 0.02 }), 0.5],
  [breath({ len: 0.22, fa: 500, fb: 1200, fc: 1500, q: 1.5, attack: 0.03 }), 0.7],
]), 5000);

fs.writeFileSync(path.join(OUT, "list.json"), JSON.stringify(sounds, null, 1));
console.log("wrote", sounds.length, "sounds to", OUT);
