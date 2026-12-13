"""
見た目の比較用モデル（3つの様式）を作るスクリプト。

  A = ボクセル（全部ブロック）
  B = やわらかブロック（角を丸めた、少ない面数のかたまり）
  C = まる（なめらかな丸い形）

同じ物（足場5種・マシュマロ・木・花・草・茂み・岩）を、様式だけ変えて作る。
使い方: blender --background --factory-startup --python Art/Blender/build_stylelab.py

決まり（3様式共通）:
- 単位はUnityと同じ。Blender の Z が上。Blender の +X は Unity の -X（カメラから見える側）、-Y は Unity の -Z（同じく見える側）
- 足場は原点＝天面の中心、幅 1.8、地面は -1.44（＝マシュマロの約1.7倍の高さ）
- 飾り（木・花など）は原点＝根もと（地面）
- マテリアル名は「C_」＋色（例 C_F2493A）。Unity 側はこの名前から色を作る
- 大きさのはしご（マシュマロ＝1）: 足場 1.7〜2.5 / 花 1〜1.5 / 茂み 1.5 / 木 約10
"""
import bpy
import bmesh
import math
import os
import random

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "DesignLab", "Models", "StyleLab")
U = 0.18            # ボクセルの大きさ（足場・木）
US = 0.12           # 小さい物（マシュマロ・花・草）のボクセル
GROUND = -8 * U     # -1.44
R = 0.9             # 足場の半径（幅 1.8）

# ---------------------------------------------------------------- 色
WHITE = "FFF8F1"; CREAM = "FFF4E0"; INK = "2A2320"; CHEEK = "FF9DB0"
MELON_RED = "F2493A"; MELON_WHITE = "EAF5C8"; MELON_GREEN = "3E9A4A"; MELON_DARK = "2B7A3A"
SPONGE = "F2C27E"; CAKE_CREAM = "FFF6EC"; JAM = "E5484D"; BERRY = "F04A55"; BERRY_LEAF = "4FA544"; PLATE = "F3F0EA"
MUG = "3C9BE0"; COCOA = "6B4433"; FOAM = "F3E2CF"
PANCAKE = "E9AE5C"; PANCAKE_EDGE = "C98035"; PANCAKE_TOP = "EDB867"; SYRUP = "A2521E"; BUTTER = "FFE38A"
WICKER_A = "D9A066"; WICKER_B = "B87D48"; LID = "C98F55"; LID_SEAM = "9C6A3C"; CLOTH_R = "EE5A4E"; CLOTH_W = "FFF4E0"
TRUNK = "8E5E3C"; TRUNK_DARK = "74492D"; LEAF = "3FA35E"; LEAF_DARK = "2E8455"; LEAF_LIGHT = "62BE6A"
STEM = "4C9A3F"; PETAL = "FFF6E8"; PETAL_PINK = "FF8FB1"; FLOWER_CENTER = "FFB81F"
GRASS = "8DCB5C"; GRASS_DARK = "6FB04A"; ROCK = "BDBACB"; ROCK_DARK = "9C99AE"

# 様式 B / C の作り方の違い（同じ形の関数を、この数値だけ変えて使う）
STYLE = {
    "B": dict(verts=8, bevel=0.05, segs=2, ico=1, uvseg=8, rings=8, smooth=30, stripes=8),
    "C": dict(verts=40, bevel=0.09, segs=4, ico=3, uvseg=32, rings=16, smooth=70, stripes=16),
}
S = STYLE["B"]  # 今作っている様式（関数から参照）


# ---------------------------------------------------------------- 共通
def clear():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for m in list(bpy.data.meshes):
        bpy.data.meshes.remove(m)


def mat(hexc):
    name = "C_" + hexc.upper()
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
    return m


def finish(o, hexc=None, bevel=None, smooth=True):
    if hexc is not None:
        o.data.materials.clear()
        o.data.materials.append(mat(hexc))
    b = S["bevel"] if bevel is None else bevel
    if b > 0:
        mod = o.modifiers.new("Bevel", "BEVEL")
        mod.width = b
        mod.segments = S["segs"]
        mod.limit_method = "ANGLE"
        mod.angle_limit = math.radians(35)
    if smooth:
        bpy.context.view_layer.objects.active = o
        o.select_set(True)
        bpy.ops.object.shade_smooth_by_angle(angle=math.radians(S["smooth"]))
        o.select_set(False)
    return o


