"""
追いかけてくるダチョウの見た目の候補（様式 C まる）。4案。
使い方: blender --background --factory-startup --python Art/Blender/build_ostrich.py
書き出し先: Assets/DesignLab/Models/StyleLab/Ostrich/

- 原点は足もと（地面）。顔は Blender の -Y 側（Unity ではカメラ側に回して使う）
- マシュマロの高さは 0.84。本物のダチョウはマシュマロの約90倍（約2.7m）
  1 まんまる     … 丸い体＋長い首。高さ約4（マシュマロの約5倍）
  2 ふわふわ     … 体を小さな羽の玉の集まりにした。高さ約4
  3 ちび         … 頭が大きいひよこ体型。高さ約2.2。縞もようの子ども
  4 巨人         … 本物の比率。高さ約28。画面には足だけが入る（足音で迫る）
"""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(__file__))
import build_stylelab as lab  # noqa: E402
import bpy  # noqa: E402

lab.S = lab.STYLE["C"]
cyl, box, ball, finish, active = lab.cyl, lab.box, lab.ball, lab.finish, lab.active

FEATHER = "3B3431"; FEATHER_HI = "574C47"; PLUME = "FFF8F1"; SKIN = "F2B9A0"; SKIN_DARK = "D98F78"
BEAK = "F2A65A"; EYE_W = "FFFFFF"; INK = lab.INK; CHICK_A = "C9A27A"; CHICK_B = "8E6A4C"


def tube(points, r, hexc, r_end=None):
    """点の列をなめらかな管にする（首・足）。r_end で先を細くできる。"""
    cu = bpy.data.curves.new("tube", "CURVE")
    cu.dimensions = "3D"
    cu.bevel_depth = r
    cu.bevel_resolution = 6
    cu.use_fill_caps = True
    sp = cu.splines.new("NURBS")
    sp.points.add(len(points) - 1)
    for i, p in enumerate(points):
        w = 1.0 if r_end is None else (1 - i / (len(points) - 1)) + (i / (len(points) - 1)) * (r_end / r)
        sp.points[i].co = (p[0], p[1], p[2], 1)
        sp.points[i].radius = w
    sp.order_u = min(4, len(points))
    sp.use_endpoint_u = True
    sp.resolution_u = 12
    o = bpy.data.objects.new("tube", cu)
    bpy.context.collection.objects.link(o)
    bpy.ops.object.select_all(action="DESELECT")
    bpy.context.view_layer.objects.active = o
    o.select_set(True)
    bpy.ops.object.convert(target="MESH")
    o = active()
    o.select_set(False)
    return finish(o, hexc, bevel=0.0)


def eye(x, y, z, r, angry=False):
    ball(r, (x, y, z), EYE_W, scale=(1, 0.6, 1.1))
    ball(r * 0.5, (x, y - r * 0.5, z - r * 0.1), INK, scale=(1, 0.5, 1.1))
    if angry:   # 眉（追いかける気まんまん）
        b = box(r * 1.5, r * 0.3, r * 0.3, (x, y - r * 0.3, z + r * 1.15), INK, bevel=0.02)
        b.rotation_euler = (0, math.copysign(0.35, x), 0)


def leg(side, hip, knee, ankle, foot_len, r, s=1.0):
    """ダチョウの足：ひざ（実はかかと）が後ろに曲がる。指は2本。"""
    x = side
    tube([(x, hip[0], hip[1]), (x, knee[0], knee[1]), (x, ankle[0], ankle[1]), (x, ankle[0] - 0.05 * s, 0.08 * s)],
         r, SKIN, r_end=r * 0.8)
    ball(r * 1.3, (x, knee[0], knee[1]), SKIN_DARK)
    ball(r * 1.6, (x + 0.02 * s, -foot_len * 0.45, 0.1 * s), SKIN, scale=(0.9, 2.4, 0.55))
    ball(r * 1.0, (x - 0.22 * s, -foot_len * 0.25, 0.08 * s), SKIN, scale=(0.9, 1.8, 0.55))


def head(neck_top, r, angry=True):
    hx, hy, hz = neck_top
    ball(r, (hx, hy, hz), SKIN, scale=(1, 1.1, 0.95))
    lab.cyl(r * 0.5, 0, r * 1.1, BEAK, r_top=r * 0.2, verts=40, bevel=0.0)
    b = active()
    b.rotation_euler = (math.radians(95), 0, 0)
    b.location = (hx, hy - r * 0.7, hz - r * 0.2)
    for s in (-1, 1):
        eye(hx + s * r * 0.55, hy - r * 0.55, hz + r * 0.2, r * 0.38, angry)
    for k in range(3):   # 頭のてっぺんのふわ毛
        ball(r * 0.25, (hx + (k - 1) * 0.08, hy + 0.05, hz + r * 0.95), SKIN_DARK)


