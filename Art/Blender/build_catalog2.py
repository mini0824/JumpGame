"""
足場の候補カタログ 第2弾（様式 C まる）。第1弾への感想を受けて、直した物と新しい物。
使い方: blender --background --factory-startup --python Art/Blender/build_catalog2.py
書き出し先: Assets/DesignLab/Models/StyleLab/Catalog2/

感想と直し方:
- ジャム → イチゴの絵のラベルを正面に。布のふたは水玉
- はちみつ → ハチの巣もようのラベルと小さなハチ、ふたから垂れるはちみつ
- 紙コップ → 柄なしの白。ジュースはふちより下に
- カップケーキ → マシュマロが見えるよう、チョコとイチゴ（濃いピンク）
- チーズ → 細長いくさび形（正三角形をやめる）。上と横に穴
- お弁当箱 → キンパ（切り口）・桜もち・重箱・鏡もち に入れ替え
- クッキー缶・おにぎり・落ち葉 → やめる。プリン・メロンパン・食パンを追加
- 原っぱの物は「上の面の高さ」をそろえる（約 2.4 ＝ マグカップと同じくらい）
  きのこは軸が見えるように、石は背の高い立石、花は色ちがい、ひまわりは作り直し

カメラから見える側は Blender の +X と +Y の間（ラベルなどの正面はこの向き）。
"""
import math
import os
import random
import sys

sys.path.insert(0, os.path.dirname(__file__))
import build_stylelab as lab  # noqa: E402
import bpy  # noqa: E402
import bmesh  # noqa: E402

lab.S = lab.STYLE["C"]
cyl, box, ball, torus, finish, active = lab.cyl, lab.box, lab.ball, lab.torus, lab.finish, lab.active
INK = lab.INK
TOP = 2.4                         # 原っぱの物の上の面の高さ
FRONT = math.radians(45)          # カメラ正面の向き（Blender の +X と +Y の間）


def front(r, z, a_off=0.0):
    """円柱の正面（カメラ側）の表面の点。"""
    a = FRONT + a_off
    return (r * math.cos(a), r * math.sin(a), z)


def decal_ball(r_surface, z, size, hexc, a_off=0.0, flat=0.25, scale=(1, 1)):
    """円柱の表面に貼る、平たい丸（ラベルの絵）。"""
    x, y, zz = front(r_surface, z, a_off)
    o = ball(size, (x, y, zz), hexc, scale=(flat * scale[0], 1.0 * scale[0], 1.0 * scale[1]))
    o.rotation_euler = (0, 0, FRONT + a_off)
    return o


def hollow_top(o, inset, depth, inner_hex):
    """円柱の上の面を内側に一段へこませ、中身の色にする（カップ・瓶）。"""
    bm = bmesh.new()
    bm.from_mesh(o.data)
    top = max(bm.faces, key=lambda f: f.calc_center_median().z)
    bmesh.ops.inset_individual(bm, faces=[top], thickness=inset, depth=0.0)
    for v in top.verts:
        v.co.z -= depth
    top.material_index = 1
    bm.to_mesh(o.data)
    bm.free()
    o.data.materials.append(lab.mat(inner_hex))


def boolean_holes(target, holes):
    """球で穴を開ける（チーズ）。"""
    for (c, r) in holes:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=12, radius=r, location=c)
        cutter = active()
        mod = target.modifiers.new("hole", "BOOLEAN")
        mod.operation = "DIFFERENCE"
        mod.object = cutter
        bpy.context.view_layer.objects.active = target
        target.select_set(True)
        bpy.ops.object.modifier_apply(modifier=mod.name)
        target.select_set(False)
        bpy.data.objects.remove(cutter, do_unlink=True)