def active():
    return bpy.context.active_object


def apply_scale(o):
    bpy.context.view_layer.objects.active = o
    o.select_set(True)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    o.select_set(False)


def cyl(r, z0, z1, hexc, loc=(0, 0), r_top=None, verts=None, bevel=None):
    v = verts or S["verts"]
    h = z1 - z0
    if r_top is None:
        bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h, location=(loc[0], loc[1], (z0 + z1) / 2))
    else:
        bpy.ops.mesh.primitive_cone_add(vertices=v, radius1=r, radius2=r_top, depth=h,
                                        location=(loc[0], loc[1], (z0 + z1) / 2))
    o = active()
    if v <= 8:
        o.rotation_euler.z = math.pi / v   # 平らな面をカメラ側に向ける
        apply_scale(o)
    return finish(o, hexc, bevel)


def box(sx, sy, sz, center, hexc, rot_z=0.0, bevel=None, rot=None):
    bpy.ops.mesh.primitive_cube_add(size=1, location=center)
    o = active()
    o.scale = (sx, sy, sz)
    o.rotation_euler = rot if rot is not None else (0, 0, rot_z)
    apply_scale(o)
    b = S["bevel"] if bevel is None else bevel
    return finish(o, hexc, min(b, min(sx, sy, sz) * 0.45))


def ball(r, center, hexc, scale=(1, 1, 1), subdiv=None):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdiv or S["ico"], radius=r, location=center)
    o = active()
    o.scale = scale
    apply_scale(o)
    return finish(o, hexc, bevel=0.0)


def torus(major, minor, center, rotation, hexc):
    big = S["verts"] > 8
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor,
                                     major_segments=32 if big else 10, minor_segments=12 if big else 6,
                                     location=center, rotation=rotation)
    return finish(active(), hexc, bevel=0.0)


def export(name, style):
    objs = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        bpy.context.view_layer.objects.active = o
        o.select_set(True)
        for mod in list(o.modifiers):
            bpy.ops.object.modifier_apply(modifier=mod.name)
        o.select_set(False)
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    if len(objs) > 1:
        bpy.ops.object.join()
    j = active()
    j.name = name
    bpy.context.scene.cursor.location = (0, 0, 0)
    bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
    path = os.path.join(OUT, style)
    os.makedirs(path, exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(path, name + ".fbx"), use_selection=True, object_types={"MESH"},
        apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True,
        axis_forward="-Z", axis_up="Y", mesh_smooth_type="OFF", add_leaf_bones=False, bake_anim=False)
    print("exported", style, name)


# ---------------------------------------------------------------- A: ボクセル
class Vox:
    """ボクセルの集まりを、外に見える面だけのメッシュにする。"""
    FACES = [
        ((1, 0, 0), [(1, 0, 0), (1, 1, 0), (1, 1, 1), (1, 0, 1)]),
        ((-1, 0, 0), [(0, 0, 0), (0, 0, 1), (0, 1, 1), (0, 1, 0)]),
        ((0, 1, 0), [(0, 1, 0), (0, 1, 1), (1, 1, 1), (1, 1, 0)]),
        ((0, -1, 0), [(0, 0, 0), (1, 0, 0), (1, 0, 1), (0, 0, 1)]),
        ((0, 0, 1), [(0, 0, 1), (1, 0, 1), (1, 1, 1), (0, 1, 1)]),
        ((0, 0, -1), [(0, 0, 0), (0, 1, 0), (1, 1, 0), (1, 0, 0)]),
    ]

    def __init__(self, unit, offset):
        self.v = {}
        self.u = unit
        self.o = offset

    def set(self, i, j, k, c):
        self.v[(i, j, k)] = c

    def build(self, name="Vox"):
        bm = bmesh.new()
        cache, idx = {}, {}

        def vert(x, y, z):
            key = (x, y, z)
            if key not in cache:
                cache[key] = bm.verts.new((self.o[0] + x * self.u, self.o[1] + y * self.u, self.o[2] + z * self.u))
            return cache[key]

        for (i, j, k), c in self.v.items():
            for d, corners in Vox.FACES:
                if (i + d[0], j + d[1], k + d[2]) in self.v:
                    continue
                f = bm.faces.new([vert(i + a, j + b, k + e) for a, b, e in corners])
                f.material_index = idx.setdefault(c, len(idx))
        me = bpy.data.meshes.new(name)
        bm.to_mesh(me)
        bm.free()
        for c in sorted(idx, key=idx.get):
            me.materials.append(mat(c))
        o = bpy.data.objects.new(name, me)
        bpy.context.collection.objects.link(o)
        return o


