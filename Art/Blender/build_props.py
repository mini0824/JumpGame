"""
ピクニックの世界の3Dモデルを、Blenderで自動生成して FBX に書き出すスクリプト。

使い方（プロジェクトのフォルダで）:
  blender --background --factory-startup --python Art/Blender/build_props.py

決まり:
- 1単位 = Unityの1。Blenderの Z が上（Unityでは Y が上に変換される）
- 足場（Props/）: 天面の中心が原点。天面の直径（幅）は 1。下へ 2.6 まで伸ばす（地面に埋まる分を含む）
  Unity側で横方向だけ足場の大きさに拡大する
- 色はマテリアルの「名前」で決める（Body, Accent, Paint など）。実際の色は Unity 側のパレットで塗る
  → 配色を変えても、モデルを作り直さなくてよい
- 「Paint」は、着地したときに色が変わる部分
"""
import bpy
import bmesh
import math
import os
import random

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "Assets", "Game", "Resources", "Models")
DEPTH = 2.6          # 天面から下へ伸ばす長さ（地面より少し深く埋める）
rng = random.Random(7)


# ---------------------------------------------------------------- 基本の部品

def clear():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete()
    for m in list(bpy.data.materials):
        bpy.data.materials.remove(m)
    for me in list(bpy.data.meshes):
        bpy.data.meshes.remove(me)


def mat(name):
    m = bpy.data.materials.get(name)
    if m is None:
        m = bpy.data.materials.new(name)
    return m


def finish(obj, material, bevel=0.0, segments=3, smooth=True):
    """マテリアルを付け、角を丸め（ベベル）、なめらかに見せる。"""
    obj.data.materials.clear()
    obj.data.materials.append(mat(material))
    if bevel > 0:
        mod = obj.modifiers.new("Bevel", "BEVEL")
        mod.width = bevel
        mod.segments = segments
        mod.limit_method = "ANGLE"
        mod.angle_limit = math.radians(40)
        mod.harden_normals = False
    if smooth:
        bpy.context.view_layer.objects.active = obj
        obj.select_set(True)
        bpy.ops.object.shade_smooth_by_angle(angle=math.radians(35))
        obj.select_set(False)
    return obj


def cyl(r, z_top, height, material, verts=32, bevel=0.03, segments=2, loc=(0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=r, depth=height,
                                        location=(loc[0], loc[1], z_top - height / 2))
    return finish(bpy.context.active_object, material, bevel, segments)


def box(sx, sy, sz, center, material, bevel=0.03, segments=3, rot_z=0.0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=center, rotation=(0, 0, rot_z))
    o = bpy.context.active_object
    o.scale = (sx, sy, sz)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(o, material, bevel, segments)


def torus(major, minor, center, rotation, material):
    bpy.ops.mesh.primitive_torus_add(major_radius=major, minor_radius=minor, major_segments=36,
                                     minor_segments=14, location=center, rotation=rotation)
    return finish(bpy.context.active_object, material)


def sphere(r, center, material, scale=(1, 1, 1), subdiv=3):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdiv, radius=r, location=center)
    o = bpy.context.active_object
    o.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    return finish(o, material)


def cone(r1, r2, height, center, material, verts=24, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cone_add(vertices=verts, radius1=r1, radius2=r2, depth=height,
                                    location=center, rotation=rot)
    return finish(bpy.context.active_object, material)


def export(name, folder):
    """全部の部品を1つにまとめ、修飾（ベベル）を確定させて FBX に書き出す。"""
    objs = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.select_set(True)
        bpy.context.view_layer.objects.active = o
        for mod in list(o.modifiers):
            bpy.ops.object.modifier_apply(modifier=mod.name)
    for o in objs:
        o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    joined = bpy.context.active_object
    joined.name = name
    # 原点を世界の原点（足場なら天面の中心、飾りなら足もと）にそろえる
    bpy.context.scene.cursor.location = (0, 0, 0)
    bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
    path = os.path.join(OUT, folder)
    os.makedirs(path, exist_ok=True)
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(path, name + ".fbx"),
        use_selection=True,
        object_types={"MESH"},
        apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL",
        bake_space_transform=True,
        axis_forward="-Z",
        axis_up="Y",
        mesh_smooth_type="OFF",
        use_mesh_modifiers=True,
        add_leaf_bones=False,
        bake_anim=False,
    )
    print("exported", name)