# ================================================================ ピクニックの物
def jam_jar():
    cyl(0.95, 0.0, 2.0, "C8243A")                       # 中のジャム（瓶ごしの色）
    cyl(0.98, 0.55, 1.55, "FFF8EE", bevel=0.03)          # 白いラベルの帯
    cyl(0.9, 2.0, 2.35, "E9C08A")                        # ふた
    cyl(1.18, 2.28, 2.4, "E8453E", bevel=0.04)           # 布
    for k in range(10):                                  # 布の水玉
        a = k / 10 * 2 * math.pi
        ball(0.07, (1.05 * math.cos(a), 1.05 * math.sin(a), 2.41), "FFF4E0", scale=(1, 1, 0.3))
    torus(0.93, 0.045, (0, 0, 2.18), (0, 0, 0), "FFF4E0")   # ひも
    # ラベルのイチゴ（正面）
    decal_ball(1.0, 1.0, 0.3, "E8323F", scale=(1.0, 1.15))
    for k in (-1, 0, 1):
        decal_ball(1.02, 1.33, 0.09, "3E9A4A", a_off=k * 0.12, scale=(1.4, 0.6))
    for (da, dz) in [(-0.1, 1.05), (0.08, 1.12), (0.0, 0.9), (0.12, 0.95), (-0.08, 0.86)]:
        decal_ball(1.04, dz, 0.025, "FFE38A", a_off=da)


def honey_jar():
    lab.S = dict(lab.STYLE["C"], verts=6)
    cyl(0.95, 0.0, 1.9, "F2A81D")
    o = cyl(0.97, 0.45, 1.45, "FFF4E0", bevel=0.03)      # ラベル
    lab.S = lab.STYLE["C"]
    cyl(0.82, 1.9, 2.3, "8A5A33")                        # ふた（木）
    for (dx, dz, l) in [(0.0, 0, 0.55), (0.22, 0, 0.35), (-0.2, 0, 0.25)]:   # 垂れるはちみつ
        x, y, _ = front(0.84, 0)
        tx, ty = -math.sin(FRONT), math.cos(FRONT)
        cyl(0.08, 2.0 - l, 2.05, "F7B733", loc=(x + tx * dx, y + ty * dx), bevel=0.0)
        ball(0.11, (x + tx * dx, y + ty * dx, 2.0 - l), "F7B733")
    ball(0.82, (0, 0, 2.3), "F7B733", scale=(1, 1, 0.12))   # ふたの上のはちみつ
    # ラベルのハチの巣もよう（六角形3つ）とハチ
    for (da, dz) in [(-0.16, 1.0), (0.16, 1.0), (0.0, 0.72)]:
        x, y, z = front(0.99, dz, da)
        bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=0.16, depth=0.06, location=(x, y, z),
                                            rotation=(math.pi / 2, 0, FRONT + da + math.pi / 2))
        finish(active(), "F2A81D", bevel=0.01)
    bx, by, bz = front(1.05, 1.28, 0.05)
    ball(0.13, (bx, by, bz), "FFD23F", scale=(1.4, 1, 1))
    for s in (-0.07, 0.07):
        box(0.05, 0.28, 0.26, (bx + s * math.cos(FRONT + math.pi / 2), by + s * math.sin(FRONT + math.pi / 2), bz),
            INK, rot_z=FRONT, bevel=0.02)
    ball(0.09, (bx, by, bz + 0.15), "FFFFFF", scale=(0.6, 1.6, 0.5))   # 羽


def paper_cup():
    bpy.ops.mesh.primitive_cone_add(vertices=40, radius1=0.78, radius2=1.0, depth=2.6, location=(0, 0, 1.3))
    o = active()
    o.data.materials.append(lab.mat("FFFFFF"))
    hollow_top(o, 0.06, 0.32, "FF9F1C")                  # オレンジジュース（ふちより下）
    finish(o)
    torus(1.0, 0.05, (0, 0, 2.6), (0, 0, 0), "FFFFFF")   # ふちの巻き
    cyl(0.79, 0.0, 0.08, "EDEAE4", bevel=0.02)


def cupcake(frost, top_hex, accent):
    cyl(0.75, 0.0, 1.0, "F5F0E8", r_top=0.95)            # 紙のカップ
    for k in range(16):                                  # 紙のひだ
        a = k / 16 * 2 * math.pi
        box(0.05, 0.05, 1.0, (0.86 * math.cos(a), 0.86 * math.sin(a), 0.5), "E5DDD0", rot_z=a, bevel=0.02)
    ball(1.0, (0, 0, 1.08), frost, scale=(1, 1, 0.42))
    ball(0.72, (0, 0, 1.42), frost, scale=(1, 1, 0.38))
    ball(0.42, (0, 0, 1.68), frost, scale=(1, 1, 0.4))
    ball(0.22, (0.45, -0.2, 1.75), top_hex)              # イチゴやチェリー
    rnd = random.Random(5)
    for k in range(14):                                  # トッピングの粒
        a, r = rnd.random() * 2 * math.pi, 0.45 + rnd.random() * 0.4
        box(0.13, 0.04, 0.04, (r * math.cos(a), r * math.sin(a), 1.28 + (0.85 - r) * 0.5), accent,
            rot_z=rnd.random() * 3, bevel=0.015)


