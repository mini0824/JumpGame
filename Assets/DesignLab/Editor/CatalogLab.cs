using UnityEngine;

namespace JumpGame.DesignLab
{
    /// <summary>
    /// 足場の候補カタログと、原っぱの色の候補を撮るための道具（様式 C まる）。
    /// モデルは Art/Blender/build_catalog.py が作る。StyleLab のシーンの離れた場所に並べる。
    /// 使い方：CatalogLab.Build() → CatalogLab.Shot(i) で i 番目の候補にカメラを合わせる。
    ///        配色は CatalogLab.Palette(i) → StyleLab.Shot(2, false) で撮る。
    /// </summary>
    public static class CatalogLab
    {
        public static readonly string[] Items =
        {
            "01_Mug", "02_Teacup", "03_PaperCup", "04_JamJar", "05_HoneyJar", "06_Apple", "07_Mikan", "08_Onigiri",
            "09_Cupcake", "10_Sandwich", "11_Bento", "12_JuiceCan", "13_CookieTin", "14_Cheese", "15_BreadRoll",
            "16_MushroomRed", "17_MushroomBrown", "18_FlatStone", "19_Clover", "20_Daisy", "21_Stump", "22_Leaf",
            "23_Sunflower", "24_Acorn",
        };
        const int PicnicCount = 15;     // ここまでがピクニックの物（レジャーシートの上に置く）

        // 第2弾（感想を受けて直した物・新しい物）。Art/Blender/build_catalog2.py が作る
        public static readonly string[] Items2 =
        {
            "P1_JamJar", "P2_HoneyJar", "P3_PaperCup", "P4_CupcakeChoco", "P5_CupcakeBerry", "P6_Cheese", "P7_Kimbap",
            "P8_SakuraMochi", "P9_Jubako", "P10_KagamiMochi", "P11_Pudding", "P12_MelonPan", "P13_Shokupan",
            "M1_MushroomRed", "M2_MushroomBrown", "M3_TallStone", "M4_Clover", "M5_FourLeaf", "M6_DaisyWhite",
            "M7_DaisyPink", "M8_DaisyYellow", "M9_DaisyBlue", "M10_Stump", "M11_Sunflower",
        };
        const int PicnicCount2 = 13;

        public static string[] Cur = Items;
        static int _curPicnic = PicnicCount;
        static string _folder = "Catalog";

        public static string Build2()
        {
            Cur = Items2; _curPicnic = PicnicCount2; _folder = "Catalog2";
            try { return Build(); } finally { _folder = "Catalog"; _curPicnic = PicnicCount; }
        }
        const float X0 = 1200f, Step = 16f;  // 地面（x = -1100〜1900）の中

        public static string Build()
        {
            StyleLab.Build();
            var root = new GameObject("Catalog").transform;
            float gy = StyleLab.Ground;
            var cam = Camera.main.transform;
            var toCam = -new Vector3(cam.forward.x, 0f, cam.forward.z).normalized;
            var rng = new System.Random(7);

            for (int i = 0; i < Cur.Length; i++)
            {
                var c = new Vector3(X0 + i * Step, gy, 0f);
                if (i < _curPicnic)
                {
                    var sheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Object.DestroyImmediate(sheet.GetComponent<Collider>());
                    sheet.transform.SetParent(root, false);
                    sheet.transform.localPosition = c + new Vector3(0f, 0.015f, 0f);
                    sheet.transform.localScale = new Vector3(9f, 0.03f, 9f);
                    var m = new Material(StyleLab._template);
                    m.SetColor("_BaseColor", Color.white);
                    m.SetTexture("_BaseMap", StyleLab.Gingham(StyleLab.H("#EE5A4E"), StyleLab.H("#FFF4E0")));
                    m.SetTextureScale("_BaseMap", new Vector2(9f, 9f));
                    sheet.GetComponent<MeshRenderer>().sharedMaterial = m;
                }
                else
                {
                    for (int k = 0; k < 7; k++)
                    {
                        float a = (float)rng.NextDouble() * Mathf.PI * 2f, r = 2.3f + (float)rng.NextDouble() * 2.2f;
                        var p = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                        StyleLab.Place("C", k % 3 == 0 ? "FlowerWhite" : "Tuft", root, p, a * 57f, 0.9f);
                    }
                }

                var item = StyleLab.Place(_folder, Cur[i], root, c, 0f, 1f);
                // マシュマロを上の面に乗せる（大きさ比べ）。少しカメラ寄りにずらし、真上から光線を当てて上の面の高さを測る
                var heroXZ = c + toCam * 0.35f;
                var cols = new System.Collections.Generic.List<MeshCollider>();
                foreach (var mf in item.GetComponentsInChildren<MeshFilter>())
                {
                    var mc = mf.gameObject.AddComponent<MeshCollider>();
                    mc.sharedMesh = mf.sharedMesh;
                    cols.Add(mc);
                }
                Physics.SyncTransforms();
                float top = Physics.Raycast(new Vector3(heroXZ.x, 50f, heroXZ.z), Vector3.down, out var hit, 100f)
                    ? hit.point.y : TopAt(item, heroXZ, 1.0f);
                foreach (var mc in cols) Object.DestroyImmediate(mc);
                var hero = StyleLab.Place("C", "Marshmallow", root, new Vector3(heroXZ.x, top - 0.02f, heroXZ.z), 0f, 1f);
                hero.rotation = Quaternion.LookRotation(toCam) * Quaternion.Euler(0f, 20f, 0f);
            }
            return "catalog built: " + Cur.Length;
        }