# ---------------------------------------------------------------- 足場

def mug():
    """マグカップ。ココアの表面に乗る。縁が少し立ち上がり、カメラ側に取っ手（BlenderのX+は、Unityでは-X＝カメラから見える側）。"""
    clear()
    cyl(0.5, 0.0, DEPTH, "Body", bevel=0.05)
    torus(0.465, 0.04, (0, 0, 0.0), (0, 0, 0), "Body")                 # 丸い縁
    cyl(0.44, 0.005, 0.06, "Paint", bevel=0.0)                          # ココア
    cyl(0.505, -0.42, 0.14, "Accent", bevel=0.02)                       # 帯
    torus(0.27, 0.075, (0.56, 0, -0.75), (math.radians(90), 0, 0), "Body")  # 取っ手
    export("Mug", "Props")


def plates():
    """重ねたお皿。お皿2色を交互に。いちばん上のお皿の内側が着地で色づく。"""
    clear()
    z, i = 0.0, 0
    while z > -DEPTH:
        name = "PlateA" if i % 2 == 0 else "PlateB"
        cyl(0.5, z, 0.11, name, bevel=0.045)
        cyl(0.36, z - 0.11, 0.06, name, bevel=0.02)                      # 高台
        z -= 0.17
        i += 1
    torus(0.46, 0.035, (0, 0, 0.0), (0, 0, 0), "Rim")                  # 上のお皿の縁
    cyl(0.42, 0.006, 0.02, "Paint", bevel=0.0)
    export("Plates", "Props")


def sandwich():
    """サンドイッチを2段。パン・レタス・トマト・チーズ。下にまな板。"""
    clear()
    z = 0.0
    for level in range(2):
        top_mat = "Paint" if level == 0 else "Bread"
        box(1.0, 1.0, 0.26, (0, 0, z - 0.13), top_mat, bevel=0.08)     # 上のパン
        z -= 0.26
        box(0.94, 0.94, 0.08, (0, 0, z - 0.04), "Cheese", bevel=0.01, rot_z=math.radians(45 if level == 0 else 0))
        z -= 0.08
        for k in range(4):                                             # はみ出したトマト
            a = math.radians(45 + 90 * k + rng.uniform(-15, 15))
            cyl(0.17, z, 0.07, "Tomato", verts=24, bevel=0.015, loc=(0.42 * math.cos(a), 0.42 * math.sin(a)))
        z -= 0.07
        box(1.06, 1.06, 0.06, (0, 0, z - 0.03), "Lettuce", bevel=0.025)
        z -= 0.06
        box(1.0, 1.0, 0.26, (0, 0, z - 0.13), "Bread", bevel=0.08)    # 下のパン
        z -= 0.28
    box(1.3, 1.3, 0.14, (0, 0, z - 0.07), "Board", bevel=0.04)          # まな板
    box(1.0, 1.0, DEPTH + z, (0, 0, (z - DEPTH) / 2), "Board", bevel=0.0)  # 地面の下（見えない）
    export("Sandwich", "Props")


def jar():
    """ジャムの瓶。ふたに布をかぶせてひもで結ぶ。"""
    clear()
    cyl(0.44, -0.3, DEPTH - 0.3, "Jam", bevel=0.08)
    cyl(0.36, -0.2, 0.12, "Jam", bevel=0.02)                             # 首
    cyl(0.47, -0.84, 0.36, "Label", bevel=0.02)                          # ラベル
    cyl(0.4, 0.0, 0.2, "Lid", bevel=0.03)                                # ふた
    box(0.92, 0.92, 0.04, (0, 0, 0.005), "Paint", bevel=0.015, rot_z=math.radians(45))  # 布
    for k in range(4):                                                   # 布の垂れ
        a = math.radians(90 * k)
        o = box(0.36, 0.04, 0.26, (0.52 * math.cos(a), 0.52 * math.sin(a), -0.12), "Paint", bevel=0.015,
                rot_z=a + math.radians(90))
    torus(0.415, 0.03, (0, 0, -0.14), (0, 0, 0), "Accent")              # ひも
    export("Jar", "Props")