def grid_r(i, j, n=10):
    return math.hypot(i - (n - 1) / 2, j - (n - 1) / 2)


def prop_vox():
    """足場用：10×10、上面が z=0、地面の1つ下まで。"""
    return Vox(U, (-5 * U, -5 * U, 0.0))


DEPTHS = range(0, 9)   # d=0 が一番上の段（k = -1 - d）


def A_watermelon():
    v = prop_vox()
    seeds = {(3, 5), (6, 4), (4, 3), (5, 6), (2, 4), (7, 5), (4, 7), (5, 2)}
    for d in DEPTHS:
        rad = 5.0 * math.sqrt(max(0.0, 1 - (d / 10.0) ** 2))
        for i in range(10):
            for j in range(10):
                r = grid_r(i, j)
                if r >= rad:
                    continue
                if d == 0:
                    c = MELON_RED if r < 3.4 else (MELON_WHITE if r < 4.1 else MELON_GREEN)
                    if (i, j) in seeds:
                        c = INK
                else:
                    a = math.atan2(j - 4.5, i - 4.5)
                    c = MELON_DARK if int((a + math.pi) / (2 * math.pi) * 10) % 2 else MELON_GREEN
                v.set(i, j, -1 - d, c)
    v.build()


def A_cake():
    v = prop_vox()
    drips = {0, 3, 5, 8}
    for d in DEPTHS:
        for i in range(10):
            for j in range(10):
                r = grid_r(i, j)
                if d >= 7:
                    if r < 5.0 if d == 7 else r < 3.8:
                        v.set(i, j, -1 - d, PLATE)
                    continue
                if r >= 4.6:
                    continue
                a = int((math.atan2(j - 4.5, i - 4.5) + math.pi) / (2 * math.pi) * 10)
                if d == 0:
                    c = CAKE_CREAM
                elif d == 1:
                    c = CAKE_CREAM if (a in drips or r < 3.5) else SPONGE
                elif d == 3:
                    c = CAKE_CREAM
                elif d == 4:
                    c = JAM
                else:
                    c = SPONGE
                v.set(i, j, -1 - d, c)
    for k in range(8):   # 縁にのせたいちご
        a = k / 8 * 2 * math.pi
        i, j = int(round(4.5 + 3.4 * math.cos(a))), int(round(4.5 + 3.4 * math.sin(a)))
        v.set(i, j, 0, BERRY)
        v.set(i, j, 1, BERRY_LEAF)
    v.build()


def A_mug():
    v = prop_vox()
    for d in DEPTHS:
        for i in range(10):
            for j in range(10):
                r = grid_r(i, j)
                if r >= 5.0:
                    continue
                if d == 0:
                    c = COCOA if r < 3.6 else MUG
                    if 2.4 < r < 3.6 and (i + j) % 3 == 0:
                        c = FOAM
                elif d == 3:
                    c = CREAM
                else:
                    c = MUG
                v.set(i, j, -1 - d, c)
                if d == 0 and r >= 3.6:
                    v.set(i, j, 0, MUG)   # 縁を一段高く
    for j in (4, 5):        # 取っ手（Blender +X = Unity のカメラ側）
        for k in range(-2, -8, -1):
            v.set(11, j, k, MUG)
        v.set(10, j, -2, MUG)
        v.set(10, j, -7, MUG)
    v.build()