        /// <summary>(x,z) のまわり radius 以内にある頂点のうち、いちばん高い点。</summary>
        static float TopAt(Transform item, Vector3 xz, float radius)
        {
            float best = float.MinValue;
            foreach (var mf in item.GetComponentsInChildren<MeshFilter>())
            {
                var t = mf.transform;
                foreach (var v in mf.sharedMesh.vertices)
                {
                    var w = t.TransformPoint(v);
                    if (new Vector2(w.x - xz.x, w.z - xz.z).sqrMagnitude < radius * radius && w.y > best) best = w.y;
                }
            }
            return best == float.MinValue ? StyleLab.Ground : best;
        }

        public static string Shot(int i)
        {
            var cam = Camera.main;
            var t = cam.transform;
            t.rotation = Quaternion.Euler(50f, 45f, 0f);
            cam.fieldOfView = 12f;
            var focus = new Vector3(X0 + i * Step, StyleLab.Ground + 1.3f, 0f);
            t.position = focus - t.forward * 31f;
            return Cur[i];
        }

        // ---------------------------------------------------------------- 原っぱの色の候補

        public struct Look
        {
            public string name, ground, tuft, leaf, leafDark, leafLight, sky, eq, gnd, sun;
            public float sunIntensity;
        }

        public static readonly Look[] Looks =
        {
            new Look { name = "1 いまの色", ground = "4F9A48", tuft = "8DCB5C", leaf = "3FA35E", leafDark = "2E8455", leafLight = "62BE6A", sky = "CDEBFF", eq = "E4EDD9", gnd = "5A64AE", sun = "FFF1DA", sunIntensity = 1.15f },
            new Look { name = "2 若草", ground = "7DBB55", tuft = "B4DD72", leaf = "5BB45A", leafDark = "3F9450", leafLight = "8ACF6A", sky = "CDEBFF", eq = "E4EDD9", gnd = "5A64AE", sun = "FFF1DA", sunIntensity = 1.1f },
            new Look { name = "3 春の野原（黄み）", ground = "A3C25E", tuft = "D2E07E", leaf = "6FB552", leafDark = "4E9648", leafLight = "9BCB62", sky = "DDEEFF", eq = "F0EFD8", gnd = "7A74B8", sun = "FFF0D0", sunIntensity = 1.1f },
            new Look { name = "4 ミント", ground = "6DB892", tuft = "A6DDB8", leaf = "3FAA86", leafDark = "2C8A70", leafLight = "74C9A2", sky = "D6F0FF", eq = "E0F0EA", gnd = "5C6FB0", sun = "FFF3E4", sunIntensity = 1.1f },
            new Look { name = "5 セージ（くすみ）", ground = "8FAF7E", tuft = "BCD3A6", leaf = "6C9A6A", leafDark = "557F58", leafLight = "93B98A", sky = "E6EEF4", eq = "ECEDE2", gnd = "7A7FA8", sun = "FFF3E2", sunIntensity = 1.1f },
            new Look { name = "6 初夏の深い緑", ground = "3F8A52", tuft = "72B865", leaf = "2F8A5A", leafDark = "1F6E4C", leafLight = "4FA868", sky = "C8E6FF", eq = "DCE8D6", gnd = "4A5AA0", sun = "FFF4DE", sunIntensity = 1.2f },
            new Look { name = "7 夕方の原っぱ", ground = "8A9A45", tuft = "C2B85A", leaf = "5E8A45", leafDark = "466E3E", leafLight = "92A853", sky = "FFD9B0", eq = "F2D2B8", gnd = "6A4E8E", sun = "FFC98A", sunIntensity = 1.15f },
            new Look { name = "8 パステル（淡い）", ground = "B5D88A", tuft = "DDEEB0", leaf = "8CCB7A", leafDark = "6CB06A", leafLight = "B4E09A", sky = "E8F4FF", eq = "F2F5E8", gnd = "8A90C8", sun = "FFF6EA", sunIntensity = 1.05f },
            new Look { name = "9 黄金の草（麦色）", ground = "C9B866", tuft = "E8D98A", leaf = "7FA84E", leafDark = "5F8A44", leafLight = "A8C463", sky = "FFEFD0", eq = "F4E8CC", gnd = "7A6AA8", sun = "FFE6B8", sunIntensity = 1.15f },
        };