def cheese():
    # 細長いくさび（先が細い二等辺三角形）を押し出す
    bm = bmesh.new()
    L, W, H = 2.9, 1.7, 1.3
    pts = [(-L * 0.45, 0.0), (L * 0.55, -W / 2), (L * 0.55, W / 2)]
    bot = [bm.verts.new((x, y, 0)) for x, y in pts]
    top = [bm.verts.new((x, y, H)) for x, y in pts]
    bm.faces.new(bot[::-1])
    bm.faces.new(top)
    for i in range(3):
        j = (i + 1) % 3
        bm.faces.new((bot[i], bot[j], top[j], top[i]))
    me = bpy.data.meshes.new("cheese")
    bm.to_mesh(me)
    bm.free()
    o = bpy.data.objects.new("cheese", me)
    bpy.context.collection.objects.link(o)
    o.rotation_euler = (0, 0, math.radians(-30))
    lab.apply_scale(o)
    holes = [((0.5, 0.1, H + 0.05), 0.28), ((0.0, -0.25, H + 0.02), 0.18), ((1.0, 0.45, H + 0.05), 0.2),
             ((0.7, -0.9, 0.55), 0.25), ((1.2, -0.55, 0.3), 0.17), ((0.15, -0.55, 0.85), 0.15),
             ((1.45, 0.0, 0.7), 0.22)]
    # 穴の位置も同じだけ回す
    rz = math.radians(-30)
    holes = [((x * math.cos(rz) - y * math.sin(rz), x * math.sin(rz) + y * math.cos(rz), z), r) for (x, y, z), r in holes]
    boolean_holes(o, holes)
    o.data.materials.append(lab.mat("FFD34D"))
    finish(o, bevel=0.06)


def kimbap():
    # 輪切りのキンパ（のり・ごはん・具）
    cyl(1.2, 0.0, 0.95, "1F2B24", bevel=0.06)
    cyl(1.08, 0.0, 0.99, "FFFDF6", bevel=0.05)
    fill = [((0.0, 0.0), 0.2, "FFD23F"), ((0.36, 0.12), 0.15, "FF8A3D"), ((-0.3, 0.25), 0.16, "4FA544"),
            ((-0.1, -0.36), 0.17, "F48FB1"), ((0.3, -0.3), 0.13, "8E5E3C"), ((-0.4, -0.12), 0.12, "FFD23F")]
    for (x, y), r, h in fill:
        cyl(r, 0.0, 1.01, h, loc=(x, y), bevel=0.03)
    rnd = random.Random(2)
    for k in range(10):                                  # ごま
        a, r = rnd.random() * 2 * math.pi, 0.75 + rnd.random() * 0.25
        ball(0.035, (r * math.cos(a), r * math.sin(a), 1.0), "E9D8B0", scale=(1.6, 1, 0.5))


def sakura_mochi():
    ball(1.05, (0, 0, 0.62), "F6A9BE", scale=(1.15, 0.9, 0.6))   # 道明寺（つぶつぶ）
    rnd = random.Random(4)
    for k in range(40):
        u, v = rnd.random() * 2 * math.pi, rnd.random() * 1.2
        ball(0.07, (1.15 * 1.05 * math.sin(v) * math.cos(u), 0.9 * 1.05 * math.sin(v) * math.sin(u),
                    0.62 + 0.6 * 1.05 * math.cos(v)), "F8B8CA")
    # 葉っぱで半分くるむ（裏側＝カメラの反対）
    o = ball(1.12, (0, 0, 0.6), "6E9A4E", scale=(1.22, 0.98, 0.64))
    bm = bmesh.new()
    bm.from_mesh(o.data)
    d = (math.cos(FRONT), math.sin(FRONT))
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.x * d[0] + v.co.y * d[1] > -0.1], context="VERTS")
    bm.to_mesh(o.data)
    bm.free()
    for k in range(5):                                   # 葉脈
        a = FRONT + math.pi + (k - 2) * 0.35
        box(0.9, 0.04, 0.04, (0.75 * math.cos(a), 0.75 * math.sin(a), 0.75), "557E3D", rot_z=a, bevel=0.01)