def A_pancakes():
    v = prop_vox()
    syrup = set()
    rng = random.Random(4)
    for i in range(10):
        for j in range(10):
            if grid_r(i, j) < 2.6 + rng.random() * 0.8:
                syrup.add((i, j))
    for d in DEPTHS:
        for i in range(10):
            for j in range(10):
                r = grid_r(i, j)
                if d >= 7:
                    if r < 5.0 if d == 7 else r < 3.8:
                        v.set(i, j, -1 - d, PLATE)
                    continue
                lim = 4.8 if d % 2 == 0 else 4.4
                if r >= lim:
                    continue
                if d == 0:
                    c = SYRUP if (i, j) in syrup else PANCAKE_TOP
                else:
                    c = PANCAKE_EDGE if r > lim - 1.0 else PANCAKE
                    a = int((math.atan2(j - 4.5, i - 4.5) + math.pi) / (2 * math.pi) * 9)
                    if d <= 2 and a in (1, 5) and r > lim - 1.0:
                        c = SYRUP    # たれたシロップ
                v.set(i, j, -1 - d, c)
    for i in (5, 6):
        for j in (3, 4):
            v.set(i, j, 0, BUTTER)
    v.build()


def A_basket():
    v = prop_vox()
    for d in DEPTHS:
        for i in range(10):
            for j in range(10):
                if d == 0:
                    c = LID_SEAM if i in (4, 5) and False else (LID if i != 5 else LID_SEAM)
                else:
                    c = WICKER_A if (i + j + d) % 2 == 0 else WICKER_B
                    if d == 1:
                        c = LID_SEAM
                v.set(i, j, -1 - d, c)
    for i in range(2, 8):    # 前にのぞく布（ギンガム）
        v.set(i, -1, -1, CLOTH_R if i % 2 == 0 else CLOTH_W)
        v.set(i, -1, -2, CLOTH_W if i % 2 == 0 else CLOTH_R)
        v.set(i, -1, -3, CLOTH_R if i % 2 == 0 else CLOTH_W)
    v.build()


def A_marshmallow():
    v = Vox(US, (-3 * US, -3 * US, 0.0))
    for i in range(6):
        for j in range(6):
            for k in range(7):
                corner = i in (0, 5) and j in (0, 5)
                if corner and k == 6:
                    continue
                c = WHITE
                if j == 0 and k == 4 and i in (1, 4):
                    c = INK
                if j == 0 and k == 3 and i in (0, 5):
                    c = CHEEK
                v.set(i, j, k, c)
    v.build()


def A_tree():
    v = Vox(U, (0, 0, 0))
    rng = random.Random(11)
    for k in range(0, 34):
        for i in range(-2, 2):
            for j in range(-2, 2):
                v.set(i, j, k, TRUNK_DARK if rng.random() < 0.25 else TRUNK)
    blobs = [((0, 0, 36), 12), ((7, 3, 31), 8), ((-6, -4, 32), 8), ((2, -6, 40), 7)]
    for (cx, cy, cz), rad in blobs:
        for i in range(cx - rad, cx + rad + 1):
            for j in range(cy - rad, cy + rad + 1):
                for k in range(cz - rad, cz + rad + 1):
                    if (i - cx) ** 2 + (j - cy) ** 2 + ((k - cz) * 1.25) ** 2 < rad * rad:
                        c = LEAF_LIGHT if k > cz + rad * 0.35 else (LEAF_DARK if k < cz - rad * 0.2 else LEAF)
                        v.set(i, j, k, c)
    v.build()


def A_flower(petal):
    v = Vox(US, (-2.5 * US, -2.5 * US, 0.0))
    for k in range(7):
        v.set(2, 2, k, STEM)
    v.set(3, 2, 2, STEM)
    v.set(4, 2, 3, STEM)
    for i in range(5):
        for j in range(5):
            if abs(i - 2) + abs(j - 2) <= 2:
                v.set(i, j, 7, FLOWER_CENTER if (i, j) == (2, 2) else petal)
    v.set(2, 2, 8, FLOWER_CENTER)
    v.build()