def plumes(cx, cy, cz, n, r):
    for k in range(n):
        a = (k / max(1, n - 1) - 0.5) * 1.6
        ball(r, (cx + math.sin(a) * r * 1.4, cy + r * 1.0 + abs(math.sin(a)) * 0.1, cz + math.cos(a) * r * 0.8),
             PLUME, scale=(0.8, 1.3, 0.9))


# ---------------------------------------------------------------- 4案
def o1_round():
    ball(1.15, (0, 0.15, 2.0), FEATHER, scale=(1, 1.2, 0.9))
    ball(0.7, (0.9, 0.3, 2.1), FEATHER_HI, scale=(0.4, 1.2, 0.7))     # 羽
    ball(0.7, (-0.9, 0.3, 2.1), FEATHER_HI, scale=(0.4, 1.2, 0.7))
    plumes(0, 1.3, 2.4, 3, 0.35)
    tube([(0, -0.8, 2.4), (0, -1.15, 3.0), (0, -0.85, 3.6), (0, -1.0, 4.05)], 0.17, SKIN, r_end=0.15)
    head((0, -1.05, 4.2), 0.36)
    for s in (-1, 1):
        leg(s * 0.4, (0.1, 1.5), (0.35, 0.85), (0.05, 0.35), 0.5, 0.1)


def o2_fluffy():
    import random
    rnd = random.Random(3)
    for k in range(46):   # 体＝羽の玉の集まり
        u, v = rnd.random() * 2 * math.pi, rnd.random() * math.pi
        x, y, z = math.sin(v) * math.cos(u), math.sin(v) * math.sin(u), math.cos(v)
        ball(0.42 + rnd.random() * 0.12, (x * 0.95, 0.15 + y * 1.1, 2.0 + z * 0.75),
             FEATHER if rnd.random() < 0.7 else FEATHER_HI)
    plumes(0, 1.35, 2.3, 5, 0.33)
    tube([(0, -0.75, 2.4), (0, -1.0, 3.1), (0, -0.8, 3.7), (0, -0.95, 4.05)], 0.16, SKIN, r_end=0.14)
    ball(0.32, (0, -0.85, 2.55), PLUME)   # 首もとの白い羽
    head((0, -1.0, 4.2), 0.36)
    for s in (-1, 1):
        leg(s * 0.4, (0.1, 1.45), (0.35, 0.82), (0.05, 0.33), 0.5, 0.1)


def o3_chick():
    ball(0.75, (0, 0.1, 1.15), CHICK_A, scale=(1, 1.1, 0.95))
    for k in (-1, 0, 1):   # 背中の縞
        lab.box(0.12, 1.2, 0.1, (k * 0.32, 0.2, 1.82 - abs(k) * 0.1), CHICK_B, bevel=0.05)
    tube([(0, -0.5, 1.5), (0, -0.65, 1.75)], 0.16, CHICK_A)
    head((0, -0.65, 2.05), 0.48, angry=False)
    for s in (-1, 1):
        leg(s * 0.3, (0.05, 0.75), (0.2, 0.45), (0.02, 0.2), 0.35, 0.08, s=0.7)
    for k in range(4):   # 頭のぼさぼさ毛
        ball(0.09, ((k - 1.5) * 0.12, -0.6, 2.55), CHICK_B, scale=(1, 1, 1.6))


def o4_giant():
    # 本物の比率（マシュマロの約30倍の高さ）。体は画面の外、足だけが迫る
    k = 7.0
    ball(1.15 * k, (0, 0.15 * k, 2.0 * k), FEATHER, scale=(1, 1.2, 0.9))
    plumes(0, 1.3 * k, 2.4 * k, 3, 0.35 * k)
    for s in (-1, 1):
        leg(s * 0.4 * k, (0.1 * k, 1.5 * k), (0.35 * k, 0.85 * k), (0.05 * k, 0.35 * k), 0.5 * k, 0.1 * k, s=k)
    tube([(0, -0.8 * k, 2.4 * k), (0, -1.15 * k, 3.0 * k), (0, -0.85 * k, 3.6 * k), (0, -1.0 * k, 4.05 * k)],
         0.17 * k, SKIN, r_end=0.15 * k)
    head((0, -1.05 * k, 4.2 * k), 0.36 * k)


ITEMS = [("O1_Round", o1_round), ("O2_Fluffy", o2_fluffy), ("O3_Chick", o3_chick), ("O4_Giant", o4_giant)]

if __name__ == "__main__":
    for name, fn in ITEMS:
        lab.clear()
        for c in list(bpy.data.curves):
            bpy.data.curves.remove(c)
        fn()
        lab.export(name, "Ostrich")
    print("done")