def jubako():
    # 重箱（黒と朱の漆、金の線）
    box(2.6, 2.6, 1.1, (0, 0, 0.55), "B8302A", bevel=0.1)
    box(2.64, 2.64, 1.0, (0, 0, 1.6), "B8302A", bevel=0.1)
    box(2.68, 2.68, 0.3, (0, 0, 2.2), "1E1A1A", bevel=0.1)       # ふた
    for z in (1.1, 2.06):
        box(2.66, 2.66, 0.04, (0, 0, z), "E2B75A", bevel=0.01)
    ball(0.34, (0.0, 0.0, 2.36), "E2B75A", scale=(1, 1, 0.12))  # ふたの家紋風の丸（金）
    for k in range(5):
        a = k / 5 * 2 * math.pi
        ball(0.14, (0.3 * math.cos(a), 0.3 * math.sin(a), 2.37), "E2B75A", scale=(1, 1, 0.15))
    # 風呂敷の結び目（後ろの角）
    ball(0.35, (-1.0, 1.0, 2.45), "3C6FB0", scale=(1.2, 1.2, 0.7))
    ball(0.25, (-1.3, 1.25, 2.55), "3C6FB0", scale=(1.6, 0.6, 0.5))


def kagami_mochi():
    cyl(1.3, 0.0, 0.5, "E9D3A8", bevel=0.06)             # 三方（木の台）
    cyl(1.5, 0.5, 0.62, "F2DEB6", bevel=0.04)
    o = box(2.4, 2.4, 0.05, (0, 0, 0.66), "FFFFFF", bevel=0.0)    # 四方紅（白い紙）
    o.rotation_euler = (0, 0, math.radians(45))
    ball(1.15, (0, 0, 0.95), "FFFDF7", scale=(1, 1, 0.42))  # 下のもち
    ball(0.85, (0, 0, 1.38), "FFFDF7", scale=(1, 1, 0.42))  # 上のもち
    ball(0.48, (0, 0, 1.92), "FF9A2E", scale=(1, 1, 0.82))  # だいだい
    ball(0.22, (0.22, 0.05, 2.3), "4FA544", scale=(1.6, 0.6, 0.25))


def pudding():
    cyl(1.45, 0.0, 0.14, "FFFFFF", bevel=0.05)           # お皿
    cyl(1.0, 0.14, 1.5, "FFD978", r_top=0.78, bevel=0.1)
    cyl(0.79, 1.45, 1.62, "8A4A1E", bevel=0.07)          # カラメル
    for (a, l) in [(0.3, 0.45), (1.6, 0.3), (-0.9, 0.55), (2.6, 0.35)]:   # 垂れたカラメル
        r = 0.82 + l * 0.12
        cyl(0.07, 1.45 - l, 1.55, "8A4A1E", loc=(r * math.cos(a), r * math.sin(a)), bevel=0.0)
        ball(0.09, (r * math.cos(a), r * math.sin(a), 1.45 - l), "8A4A1E")
    ball(0.38, (0.15, 0.25, 1.75), "FFFFFF", scale=(1, 1, 0.55))  # 生クリーム
    ball(0.18, (0.15, 0.25, 2.02), "D6233A")                       # さくらんぼ
    cyl(0.025, 2.0, 2.35, "4C7A2F", loc=(0.22, 0.28), verts=8, bevel=0.0)


def melon_pan():
    o = ball(1.25, (0, 0, 0.35), "F2C76B", scale=(1, 1, 0.68))
    ball(1.2, (0, 0, 0.2), "D9973E", scale=(1.02, 1.02, 0.4))     # 下の焼き色
    for k in (-2, -1, 0, 1, 2):                          # 格子の溝
        for rot in (math.radians(45), math.radians(-45)):
            d = k * 0.42
            x, y = d * math.cos(rot + math.pi / 2), d * math.sin(rot + math.pi / 2)
            ln = 2 * math.sqrt(max(0.05, 1.25 ** 2 - d * d)) * 0.92
            o2 = box(ln, 0.06, 0.05, (x, y, 0.35 + 0.82 * math.sqrt(max(0, 1 - (d / 1.25) ** 2)) - 0.02),
                     "D9A04E", rot_z=rot, bevel=0.02)
    rnd = random.Random(9)
    for k in range(30):                                  # 砂糖のつぶ
        a, r = rnd.random() * 2 * math.pi, rnd.random() * 1.0
        z = 0.35 + 0.85 * math.sqrt(max(0, 1 - (r / 1.25) ** 2))
        ball(0.03, (r * math.cos(a), r * math.sin(a), z), "FFF8EE")


