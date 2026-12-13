"""
足場の候補カタログ（様式 C まる）。ピクニックにありそうな物と、原っぱの物。
使い方: blender --background --factory-startup --python Art/Blender/build_catalog.py

- 部品の作り方（丸め・色の決まり）は build_stylelab.py の様式 C をそのまま使う
- 大きさは「マシュマロ（高さ0.84 ≒ 本物の3cm）」に合わせた本物らしい大きさ。1単位 ≒ 3.6cm
- 原点は地面（根もと）。上の面は乗れるようにできるだけ平らにする
- 書き出し先: Assets/DesignLab/Models/StyleLab/Catalog/
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(__file__))
import build_stylelab as lab  # noqa: E402

lab.S = lab.STYLE["C"]
cyl, box, ball, torus, finish, active = lab.cyl, lab.box, lab.ball, lab.torus, lab.finish, lab.active
import bpy  # noqa: E402

INK = lab.INK


# ---------------------------------------------------------------- ピクニックの物
def mug():
    """マグカップ（ココア）。幅 2.2（8cm）、高さ 2.6。"""
    bpy.ops.mesh.primitive_cylinder_add(vertices=40, radius=1.1, depth=2.6, location=(0, 0, 1.3))
    o = active()
    import bmesh
    bm = bmesh.new()
    bm.from_mesh(o.data)
    top = max(bm.faces, key=lambda f: f.calc_center_median().z)
    bmesh.ops.inset_individual(bm, faces=[top], thickness=0.14, depth=0.0)
    for v in top.verts:
        v.co.z -= 0.12
    top.material_index = 1
    bm.to_mesh(o.data)
    bm.free()
    o.data.materials.append(lab.mat("F6EFE4"))
    o.data.materials.append(lab.mat(lab.COCOA))
    finish(o)
    cyl(1.11, 1.0, 1.3, "E98A6B", bevel=0.03)
    torus(0.48, 0.13, (1.25, 0, 1.4), (math.radians(90), 0, 0), "F6EFE4")


def teacup():
    """ティーカップとソーサー。"""
    cyl(1.45, 0.0, 0.16, "FFFFFF")
    cyl(0.55, 0.16, 0.3, "FFFFFF")
    cyl(1.0, 0.3, 1.5, "FFFFFF", r_top=None)
    cyl(0.88, 1.5, 1.52, "C9803A", bevel=0.0)       # 紅茶
    cyl(1.01, 1.2, 1.32, "7FB6E0", bevel=0.02)      # 青い帯
    torus(0.32, 0.08, (1.1, 0, 1.0), (math.radians(90), 0, 0), "FFFFFF")


def paper_cup():
    """紙コップ（ジュース）。ストライプ。"""
    cyl(0.78, 0.0, 2.6, "FFFFFF", r_top=1.0)
    for k in range(3):
        cyl(0.86 + k * 0.05, 0.5 + k * 0.7, 0.78 + k * 0.7, "FF8FB1", bevel=0.02, r_top=0.88 + k * 0.05)
    cyl(0.92, 2.55, 2.62, "FFB13B", bevel=0.0)       # オレンジジュース


def jam_jar():
    cyl(0.95, 0.0, 2.0, "D6354B")
    cyl(1.0, 0.6, 1.5, "FFF4E0", bevel=0.03)        # ラベル
    cyl(0.92, 2.0, 2.4, "E2B06E")                   # ふた
    cyl(1.15, 2.32, 2.42, "EE5A4E", bevel=0.03)     # 布
    torus(0.94, 0.04, (0, 0, 2.2), (0, 0, 0), "FFF4E0")


def honey_jar():
    """はちみつの瓶（六角形）。"""
    lab.S = dict(lab.STYLE["C"], verts=6)
    cyl(0.95, 0.0, 1.9, "F2A81D")
    cyl(0.97, 0.6, 1.3, "FFF4E0", bevel=0.03)
    lab.S = lab.STYLE["C"]
    cyl(0.8, 1.9, 2.3, "B87D48")
    ball(0.25, (0.0, 0.0, 2.35), "F2A81D", scale=(1.3, 1.3, 0.35))


def apple():
    ball(1.2, (0, 0, 1.05), "E8463E", scale=(1, 1, 0.9))
    cyl(0.07, 1.9, 2.25, "6B4433", verts=8, bevel=0.0)
    ball(0.25, (0.25, 0, 2.15), "5DB04A", scale=(1.6, 0.6, 0.25))


def mikan():
    ball(1.05, (0, 0, 0.85), "FF9A2E", scale=(1, 1, 0.8))
    ball(0.12, (0, 0, 1.68), "5DB04A", scale=(1, 1, 0.4))
    ball(0.22, (0.22, 0.1, 1.66), "5DB04A", scale=(1.5, 0.7, 0.25))


def onigiri():
    """おにぎり（寝かせた三角）。のりの帯。"""
    bpy.ops.mesh.primitive_cylinder_add(vertices=3, radius=1.3, depth=0.9, location=(0, 0, 0.45))
    o = active()
    finish(o, "FFFDF7", bevel=0.32)
    box(0.9, 2.2, 0.94, (-0.55, 0, 0.47), "23302A", bevel=0.05)


def cupcake():
    cyl(0.75, 0.0, 0.95, "8EC9E8", r_top=0.95)
    ball(0.98, (0, 0, 1.05), "FFD6E3", scale=(1, 1, 0.45))
    ball(0.6, (0, 0, 1.4), "FFD6E3", scale=(1, 1, 0.45))
    ball(0.18, (0, 0, 1.7), "E8463E")


def sandwich():
    """三角に切ったサンドイッチを寝かせたもの。"""
    def tri(z0, z1, hexc, r=1.45, bevel=0.1):
        bpy.ops.mesh.primitive_cylinder_add(vertices=3, radius=r, depth=z1 - z0, location=(0, 0, (z0 + z1) / 2))
        finish(active(), hexc, bevel=bevel)
    tri(0.0, 0.32, "F3D9A4")
    tri(0.32, 0.42, "7CCB5B", r=1.55, bevel=0.03)
    tri(0.42, 0.52, "FFE066", r=1.5, bevel=0.03)
    tri(0.52, 0.6, "FF6B5C", r=1.47, bevel=0.03)
    tri(0.6, 0.92, "F3D9A4")


def bento():
    """お弁当箱（ふた付き、ゴムバンド）。"""
    box(3.0, 2.0, 1.1, (0, 0, 0.55), "3C9BE0", bevel=0.18)
    box(3.04, 2.04, 0.3, (0, 0, 1.05), "8FD0F5", bevel=0.14)
    box(0.25, 2.1, 1.24, (0.7, 0, 0.62), "FF8FB1", bevel=0.06)


def juice_can():
    cyl(0.9, 0.0, 3.3, "FFC23A", bevel=0.08)
    cyl(0.92, 1.0, 2.2, "3FA35E", bevel=0.03)
    cyl(0.75, 3.3, 3.36, "D9D6DE", bevel=0.0)


def cookie_tin():
    """丸いクッキー缶（大きめ＝休憩用の足場）。"""
    cyl(2.3, 0.0, 1.4, "2F6FB0", bevel=0.08)
    cyl(2.36, 1.2, 1.6, "2F6FB0", bevel=0.06)
    cyl(1.6, 1.58, 1.62, "FFF4E0", bevel=0.0)
    for k in range(6):
        a = k / 6 * 2 * math.pi
        ball(0.28, (1.1 * math.cos(a), 1.1 * math.sin(a), 1.62), "E9AE5C", scale=(1, 1, 0.2))


def cheese():
    """くさび形のチーズ（穴あき）。"""
    bpy.ops.mesh.primitive_cylinder_add(vertices=3, radius=1.6, depth=1.2, location=(0, 0, 0.6))
    finish(active(), "FFD34D", bevel=0.08)
    for (x, y, r) in [(0.2, 0.1, 0.2), (-0.4, -0.3, 0.14), (-0.3, 0.4, 0.12)]:
        ball(r, (x, y, 1.2), "E0A928", scale=(1, 1, 0.3))


def bread_roll():
    ball(1.1, (0, 0, 0.55), "D99A4E", scale=(1.3, 0.9, 0.6))
    for k in (-1, 0, 1):
        box(0.12, 1.0, 0.05, (k * 0.45, 0, 1.18), "F3D9A4", bevel=0.02, rot_z=0.2)


# ---------------------------------------------------------------- 原っぱの物
def mushroom_red():
    cyl(0.4, 0.0, 1.6, "FFF6E8", r_top=0.32)
    ball(1.2, (0, 0, 1.55), "E8463E", scale=(1, 1, 0.5))
    for k in range(7):
        a = k / 7 * 2 * math.pi
        rr = 0.75 if k else 0.0
        ball(0.15, (rr * math.cos(a), rr * math.sin(a), 2.08 - (0.12 if k else 0)), "FFFFFF", scale=(1, 1, 0.3))


def mushroom_brown():
    cyl(0.35, 0.0, 1.0, "F3E2CF", r_top=0.3)
    cyl(1.3, 0.95, 1.4, "B87D48", r_top=1.15, bevel=0.2)


def flat_stone():
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3, radius=1.3, location=(0, 0, 0.3))
    o = active()
    o.scale = (1.3, 1.0, 0.42)
    lab.apply_scale(o)
    finish(o, "BDBACB", bevel=0.0)


def clover():
    """三つ葉のクローバー（葉の上に乗る）。"""
    cyl(0.06, 0.0, 1.2, "4C9A3F", verts=8, bevel=0.0)
    for k in range(3):
        a = k / 3 * 2 * math.pi + 0.4
        ball(0.6, (0.55 * math.cos(a), 0.55 * math.sin(a), 1.2), "5DB04A", scale=(1, 1, 0.12))
        ball(0.18, (0.6 * math.cos(a), 0.6 * math.sin(a), 1.27), "8DCB5C", scale=(1.2, 0.5, 0.1))


def daisy():
    """大きなデイジー（低めの花。花の真ん中に乗る）。"""
    cyl(0.1, 0.0, 1.4, "4C9A3F", verts=8, bevel=0.0)
    ball(0.25, (0.25, 0, 0.5), "4C9A3F", scale=(2, 0.7, 0.3))
    for k in range(12):
        a = k / 12 * 2 * math.pi
        ball(0.36, (0.85 * math.cos(a), 0.85 * math.sin(a), 1.45), "FFFFFF", scale=(1.7, 0.7, 0.18)) \
            .rotation_euler = (0, 0, a)
    cyl(0.62, 1.4, 1.62, "FFC21A", bevel=0.12)


def stump_small():
    cyl(1.3, 0.0, 1.6, "9A6B46", r_top=1.15)
    cyl(1.1, 1.6, 1.64, "F0CF98", bevel=0.0)
    for r in (0.75, 0.4):
        torus(r, 0.03, (0, 0, 1.64), (0, 0, 0), "C9935E")


def leaf():
    """落ち葉（地面に近い、平たい足場）。"""
    ball(1.4, (0, 0, 0.15), "E9A23B", scale=(1.6, 0.9, 0.1))
    box(2.2, 0.08, 0.05, (0, 0, 0.27), "C47A22", bevel=0.02)


def sunflower():
    """ひまわりの顔（大きな休憩用の足場）。"""
    cyl(0.25, 0.0, 2.2, "4C9A3F", verts=12, bevel=0.0)
    for k in range(16):
        a = k / 16 * 2 * math.pi
        o = ball(0.5, (1.55 * math.cos(a), 1.55 * math.sin(a), 2.2), "FFC21A", scale=(1.8, 0.8, 0.2))
    cyl(1.3, 2.15, 2.45, "7A4E2D", bevel=0.15)


def acorn_cap():
    """どんぐりの帽子を逆さにした小さな器……ではなく、どんぐり（小さい足場）。"""
    ball(0.7, (0, 0, 0.75), "C98B4F", scale=(1, 1, 1.1))
    ball(0.75, (0, 0, 1.35), "8E5E3C", scale=(1, 1, 0.55))
    cyl(0.08, 1.6, 1.9, "6B4433", verts=8, bevel=0.0)


ITEMS = [
    ("01_Mug", mug), ("02_Teacup", teacup), ("03_PaperCup", paper_cup), ("04_JamJar", jam_jar),
    ("05_HoneyJar", honey_jar), ("06_Apple", apple), ("07_Mikan", mikan), ("08_Onigiri", onigiri),
    ("09_Cupcake", cupcake), ("10_Sandwich", sandwich), ("11_Bento", bento), ("12_JuiceCan", juice_can),
    ("13_CookieTin", cookie_tin), ("14_Cheese", cheese), ("15_BreadRoll", bread_roll),
    ("16_MushroomRed", mushroom_red), ("17_MushroomBrown", mushroom_brown), ("18_FlatStone", flat_stone),
    ("19_Clover", clover), ("20_Daisy", daisy), ("21_Stump", stump_small), ("22_Leaf", leaf),
    ("23_Sunflower", sunflower), ("24_Acorn", acorn_cap),
]

if __name__ == "__main__":
    only = os.environ.get("ONLY")
    for name, fn in ITEMS:
        if only and only not in name:
            continue
        lab.clear()
        fn()
        lab.export(name, "Catalog")
    print("done")