def A_tuft():
    v = Vox(US, (-2 * US, -2 * US, 0.0))
    rng = random.Random(5)
    for (i, j) in [(0, 1), (1, 3), (2, 0), (2, 2), (3, 1), (3, 3), (1, 1)]:
        for k in range(rng.randint(2, 5)):
            v.set(i, j, k, GRASS if k > 0 else GRASS_DARK)
    v.build()


def A_bush():
    v = Vox(U, (0, 0, 0))
    for (cx, cy, cz), rad in [((0, 0, 3), 4), ((3, 1, 2), 3), ((-3, -1, 2), 3)]:
        for i in range(cx - rad, cx + rad + 1):
            for j in range(cy - rad, cy + rad + 1):
                for k in range(0, cz + rad + 1):
                    if (i - cx) ** 2 + (j - cy) ** 2 + (k - cz) ** 2 < rad * rad:
                        v.set(i, j, k, LEAF_LIGHT if k >= cz + 2 else LEAF)
    v.build()


def A_rock():
    v = Vox(U, (0, 0, 0))
    for i in range(-2, 2):
        for j in range(-1, 2):
            for k in range(0, 2):
                if k == 1 and (i in (-2, 1)):
                    continue
                v.set(i, j, k, ROCK if k == 1 else ROCK_DARK)
    v.build()


# ---------------------------------------------------------------- B / C: かたまり・まる
def dome(r, bottom, top_hex, stripe_a, stripe_b):
    """上が平らな半球（スイカ）。側面は縦じま。"""
    bpy.ops.mesh.primitive_uv_sphere_add(segments=S["uvseg"], ring_count=S["rings"], radius=r, location=(0, 0, 0))
    o = active()
    o.scale = (1, 1, -bottom / r)
    apply_scale(o)
    bm = bmesh.new()
    bm.from_mesh(o.data)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z > 1e-4], context="VERTS")
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0)
    for f in bm.faces:
        c = f.calc_center_median()
        if f.normal.z > 0.99 and abs(c.z) < 1e-3:
            f.material_index = 0
        else:
            a = math.atan2(c.y, c.x)
            f.material_index = 2 if int((a + math.pi) / (2 * math.pi) * S["stripes"]) % 2 else 1
    bm.to_mesh(o.data)
    bm.free()
    for h in (top_hex, stripe_a, stripe_b):
        o.data.materials.append(mat(h))
    return finish(o)


def BC_watermelon():
    dome(R, -1.62, MELON_GREEN, MELON_GREEN, MELON_DARK)
    cyl(R - 0.07, -0.02, 0.006, MELON_WHITE, bevel=0.0)
    cyl(R - 0.15, -0.02, 0.012, MELON_RED, bevel=0.0)
    for k in range(8):
        a = k / 8 * 2 * math.pi + 0.3
        rr = 0.45 if k % 2 else 0.28
        ball(0.05, (rr * math.cos(a), rr * math.sin(a), 0.012), INK, scale=(1.5, 0.8, 0.35))


def BC_cake():
    cyl(1.0, GROUND - 0.2, GROUND + 0.12, PLATE)
    cyl(0.84, GROUND + 0.1, -0.12, SPONGE)
    cyl(0.86, -0.78, -0.66, CAKE_CREAM)
    cyl(0.855, -0.84, -0.78, JAM, bevel=0.01)
    cyl(0.9, -0.16, 0.0, CAKE_CREAM)
    for k in range(10):   # 縁からたれるクリーム
        if k % 3 == 1:
            continue
        a = k / 10 * 2 * math.pi
        box(0.16, 0.16, 0.22, (0.86 * math.cos(a), 0.86 * math.sin(a), -0.2), CAKE_CREAM, rot_z=a)
    for k in range(8):    # いちご
        a = k / 8 * 2 * math.pi
        p = (0.66 * math.cos(a), 0.66 * math.sin(a))
        ball(0.12, (p[0], p[1], 0.06), BERRY, scale=(1, 1, 1.15))
        ball(0.06, (p[0], p[1], 0.18), BERRY_LEAF, scale=(1.3, 1.3, 0.5))