def shokupan():
    # 山型食パン一斤（切り口を正面に）
    box(1.7, 3.0, 1.4, (0, 0, 0.7), "C97A34", bevel=0.18)
    for y in (-0.75, 0.75):
        o = ball(0.9, (0, y, 1.35), "C97A34", scale=(0.95, 0.9, 0.62))
    # 正面の切り口（白い面）
    x, y, _ = front(0, 0)
    box(1.5, 0.04, 1.25, (0.0, 1.52, 0.72), "FFF6E2", bevel=0.05)
    ball(0.72, (0.0, 1.52, 1.35), "FFF6E2", scale=(0.95, 0.03, 0.6))


# ================================================================ 原っぱの物（上の面＝TOP）
def mushroom(cap_hex, stem_hex, dots):
    cyl(0.5, 0.0, TOP - 0.55, stem_hex, r_top=0.4)       # 太めの軸（上から見ても見える）
    torus(0.45, 0.08, (0, 0, TOP - 0.9), (0, 0, 0), stem_hex)  # つば
    cyl(0.95, TOP - 0.65, TOP - 0.52, "EFE1C6", bevel=0.05)     # かさの裏（ひだ）
    ball(1.0, (0, 0, TOP - 0.6), cap_hex, scale=(1, 1, 0.6))
    if dots:
        rnd = random.Random(1)
        for k in range(9):
            a, r = k / 9 * 2 * math.pi + rnd.random() * 0.3, 0.55 + rnd.random() * 0.25
            z = TOP - 0.6 + 0.6 * math.sqrt(max(0, 1 - r * r))
            ball(0.12, (r * math.cos(a), r * math.sin(a), z), "FFFFFF", scale=(1, 1, 0.35))
        ball(0.15, (0, 0, TOP - 0.02), "FFFFFF", scale=(1, 1, 0.3))


def tall_stone():
    """平たい石を積んだケルン（上の面は平ら）。"""
    stones = [(1.25, 0.55, "A9A5BA", 0.0), (1.05, 0.55, "BDB9CC", 0.12), (0.95, 0.5, "B0ACC2", -0.1),
              (0.85, 0.45, "C9C5D6", 0.08)]
    z = 0.0
    for k, (r, h, hexc, dx) in enumerate(stones):
        hh = h if k < len(stones) - 1 else TOP - z
        o = ball(r, (dx, -dx * 0.5, z + hh / 2), hexc, scale=(1.0, 0.85, hh / (2 * r)))
        z += hh * 0.92
    ball(0.3, (1.1, 0.6, 0.12), "9C98AE", scale=(1, 0.8, 0.55))


def clover(n):
    cyl(0.09, 0.0, TOP, "4C9A3F", verts=12, bevel=0.0)
    for k in range(n):
        a = k / n * 2 * math.pi + 0.4
        for s in (-1, 1):   # ハート形 = 2つの丸
            b = a + s * 0.33
            ball(0.42, (0.5 * math.cos(b), 0.5 * math.sin(b), TOP), "4FAE48" if n == 3 else "5FC253",
                 scale=(1, 1, 0.12))
        ball(0.15, (0.55 * math.cos(a), 0.55 * math.sin(a), TOP + 0.06), "8DD46F", scale=(1.6, 0.5, 0.1)) \
            .rotation_euler = (0, 0, a)
    ball(0.12, (0, 0, TOP + 0.02), "3E8A36", scale=(1, 1, 0.4))


def daisy(petal, center):
    cyl(0.1, 0.0, TOP - 0.1, "4C9A3F", verts=12, bevel=0.0)
    o = ball(0.3, (0.3, 0, TOP * 0.45), "4C9A3F", scale=(2, 0.7, 0.3))
    for k in range(14):
        a = k / 14 * 2 * math.pi
        o = ball(0.38, (0.85 * math.cos(a), 0.85 * math.sin(a), TOP - 0.05), petal, scale=(1.7, 0.6, 0.16))
        o.rotation_euler = (0, 0, a)
    cyl(0.55, TOP - 0.15, TOP + 0.02, center, bevel=0.12)


