"""
追いかけてくるグース（ガチョウ）の見た目の候補（様式 C まる）。
使い方: blender --background --factory-startup --python Art/Blender/build_goose.py
書き出し先: Assets/DesignLab/Models/StyleLab/Goose/

ほかのゲームのガチョウに似せないための、このゲームだけの特徴:
- ピクニックの持ち物を狙う「食いしん坊」。赤い水玉のスカーフ（レジャーシートとおそろい）
- くちばしの付け根のこぶ（シナガチョウという種類の特徴）で、横から見た形を変える
- 灰色の野生のガン（ハイイロガン）の案も用意

大きさ（マシュマロの高さ 0.84）:
  G1 スカーフの白ガチョウ … 高さ約6.6（約8倍）
  G2 灰色のガン           … 高さ約6.6（約8倍）。羽にうろこ模様
  G3 ずんぐりガチョウ     … 首が短く丸い。高さ約5（約6倍）。アヒルに近いかわいさ
  G4 巨人ガチョウ         … 高さ約28（約33倍）。画面には足とお腹だけ。くちばしが上から降ってくる
原点は足もと。顔は Blender の -Y 側（Unity では +Z ＝ 前）。
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
import build_stylelab as lab  # noqa: E402
from build_ostrich import tube  # noqa: E402
import bpy  # noqa: E402

lab.S = lab.STYLE["C"]
ball, box, cyl, torus, active = lab.ball, lab.box, lab.cyl, lab.torus, lab.active

ORANGE = "F28C28"; ORANGE_DARK = "D96E1A"; INK = lab.INK


def goose(k, body, wing, neck_len=1.0, scarf=True, knob=True, chubby=False, scallop=None):
    """k = 全体の大きさ。各部品は「k=1 で高さ約4.4」の寸法で書いて、k 倍する。"""
    P = lambda x, y, z: (x * k, y * k, z * k)
    bs = (1.0, 1.25, 0.85) if chubby else (0.95, 1.45, 0.8)
    ball(1.0 * k, P(0, 0.3, 1.5), body, scale=bs)                      # 胴
    ball(0.75 * k, P(0, -0.55, 1.55), body)                            # 胸
    for s in (-1, 1):                                                  # 羽
        ball(0.85 * k, P(s * 0.72, 0.55, 1.7), wing, scale=(0.32, 1.15, 0.55))
        if scallop:
            for j in range(3):
                ball(0.22 * k, P(s * 0.98, 0.2 + j * 0.35, 1.55 + 0.05 * j), scallop, scale=(0.3, 1.0, 0.45))
    o = ball(0.55 * k, P(0, 1.75, 1.95), wing, scale=(0.75, 1.1, 0.45))  # しっぽ（上向き）
    o.rotation_euler = (math.radians(-25), 0, 0)
    # 首（S字）。neck_len で長さを変える
    n = neck_len
    tube([P(0, -0.7, 1.9), P(0, -1.0, 1.9 + 0.9 * n), P(0, -0.8, 1.9 + 1.7 * n), P(0, -0.95, 1.9 + 2.25 * n)],
         0.3 * k, body, r_end=0.24 * k)
    hz = 1.9 + 2.5 * n
    ball(0.42 * k, P(0, -1.0, hz), body, scale=(0.85, 1.15, 0.9))       # 頭
    # くちばし
    o = cyl(0.17 * k, 0, 0.6 * k, ORANGE, r_top=0.07 * k, verts=40, bevel=0.0)
    o.rotation_euler = (math.radians(98), 0, 0)
    o.location = P(0, -1.38, hz - 0.08)
    if knob:
        ball(0.16 * k, P(0, -1.38, hz + 0.12), ORANGE_DARK, scale=(1, 1.1, 1))
    for s in (-1, 1):                                                  # 目（黒＋光）
        ball(0.08 * k, P(s * 0.3, -1.2, hz + 0.1), INK, scale=(0.6, 1, 1.1))
        ball(0.025 * k, P(s * 0.33, -1.25, hz + 0.14), "FFFFFF")
    if scarf:                                                          # 水玉のスカーフ
        torus(0.36 * k, 0.11 * k, P(0, -0.82, 2.35), (math.radians(20), 0, 0), "E8453E")
        o = ball(0.3 * k, P(0, -1.12, 2.15), "E8453E", scale=(1.0, 0.45, 1.1))
        for j in range(8):
            a = j / 8 * 2 * math.pi
            ball(0.045 * k, P(0.38 * math.cos(a), -0.82 + 0.38 * math.sin(a), 2.35 + 0.13 * math.sin(a) + 0.12),
                 "FFF4E0")
        for (dx, dz) in [(-0.1, 2.2), (0.12, 2.05), (0.0, 1.95)]:
            ball(0.045 * k, P(dx, -1.25, dz), "FFF4E0")
    for s in (-1, 1):                                                  # 足と水かき
        cyl(0.1 * k, 0.05 * k, 0.95 * k, ORANGE, loc=(s * 0.35 * k, 0.15 * k), verts=24, bevel=0.0)
        ball(0.32 * k, P(s * 0.37, -0.2, 0.07), ORANGE, scale=(1.1, 1.5, 0.22))
        for t in (-1, 0, 1):
            ball(0.07 * k, P(s * 0.37 + t * 0.2, -0.62, 0.07), ORANGE_DARK, scale=(1, 1.4, 0.7))


ITEMS = [
    ("G1_ScarfGoose", lambda: goose(1.5, "FFFDF8", "F1ECE4")),
    ("G2_GreyGoose", lambda: goose(1.5, "9B948C", "7D756D", scarf=False, knob=False, scallop="C9C1B6")),
    ("G3_ChubbyGoose", lambda: goose(1.35, "FFFDF8", "F1ECE4", neck_len=0.55, chubby=True, knob=False)),
    ("G4_GiantGoose", lambda: goose(6.3, "FFFDF8", "F1ECE4")),
]

if __name__ == "__main__":
    for name, fn in ITEMS:
        lab.clear()
        for c in list(bpy.data.curves):
            bpy.data.curves.remove(c)
        fn()
        lab.export(name, "Goose")
    print("done")