def BC_mug():
    v = S["verts"]
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=R, depth=0.07 - (GROUND - 0.2), location=(0, 0, (0.07 + GROUND - 0.2) / 2))
    o = active()
    if v <= 8:
        o.rotation_euler.z = math.pi / v
        apply_scale(o)
    bm = bmesh.new()
    bm.from_mesh(o.data)
    top = max(bm.faces, key=lambda f: f.calc_center_median().z)
    bmesh.ops.inset_individual(bm, faces=[top], thickness=0.13, depth=0.0)
    for vt in top.verts:
        vt.co.z -= 0.07
    top.material_index = 1
    bm.to_mesh(o.data)
    bm.free()
    o.data.materials.append(mat(MUG))
    o.data.materials.append(mat(COCOA))
    finish(o)
    cyl(R + 0.01, -0.75, -0.55, CREAM, bevel=0.02)
    torus(0.36, 0.1, (R + 0.12, 0, -0.65), (math.radians(90), 0, 0), MUG)
    for k in range(5):   # ミルクの泡
        a = k / 5 * 2 * math.pi + 0.5
        ball(0.11, (0.48 * math.cos(a), 0.48 * math.sin(a), 0.0), FOAM, scale=(1.3, 1.3, 0.35))


def BC_pancakes():
    cyl(1.0, GROUND - 0.2, GROUND + 0.12, PLATE)
    rng = random.Random(3)
    z = GROUND + 0.12
    n = 7
    h = (0.0 - z) / n
    for k in range(n):
        r = 0.88 if k % 2 == 0 else 0.84
        off = (rng.uniform(-0.03, 0.03), rng.uniform(-0.03, 0.03))
        cyl(r, z, z + h + 0.01, PANCAKE if k < n - 1 else PANCAKE_TOP, loc=off, bevel=min(0.07, S["bevel"]))
        z += h
    cyl(0.55, -0.02, 0.008, SYRUP, bevel=0.0)
    for a in (0.6, 2.3, 4.1):      # たれたシロップ
        box(0.14, 0.1, 0.42, (0.84 * math.cos(a), 0.84 * math.sin(a), -0.17), SYRUP, rot_z=a, bevel=0.04)
    box(0.34, 0.34, 0.12, (0.18, -0.16, 0.05), BUTTER, rot_z=0.35)


def BC_basket():
    z = GROUND - 0.2
    k = 0
    while z < -0.1:
        inset = 0.0 if k % 2 == 0 else 0.03
        box(2 * R - inset, 2 * R - inset, 0.17, (0, 0, z + 0.085), WICKER_A if k % 2 == 0 else WICKER_B)
        z += 0.16
        k += 1
    box(2 * R + 0.04, 2 * R + 0.04, 0.12, (0, 0, -0.16), LID_SEAM)
    box(R - 0.01, 2 * R, 0.11, (-R / 2, 0, -0.055), LID)
    box(R - 0.01, 2 * R, 0.11, (R / 2, 0, -0.055), LID)
    for i in range(6):    # 前にのぞくギンガムの布
        c = CLOTH_R if i % 2 == 0 else CLOTH_W
        box(0.2, 0.05, 0.36, (-0.5 + i * 0.2, -R - 0.03, -0.2), c, bevel=0.01)
    for s in (-1, 1):     # 横の取っ手
        torus(0.22, 0.05, (s * (R + 0.02), 0, -0.3), (0, math.radians(90), 0), WICKER_B)


def BC_marshmallow():
    if S["verts"] <= 8:
        box(0.72, 0.72, 0.84, (0, 0, 0.42), WHITE, bevel=0.12)
        face_y = -0.36
    else:
        bpy.ops.mesh.primitive_cylinder_add(vertices=40, radius=0.37, depth=0.84, location=(0, 0, 0.42))
        o = active()
        finish(o, WHITE, bevel=0.17)
        face_y = -0.37
    for s in (-1, 1):
        ball(0.05, (s * 0.14, face_y, 0.5), INK, scale=(0.8, 0.4, 1.3), subdiv=2)
        ball(0.06, (s * 0.25, face_y + 0.01, 0.38), CHEEK, scale=(1.2, 0.3, 0.7), subdiv=2)