def stump():
    cyl(1.25, 0.0, TOP - 0.05, "6E4630", r_top=1.12)     # 樹皮（こげ茶）
    for k in range(10):                                  # 樹皮のすじ
        a = k / 10 * 2 * math.pi
        box(0.08, 0.1, TOP * 0.8, (1.18 * math.cos(a), 1.18 * math.sin(a), TOP * 0.45), "5A3826", rot_z=a, bevel=0.03)
    cyl(1.08, TOP - 0.06, TOP, "D2A877", bevel=0.0)      # 切り口（木の色）
    for r in (0.8, 0.52, 0.25):
        torus(r, 0.025, (0, 0, TOP), (0, 0, 0), "B98A5B")
    for a in (0.9, 2.8, 4.4):                            # 根っこ
        o = ball(0.45, (1.15 * math.cos(a), 1.15 * math.sin(a), 0.2), "6E4630", scale=(1.6, 0.8, 0.6))
        o.rotation_euler = (0, 0, a)
    ball(0.4, (-0.6, 0.7, TOP - 0.02), "6FB04A", scale=(1.2, 0.9, 0.3))   # こけ


def sunflower():
    cyl(0.2, 0.0, TOP - 0.15, "4C9A3F", verts=16, bevel=0.0)
    for (h, a) in [(0.9, 0.5), (1.4, 3.6)]:              # 茎の葉
        o = ball(0.42, (0.45 * math.cos(a), 0.45 * math.sin(a), h), "4C9A3F", scale=(1.8, 0.9, 0.25))
        o.rotation_euler = (0, -0.3, a)
    for ring, (n, r, ln, hexc, dz) in enumerate([(18, 1.55, 0.55, "F2B705", -0.08), (18, 1.4, 0.5, "FFC928", 0.0)]):
        for k in range(n):
            a = (k + 0.5 * ring) / n * 2 * math.pi
            o = ball(ln, (r * math.cos(a), r * math.sin(a), TOP - 0.1 + dz), hexc, scale=(1.0, 0.42, 0.14))
            o.rotation_euler = (0, -0.12, a)
    cyl(1.12, TOP - 0.25, TOP - 0.02, "6B4226", bevel=0.12)  # 種の部分
    rnd = random.Random(6)
    for k in range(60):
        a, r = rnd.random() * 2 * math.pi, math.sqrt(rnd.random()) * 0.95
        ball(0.05, (r * math.cos(a), r * math.sin(a), TOP - 0.02), "4A2D1A", scale=(1, 1, 0.5))


ITEMS = [
    ("P1_JamJar", jam_jar), ("P2_HoneyJar", honey_jar), ("P3_PaperCup", paper_cup),
    ("P4_CupcakeChoco", lambda: cupcake("7A4A2E", "D6233A", "FF8FB1")),
    ("P5_CupcakeBerry", lambda: cupcake("F06292", "D6233A", "FFFFFF")),
    ("P6_Cheese", cheese), ("P7_Kimbap", kimbap), ("P8_SakuraMochi", sakura_mochi), ("P9_Jubako", jubako),
    ("P10_KagamiMochi", kagami_mochi), ("P11_Pudding", pudding), ("P12_MelonPan", melon_pan),
    ("P13_Shokupan", shokupan),
    ("M1_MushroomRed", lambda: mushroom("E23B3B", "FFF6E8", True)),
    ("M2_MushroomBrown", lambda: mushroom("9A5B34", "F3E2CF", False)),
    ("M3_TallStone", tall_stone), ("M4_Clover", lambda: clover(3)), ("M5_FourLeaf", lambda: clover(4)),
    ("M6_DaisyWhite", lambda: daisy("FFFFFF", "FFC21A")), ("M7_DaisyPink", lambda: daisy("FF8FB1", "FFD34D")),
    ("M8_DaisyYellow", lambda: daisy("FFD84D", "F08A24")), ("M9_DaisyBlue", lambda: daisy("8EC5F2", "FFE066")),
    ("M10_Stump", stump), ("M11_Sunflower", sunflower),
]

if __name__ == "__main__":
    only = os.environ.get("ONLY")
    for name, fn in ITEMS:
        if only and only not in name:
            continue
        lab.clear()
        fn()
        lab.export(name, "Catalog2")
    print("done")
