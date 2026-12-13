// マシュマロの効果音 第2弾（聞き比べ用）。node Art/Audio/make_sfx_v2.mjs → docs/design/m6/sounds/*.wav
//
// 第1弾の感想：「こもった音」がいや。ジャンプ1・2（澄んだ音程の音）はとても良い。
// 原因：やわらかさを出すために混ぜた「サー」という雑音（シンバルのように聞こえる）と、高い音を削ったこと。
// 第2弾の決まり：
//  - 雑音は使わない。音程のある音（正弦波＋少しの倍音）だけ
//  - 鳴り始めははっきり（2〜5ms）。高い音も削らない
//  - 音の高さは音階（ド・レ・ミ・ソ・ラ）に合わせる → BGM と合わせやすく、連続で音階を上げる演出もできる
import fs from "node:fs";
import path from "node:path";

const RATE = 44100;
const HERE = path.dirname(new URL(import.meta.url).pathname.replace(/^\/(\w:)/, "$1"));
const OUT = path.resolve(HERE, "../../docs/design/m6/sounds");
fs.mkdirSync(OUT, { recursive: true });

// 音階（Hz）
const N = { C4: 261.6, D4: 293.7, E4: 329.6, G4: 392.0, A4: 440.0, C5: 523.3, D5: 587.3, E5: 659.3, G5: 784.0,
  A5: 880.0, C6: 1046.5, D6: 1174.7, E6: 1318.5, G6: 1568.0 };

/** 1つの音。freq(t) で音の高さ、amp(t) で大きさ、harm で倍音の量。 */
function voice(len, freq, amp, harm = [1, 0.15, 0.05]) {
  const n = Math.floor(len * RATE), out = new Float32Array(n);
  let ph = 0;
  for (let i = 0; i < n; i++) {
    const t = i / RATE;
    ph += freq(t) / RATE;
    let s = 0;
    harm.forEach((g, h) => { s += g * Math.sin(2 * Math.PI * ph * (h + 1)); });
    out[i] = s * amp(t);
  }
  return out;
}

// 大きさの形：はっきり立ち上がって、なめらかに消える
const pluck = (attack, decay) => (t) => (t < attack ? t / attack : Math.exp(-(t - attack) / decay));
// 高さの形
const glide = (f0, f1, time, curve = 3) => (t) => f1 + (f0 - f1) * Math.exp(-curve * t / time);
const lin = (f0, f1, len) => (t) => f0 + (f1 - f0) * Math.min(1, t / len);

function mix(len, parts) {   // parts: [buf, gain, startSec]
  const out = new Float32Array(Math.floor(len * RATE));
  for (const [buf, g, at = 0] of parts) {
    const o = Math.floor(at * RATE);
    for (let i = 0; i < buf.length && o + i < out.length; i++) out[o + i] += buf[i] * g;
  }
  return out;
}

function save(name, buf) {
  const fade = Math.floor(0.004 * RATE);
  for (let i = 0; i < fade; i++) buf[buf.length - 1 - i] *= i / fade;
  let peak = 0;
  for (const v of buf) peak = Math.max(peak, Math.abs(v));
  const g = 0.8 / (peak || 1);
  const data = Buffer.alloc(buf.length * 2);
  buf.forEach((v, i) => data.writeInt16LE(Math.round(Math.max(-1, Math.min(1, v * g)) * 32767), i * 2));
  const h = Buffer.alloc(44);
  h.write("RIFF", 0); h.writeUInt32LE(36 + data.length, 4); h.write("WAVE", 8);
  h.write("fmt ", 12); h.writeUInt32LE(16, 16); h.writeUInt16LE(1, 20); h.writeUInt16LE(1, 22);
  h.writeUInt32LE(RATE, 24); h.writeUInt32LE(RATE * 2, 28); h.writeUInt16LE(2, 32); h.writeUInt16LE(16, 34);
  h.write("data", 36); h.writeUInt32LE(data.length, 40);
  fs.writeFileSync(path.join(OUT, name + ".wav"), Buffer.concat([h, data]));
}

// ---------------------------------------------------------------- 着地
// 1 ぽん：高い音からすっと下がる（ジャンプの逆）
save("land_01", voice(0.16, glide(N.A5, N.A4, 0.06), pluck(0.003, 0.05)));
// 2 ぷにっ：短い2音（ミ→ラ）で弾む
save("land_02", mix(0.16, [
  [voice(0.05, () => N.E5, pluck(0.002, 0.018), [1, 0.3, 0.1]), 1, 0],
  [voice(0.11, () => N.A5, pluck(0.002, 0.04), [1, 0.3, 0.1]), 1, 0.045],
]));
// 3 ぽよん：沈んで戻る（ばねの揺れが音の高さに出る）
save("land_03", voice(0.26, (t) => N.E5 * (1 - 0.28 * Math.exp(-t / 0.05) * Math.cos(2 * Math.PI * 14 * t)),
  pluck(0.003, 0.08)));