        // 元の色（モデルのマテリアル名）→ 差し替える色
        static readonly string KTuft = "C_8DCB5C", KLeaf = "C_3FA35E", KLeafDark = "C_2E8455", KLeafLight = "C_62BE6A";

        /// <summary>配色1（いまの色）と配色2（若草）の間を t（0〜1）で混ぜた色にする。</summary>
        public static string PaletteMix(float t)
        {
            var a = Looks[0]; var b = Looks[1];
            string M(string x, string y) => ColorUtility.ToHtmlStringRGB(Color.Lerp(StyleLab.H("#" + x), StyleLab.H("#" + y), t));
            _override = new Look { name = "mix " + t, ground = M(a.ground, b.ground), tuft = M(a.tuft, b.tuft), leaf = M(a.leaf, b.leaf),
                leafDark = M(a.leafDark, b.leafDark), leafLight = M(a.leafLight, b.leafLight), sky = M(a.sky, b.sky), eq = M(a.eq, b.eq),
                gnd = M(a.gnd, b.gnd), sun = M(a.sun, b.sun), sunIntensity = Mathf.Lerp(a.sunIntensity, b.sunIntensity, t) };
            try { return Palette(0); } finally { _override = null; }
        }
        static Look? _override;

        public static string Palette(int i)
        {
            var L = _override ?? Looks[i];
            var done = new System.Collections.Generic.HashSet<Material>();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (r.name == "Ground")
                {
                    var g = StyleLab.H("#" + L.ground);
                    r.sharedMaterial.SetTexture("_BaseMap", StyleLab.Patches(g, Color.Lerp(g, Color.white, 0.07f)));
                    continue;
                }
                foreach (var m in r.sharedMaterials)
                {
                    if (m == null || !done.Add(m)) continue;
                    string hex = m.name == KTuft ? L.tuft : m.name == KLeaf ? L.leaf : m.name == KLeafDark ? L.leafDark
                               : m.name == KLeafLight ? L.leafLight : null;
                    if (hex != null) m.SetColor("_BaseColor", StyleLab.H("#" + hex));
                }
            }
            RenderSettings.ambientSkyColor = StyleLab.H("#" + L.sky);
            RenderSettings.ambientEquatorColor = StyleLab.H("#" + L.eq);
            RenderSettings.ambientGroundColor = StyleLab.H("#" + L.gnd);
            var sun = Object.FindFirstObjectByType<Light>();
            sun.color = StyleLab.H("#" + L.sun);
            sun.intensity = L.sunIntensity;
            return L.name;
        }
    }
}