def BC_tree():
    cyl(0.6, -0.3, 6.0, TRUNK, r_top=0.42)
    cs = [((0, 0, 6.6), 2.4, LEAF), ((1.4, 0.6, 5.6), 1.7, LEAF_DARK), ((-1.3, -0.8, 5.8), 1.8, LEAF_DARK),
          ((0.3, -1.1, 7.4), 1.6, LEAF_LIGHT)]
    for c, r, h in cs:
        ball(r, c, h, scale=(1, 1, 0.85))


def BC_flower(petal):
    cyl(0.035, 0.0, 0.95, STEM, verts=8, bevel=0.0)
    ball(0.12, (0.1, 0, 0.35), STEM, scale=(1.6, 0.6, 0.3))
    for k in range(5):
        a = k / 5 * 2 * math.pi
        if S["verts"] <= 8:
            box(0.16, 0.12, 0.05, (0.13 * math.cos(a), 0.13 * math.sin(a), 0.97), petal, rot_z=a, bevel=0.02)
        else:
            ball(0.1, (0.13 * math.cos(a), 0.13 * math.sin(a), 0.97), petal, scale=(1.3, 1.0, 0.4))
    ball(0.08, (0, 0, 1.0), FLOWER_CENTER, scale=(1, 1, 0.6))


def BC_tuft():
    rng = random.Random(5)
    for k in range(6):
        a = rng.uniform(0, math.tau)
        h = rng.uniform(0.35, 0.65)
        tilt = math.radians(rng.uniform(6, 18))
        if S["verts"] <= 8:
            box(0.08, 0.05, h, (0.1 * math.cos(a), 0.1 * math.sin(a), h / 2), GRASS,
                rot=(tilt * math.cos(a + 1.6), tilt * math.sin(a + 1.6), a), bevel=0.02)
        else:
            bpy.ops.mesh.primitive_cone_add(vertices=8, radius1=0.06, radius2=0.0, depth=h,
                                            location=(0.1 * math.cos(a), 0.1 * math.sin(a), h / 2),
                                            rotation=(tilt * math.cos(a + 1.6), tilt * math.sin(a + 1.6), a))
            finish(active(), GRASS, bevel=0.0)


def BC_bush():
    ball(0.7, (0, 0, 0.45), LEAF)
    ball(0.55, (0.65, 0.2, 0.35), LEAF_DARK)
    ball(0.5, (-0.55, -0.3, 0.3), LEAF)
    ball(0.35, (0.1, -0.3, 0.95), LEAF_LIGHT)


def BC_rock():
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1 if S["verts"] <= 8 else 2, radius=0.35, location=(0, 0, 0.1))
    o = active()
    o.scale = (1.3, 1.0, 0.6)
    apply_scale(o)
    finish(o, ROCK, bevel=0.0, smooth=S["verts"] > 8)


# ---------------------------------------------------------------- 実行
MODELS = [
    ("Watermelon", A_watermelon, BC_watermelon),
    ("Cake", A_cake, BC_cake),
    ("Mug", A_mug, BC_mug),
    ("Pancakes", A_pancakes, BC_pancakes),
    ("Basket", A_basket, BC_basket),
    ("Marshmallow", A_marshmallow, BC_marshmallow),
    ("Tree", A_tree, BC_tree),
    ("FlowerWhite", lambda: A_flower(PETAL), lambda: BC_flower(PETAL)),
    ("FlowerPink", lambda: A_flower(PETAL_PINK), lambda: BC_flower(PETAL_PINK)),
    ("Tuft", A_tuft, BC_tuft),
    ("Bush", A_bush, BC_bush),
    ("Rock", A_rock, BC_rock),
]

if __name__ == "__main__":
    for name, a, bc in MODELS:
        clear()
        a()
        export(name, "A")
        for key in ("B", "C"):
            S = STYLE[key]
            clear()
            bc()
            export(name, key)
    print("done")