def basket():
    """編みかごのバスケット。横の板を交互の色で。ふたは2枚の板、取っ手は横に。"""
    clear()
    z, i = -0.1, 0
    while z > -DEPTH:
        name = "WoodA" if i % 2 == 0 else "WoodB"
        inset = 0.0 if i % 2 == 0 else 0.025
        box(1.0 - inset, 1.0 - inset, 0.16, (0, 0, z - 0.08), name, bevel=0.03)
        z -= 0.16
        i += 1
    box(0.49, 1.02, 0.1, (-0.255, 0, -0.05), "Paint", bevel=0.03)        # ふた（2枚）
    box(0.49, 1.02, 0.1, (0.255, 0, -0.05), "Paint", bevel=0.03)
    for s in (-1, 1):                                                    # 横の取っ手
        torus(0.2, 0.04, (0, s * 0.52, -0.35), (math.radians(90), 0, 0), "WoodB")
    export("Basket", "Props")


def stump():
    """切り株。でこぼこの樹皮と、年輪の天面。"""
    clear()
    bpy.ops.mesh.primitive_cylinder_add(vertices=18, radius=0.5, depth=DEPTH, location=(0, 0, -DEPTH / 2))
    o = bpy.context.active_object
    bm = bmesh.new()
    bm.from_mesh(o.data)
    for v in bm.verts:                                                    # 樹皮のでこぼこ
        if abs(v.co.z) < DEPTH / 2 - 0.01 or v.co.z < 0:
            k = 1.0 + rng.uniform(-0.05, 0.05)
            v.co.x *= k
            v.co.y *= k
    bm.to_mesh(o.data)
    bm.free()
    finish(o, "Bark", bevel=0.04)
    cyl(0.44, 0.012, 0.03, "Paint", verts=36, bevel=0.0)                 # 天面
    for r in (0.3, 0.17):                                                 # 年輪
        torus(r, 0.012, (0, 0, 0.012), (0, 0, 0), "Ring")
    export("Stump", "Props")


# ---------------------------------------------------------------- 原っぱの飾り

def tuft():
    """草のかたまり。細い三角の葉を数本。"""
    clear()
    for k in range(7):
        a = rng.uniform(0, math.tau)
        h = rng.uniform(0.25, 0.42)
        tilt = rng.uniform(8, 22)
        cone(0.05, 0.0, h, (0.08 * math.cos(a), 0.08 * math.sin(a), h / 2), "Grass", verts=4,
             rot=(math.radians(tilt) * math.cos(a + 1.6), math.radians(tilt) * math.sin(a + 1.6), a))
    export("Tuft", "Decor")


def flower():
    """小さな花。茎・葉・花びら5枚・真ん中。"""
    clear()
    cyl(0.02, 0.34, 0.34, "Stem", verts=8, bevel=0.0)
    sphere(0.06, (0.06, 0, 0.14), "Stem", scale=(1.6, 0.6, 0.35), subdiv=2)
    for k in range(5):
        a = math.tau * k / 5
        sphere(0.055, (0.07 * math.cos(a), 0.07 * math.sin(a), 0.36), "Petal", scale=(1.2, 1.2, 0.45), subdiv=2)
    sphere(0.045, (0, 0, 0.375), "Center", scale=(1, 1, 0.6), subdiv=2)
    export("Flower", "Decor")


def bush():
    """ころんとした低木。球を3つ重ねる。"""
    clear()
    sphere(0.42, (0, 0, 0.3), "Leaf")
    sphere(0.32, (0.38, 0.12, 0.22), "Leaf")
    sphere(0.28, (-0.3, -0.22, 0.18), "LeafDark")
    export("Bush", "Decor")


def tree():
    """木。太い幹と、丸い葉のかたまりを3段。上から見ても木だとわかる形。"""
    clear()
    cyl(0.18, 1.5, 1.5, "Trunk", verts=12, bevel=0.03)
    sphere(0.95, (0, 0, 1.9), "Leaf", scale=(1, 1, 0.8))
    sphere(0.7, (0.55, 0.3, 1.55), "LeafDark", scale=(1, 1, 0.8))
    sphere(0.65, (-0.5, -0.35, 1.6), "Leaf", scale=(1, 1, 0.8))
    export("Tree", "Decor")


def rock():
    clear()
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=0.3, location=(0, 0, 0.08))
    o = bpy.context.active_object
    o.scale = (1.3, 1.0, 0.6)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    finish(o, "Rock", bevel=0.04, smooth=False)
    export("Rock", "Decor")


if __name__ == "__main__":
    for build in (mug, plates, sandwich, jar, basket, stump, tuft, flower, bush, tree, rock):
        build()
    print("done")