// 4 コン（木琴ふう）：澄んだ音＋すぐ消える高い倍音。音階を上げやすい
const marimba = (f, len = 0.3) => mix(len, [
  [voice(len, () => f, pluck(0.002, 0.09), [1]), 1],
  [voice(len, () => f * 4, pluck(0.001, 0.012), [1]), 0.35],
  [voice(len, () => f * 10, pluck(0.001, 0.004), [1]), 0.1],
]);
save("land_04", marimba(N.G5));
// 5 ぽこっ：泡がはじけるように上がる
save("land_05", voice(0.12, lin(N.C5, N.C6 * 1.1, 0.035), pluck(0.002, 0.035), [1, 0.1]));
// 6 ちりん（やわらかいベル）：少しだけ金属っぽい響き（FM）
save("land_06", (() => {
  const len = 0.45, n = Math.floor(len * RATE), out = new Float32Array(n);
  for (let i = 0; i < n; i++) {
    const t = i / RATE, env = pluck(0.002, 0.12)(t), idx = 1.4 * Math.exp(-t / 0.05);
    out[i] = Math.sin(2 * Math.PI * N.E6 * t + idx * Math.sin(2 * Math.PI * N.E6 * 2 * t)) * env;
  }
  return out;
})());
// 7 連続で上がる例（4 の音で ド→レ→ミ→ソ→ラ→ド）
save("land_07_streak", mix(1.6, [N.C5, N.D5, N.E5, N.G5, N.A5, N.C6].map((f, i) => [marimba(f), 1, i * 0.26])));

// ---------------------------------------------------------------- 押す（長押しの始まり）
// 1 ぷっ：短い点
save("press_01", voice(0.07, lin(N.A4, N.C5, 0.04), pluck(0.002, 0.025), [1, 0.2]));
// 2 きゅっ：ゴムをつまんだような短い上がり
save("press_02", voice(0.11, (t) => lin(N.E5, N.A5, 0.08)(t) * (1 + 0.02 * Math.sin(2 * Math.PI * 35 * t)),
  pluck(0.003, 0.04), [1, 0.25]));
// 3 みょーん：溜めている間ずっと上がっていく（溜めの量が耳でわかる）
save("press_03_charge", voice(1.0, lin(N.C4, N.C6, 1.0), (t) => Math.min(1, t / 0.02) * (t > 0.95 ? (1 - t) / 0.05 : 1) * 0.6,
  [1, 0.2, 0.05]));
// 4 ぽわ：やわらかい三角波っぽい音
save("press_04", voice(0.13, lin(N.E4, N.G4, 0.1), pluck(0.006, 0.05), [1, 0, 0.11, 0, 0.04]));
// 5 ころん：2音で下がる
save("press_05", mix(0.14, [
  [voice(0.05, () => N.G5, pluck(0.002, 0.02)), 1, 0],
  [voice(0.09, () => N.D5, pluck(0.002, 0.035)), 1, 0.05],
]));

// ---------------------------------------------------------------- ジャンプ（第1弾の 1・2 が好評。近い方向で2つ追加）
// 3 ぴょいっ：速く上がって少し戻る
save("jump_03", voice(0.18, (t) => (t < 0.07 ? lin(N.C5, N.C6, 0.07)(t) : N.C6 - (N.C6 - N.A5) * Math.min(1, (t - 0.07) / 0.1)),
  pluck(0.003, 0.07), [1, 0.15]));
// 4 2音で上がる（ド→ソ）
save("jump_04", mix(0.2, [
  [voice(0.06, () => N.C5, pluck(0.002, 0.025), [1, 0.2]), 1, 0],
  [voice(0.14, () => N.G5, pluck(0.002, 0.05), [1, 0.2]), 1, 0.055],
]));

// 第1弾で好評だったジャンプ1・2もいっしょに並べる（比べる基準）
for (const f of ["jump_01", "jump_02"]) {
  fs.copyFileSync(path.resolve(HERE, "../../docs/design/m5/sounds/" + f + ".wav"), path.join(OUT, f + ".wav"));
}
console.log("ok", fs.readdirSync(OUT).length);
