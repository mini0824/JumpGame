// デザイン比較用のテストシーンを組み立てるエディタ専用スクリプト。
// ゲーム本体には含まれない（Editorフォルダ内）。M1で3つの見た目案を同じ構図で比べるために使う。
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JumpGame.DesignLab
{
    public static class DesignLabBuilder
    {
        const string Root = "Assets/DesignLab";
        const string ScenePath = Root + "/DesignLab.unity";

        // 足場の配置（x, z, 天面の高さ, 幅, 奥行き）
        static readonly float[,] Platforms =
        {
            { 0.0f, 0.0f, 1.2f, 2.2f, 2.2f },
            { 0.0f, 3.3f, 1.0f, 1.9f, 1.9f },
            { 3.1f, 3.3f, 1.5f, 1.7f, 2.1f },
            { 3.1f, 6.6f, 1.1f, 2.1f, 1.8f },
            { 6.3f, 6.6f, 1.35f, 1.5f, 1.5f },
            { 6.3f, 9.7f, 0.95f, 1.8f, 1.8f },
            { 9.4f, 9.7f, 1.25f, 1.6f, 2.0f },
        };

        const float SeaY = -5.5f;

        static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();

        // ---------- シーン生成 ----------
        public static string Build()
        {
            System.IO.Directory.CreateDirectory(Root);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Mats.Clear();

            var world = new GameObject("World").transform;

            // 海（足場の下に広がる面）
            Box("Sea", world, new Vector3(4.5f, SeaY - 0.5f, 5f), new Vector3(300f, 1f, 300f), "sea");

            for (int i = 0; i < Platforms.GetLength(0); i++)
            {
                float x = Platforms[i, 0], z = Platforms[i, 1], h = Platforms[i, 2], w = Platforms[i, 3], d = Platforms[i, 4];
                var p = new GameObject($"Platform_{i}").transform;
                p.SetParent(world);
                float colH = h - SeaY - 0.28f;
                Box("Column", p, new Vector3(x, SeaY + colH / 2f, z), new Vector3(w, colH, d), $"main{i % 3}");
                Box("Top", p, new Vector3(x, h - 0.14f, z), new Vector3(w + 0.12f, 0.28f, d + 0.12f), "top");
                // 天面の縁に1段だけ段差をつけて「手で積んだ」感じを出す
                if (i % 2 == 1)
                    Box("Step", p, new Vector3(x - w * 0.25f, h + 0.08f, z + d * 0.25f), new Vector3(w * 0.45f, 0.16f, d * 0.45f), "top");
            }

            // 小物（草の塊のような小さいブロック）
            Prop(world, 3.1f + 0.5f, 1.5f, 3.3f - 0.6f);
            Prop(world, 6.3f - 0.4f, 1.35f, 6.6f + 0.4f);
            Prop(world, 9.4f + 0.4f, 1.25f, 9.7f + 0.5f);

            // ランタン（夜案でのみ点灯）
            Lantern(world, 0, 3.1f - 0.55f, 1.5f, 3.3f + 0.6f);
            Lantern(world, 1, 6.3f + 0.45f, 0.95f, 9.7f - 0.5f);
            Lantern(world, 2, 0.0f + 0.7f, 1.2f, 0.0f - 0.7f);

            // 仮キャラクター（ブロックの小さな生き物。溜めて少し潰れているポーズ）
            var ch = new GameObject("Character").transform;
            ch.SetParent(world);
            ch.position = new Vector3(0f, 1.2f, 0f);
            ch.localScale = new Vector3(1.08f, 0.86f, 1.08f);
            Box("Body", ch, ch.position + new Vector3(0, 0.36f, 0), new Vector3(0.62f, 0.72f, 0.58f), "char");
            Box("Cap", ch, ch.position + new Vector3(0, 0.78f, -0.02f), new Vector3(0.5f, 0.14f, 0.5f), "charAccent");
            Box("EyeL", ch, ch.position + new Vector3(-0.14f, 0.5f, -0.295f), new Vector3(0.08f, 0.13f, 0.02f), "eye");
            Box("EyeR", ch, ch.position + new Vector3(0.14f, 0.5f, -0.295f), new Vector3(0.08f, 0.13f, 0.02f), "eye");
            Box("FootL", ch, ch.position + new Vector3(-0.17f, 0.05f, -0.06f), new Vector3(0.18f, 0.1f, 0.26f), "charAccent");
            Box("FootR", ch, ch.position + new Vector3(0.17f, 0.05f, -0.06f), new Vector3(0.18f, 0.1f, 0.26f), "charAccent");
            ch.rotation = Quaternion.Euler(0f, 35f, 0f);
            ch.localScale *= 1.25f;

            // カメラ（斜め上から。画角を狭くして模型を覗き込むような見え方に）
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 22f;
            cam.nearClipPlane = 0.3f;
            cam.farClipPlane = 200f;
            var focus = new Vector3(4.0f, 0.8f, 4.6f);
            camGo.transform.rotation = Quaternion.Euler(52f, 20f, 0f);
            camGo.transform.position = focus - camGo.transform.forward * 45f;
            var camData = cam.GetUniversalAdditionalCameraData();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            var sunGo = new GameObject("Sun");
            sunGo.AddComponent<Light>().type = LightType.Directional;

            var volGo = new GameObject("Look Volume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;

            EditorSceneManager.SaveScene(scene, ScenePath);
            return "built " + ScenePath;
        }

        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, string role)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, true);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(
                size.x / parent.lossyScale.x, size.y / parent.lossyScale.y, size.z / parent.lossyScale.z);
            go.GetComponent<MeshRenderer>().sharedMaterial = Mat(role);
            return go;
        }

        static void Prop(Transform world, float x, float y, float z)
        {
            var g = new GameObject("Prop").transform;
            g.SetParent(world);
            Box("A", g, new Vector3(x, y + 0.14f, z), new Vector3(0.28f, 0.28f, 0.28f), "prop");
            Box("B", g, new Vector3(x + 0.22f, y + 0.1f, z - 0.12f), new Vector3(0.2f, 0.2f, 0.2f), "prop");
            Box("C", g, new Vector3(x + 0.05f, y + 0.36f, z + 0.02f), new Vector3(0.16f, 0.16f, 0.16f), "prop");
        }

        static void Lantern(Transform world, int i, float x, float y, float z)
        {
            var g = new GameObject($"Lantern_{i}").transform;
            g.SetParent(world);
            Box("Post", g, new Vector3(x, y + 0.25f, z), new Vector3(0.08f, 0.5f, 0.08f), "lanternPost");
            Box("Lamp", g, new Vector3(x, y + 0.58f, z), new Vector3(0.2f, 0.2f, 0.2f), "lamp");
            var lgo = new GameObject("Light");
            lgo.transform.SetParent(g);
            lgo.transform.position = new Vector3(x, y + 0.6f, z);
            var l = lgo.AddComponent<Light>();
            l.type = LightType.Point;
            l.shadows = LightShadows.None;
        }

        static Material Mat(string role)
        {
            if (Mats.TryGetValue(role, out var m)) return m;
            var path = $"{Root}/Mat_{role}.mat";
            m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m, path);
            }
            Mats[role] = m;
            return m;
        }

        // ---------- フチの線と質感テクスチャ ----------
        const string EdgeRoot = "__edges";

        static Material EdgeMat()
        {
            const string path = Root + "/Mat_edge.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(m, path);
            }
            return m;
        }

        // 箱の12本の辺に細い棒を置いて、線画のような輪郭を作る
        static void AddEdges(Transform box, float width, Material mat)
        {
            var root = new GameObject(EdgeRoot).transform;
            root.SetParent(box, false);
            var s = box.lossyScale;
            float tx = width / s.x, ty = width / s.y, tz = width / s.z;
            for (int a = -1; a <= 1; a += 2)
            for (int b = -1; b <= 1; b += 2)
            {
                Edge(root, new Vector3(0, a * 0.5f, b * 0.5f), new Vector3(1f + tx, ty, tz), mat);
                Edge(root, new Vector3(a * 0.5f, 0, b * 0.5f), new Vector3(tx, 1f + ty, tz), mat);
                Edge(root, new Vector3(a * 0.5f, b * 0.5f, 0), new Vector3(tx, ty, 1f + tz), mat);
            }
        }

        static void Edge(Transform root, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = "Edge";
            go.transform.SetParent(root, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        // 手作り感のある質感を、乱数から作るグレースケールの模様（色はマテリアル側で掛ける）
        static Texture2D NoiseTex(string kind)
        {
            var path = $"{Root}/Tex_{kind}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null) return existing;

            const int N = 256;
            var px = new float[N * N];
            var rnd = new System.Random(kind.GetHashCode());
            float R() => (float)rnd.NextDouble();
            void Add(int x, int y, float v) { x = ((x % N) + N) % N; y = ((y % N) + N) % N; px[y * N + x] += v; }

            switch (kind)
            {
                case "felt":
                    for (int i = 0; i < N * N; i++) px[i] = 0.8f;
                    for (int f = 0; f < 6000; f++) // 短い繊維を無数に重ねる
                    {
                        float x = R() * N, y = R() * N, ang = R() * Mathf.PI * 2f, len = 6f + R() * 18f;
                        float v = (R() - 0.42f) * 0.22f;
                        for (float t = 0; t < len; t += 0.7f)
                            Add((int)(x + Mathf.Cos(ang) * t), (int)(y + Mathf.Sin(ang) * t), v);
                    }
                    break;
                case "cardboard":
                    for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float n = Mathf.PerlinNoise(x * 0.03f, y * 0.03f) * 0.07f + Mathf.PerlinNoise(x * 0.2f, y * 0.2f) * 0.04f;
                        float stripe = Mathf.Sin(y / (float)N * Mathf.PI * 2f * 24f) * 0.018f; // 中の波板がうっすら透ける
                        px[y * N + x] = 0.88f + n + stripe;
                    }
                    for (int k = 0; k < 500; k++) Add((int)(R() * N), (int)(R() * N), -0.12f - R() * 0.1f); // 繊維の黒い粒
                    break;
                case "paper":
                    for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                        px[y * N + x] = 0.95f + Mathf.PerlinNoise(x * 0.05f, y * 0.05f) * 0.04f + (R() - 0.5f) * 0.03f;
                    break;
                case "matgrid": // カッターマット：1マスごとの細い線
                    for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        bool line = x % 64 < 2 || y % 64 < 2;
                        bool major = x < 3 || y < 3;
                        px[y * N + x] = major ? 1f : line ? 0.9f : 0.66f;
                    }
                    break;
            }

            var tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, name = "Tex_" + kind };
            var cols = new Color[N * N];
            for (int i = 0; i < cols.Length; i++) { float v = px[i]; cols[i] = new Color(v, v, v, 1f); }
            tex.SetPixels(cols);
            tex.Apply(true);
            AssetDatabase.CreateAsset(tex, path);
            return tex;
        }

        // ---------- 見た目の適用 ----------
        class Look
        {
            public string Name;
            public Color Bg, Sea, Top, Char, CharAccent, Eye, Prop, LanternPost, Lamp;
            public Color[] Main;
            public float Smooth = 0.05f;
            public Color Sun; public float SunI; public Vector3 SunRot; public bool SoftShadow; public float ShadowStrength;
            public Color AmbSky, AmbEq, AmbGround;
            public bool Fog; public Color FogColor; public float FogStart, FogEnd;
            public bool Lanterns; public float LampEmission;
            public float Contrast, Saturation, PostExposure; public Color Filter = Color.white;
            public float Bloom, BloomThreshold = 1f, Vignette, Grain;
            public bool Dof; public float DofFocus, DofAperture, DofFocal;
            public string Tex;                       // null / "felt" / "cardboard" / "paper"
            public float TexDensity = 1f;            // 1ワールド単位あたりのテクスチャ繰り返し数
            public bool Edges; public Color EdgeColor; public float EdgeWidth = 0.04f;
            public bool NoAA;                        // ドット調はアンチエイリアスを切る
            public bool MatGrid;                     // 海を工作用カッターマットにする
            public bool NoTonemap;                   // 明るい色を灰色にくすませないよう、トーンマッピングを切る
            public float ShadowDistance = 50f;
        }

        static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

        // 「きれいな色」系の共通設定
        static Look Clean(string name, string bg, string sea, string top, string m0, string m1, string m2,
            string chr, string acc, string prop, string sky, string eq, string gnd)
        {
            return new Look
            {
                Name = name,
                Bg = H(bg), Sea = H(sea), Top = H(top),
                Main = new[] { H(m0), H(m1), H(m2) },
                Char = H(chr), CharAccent = H(acc), Eye = H("#1D1A26"), Prop = H(prop),
                LanternPost = H(m2), Lamp = H(chr),
                Smooth = 0.08f,
                Sun = H("#FFF1DA"), SunI = 1.15f, SunRot = new Vector3(48f, -32f, 0f), SoftShadow = true, ShadowStrength = 0.75f,
                AmbSky = H(sky), AmbEq = H(eq), AmbGround = H(gnd),
                Contrast = 3f, Saturation = 0f, PostExposure = 0f,
                NoTonemap = true, ShadowDistance = 90f,
            };
        }

        static Look GetLook(int i)
        {
            switch (i)
            {
                case 0: // A 刷り色：版画・リソグラフ印刷のような平面的な色面
                    return new Look
                    {
                        Name = "A_Risograph",
                        Bg = H("#F1E9D8"), Sea = H("#E4D8C0"), Top = H("#F6F0E3"),
                        Main = new[] { H("#2A6E72"), H("#D24B3A"), H("#34457A") },
                        Char = H("#F2B230"), CharAccent = H("#D24B3A"), Eye = H("#1C1B22"), Prop = H("#2A6E72"),
                        LanternPost = H("#34457A"), Lamp = H("#F2B230"),
                        Sun = H("#FFF6E6"), SunI = 1.55f, SunRot = new Vector3(52f, -28f, 0f), SoftShadow = false, ShadowStrength = 0.5f,
                        AmbSky = H("#B8C3DE"), AmbEq = H("#C9BBA8"), AmbGround = H("#7A7490"),
                        Fog = false,
                        Contrast = 6f, Saturation = 0f, PostExposure = 0.05f, Grain = 0.35f,
                    };
                case 1: // B 夕凪の模型：夕方の低い光で照らした手作りジオラマ
                    return new Look
                    {
                        Name = "B_DuskDiorama",
                        Bg = H("#E8B494"), Sea = H("#6E8B93"), Top = H("#EADBBE"),
                        Main = new[] { H("#B0614A"), H("#8B9877"), H("#CDB894") },
                        Char = H("#F4ECDF"), CharAccent = H("#C8573C"), Eye = H("#2A2630"), Prop = H("#5F7452"),
                        LanternPost = H("#3E3A44"), Lamp = H("#FFD08A"),
                        Smooth = 0.12f,
                        Sun = H("#FFB377"), SunI = 1.5f, SunRot = new Vector3(20f, -62f, 0f), SoftShadow = true, ShadowStrength = 0.85f,
                        AmbSky = H("#7C8DB4"), AmbEq = H("#A88E86"), AmbGround = H("#4A3E46"),
                        Fog = true, FogColor = H("#E3AE90"), FogStart = 47f, FogEnd = 85f,
                        Contrast = 4f, Saturation = -6f, PostExposure = 0.1f, Filter = H("#FFF3E8"),
                        Bloom = 0.35f, BloomThreshold = 1.0f, Vignette = 0.2f,
                        Dof = true, DofFocus = 45f, DofAperture = 2.2f, DofFocal = 90f,
                    };
                case 3: // D 墨と朱：白い紙に墨の線で描いた立体。色は朱だけ
                    return new Look
                    {
                        Name = "D_InkVermilion",
                        Bg = H("#EFEBE3"), Sea = H("#E9E4DA"), Top = H("#FAF8F3"),
                        Main = new[] { H("#F3EFE7"), H("#EAE5DB"), H("#F3EFE7") },
                        Char = H("#D9412B"), CharAccent = H("#1A1918"), Eye = H("#1A1918"), Prop = H("#D9412B"),
                        LanternPost = H("#1A1918"), Lamp = H("#D9412B"),
                        Sun = H("#FFFFFF"), SunI = 1.2f, SunRot = new Vector3(55f, -35f, 0f), SoftShadow = false, ShadowStrength = 0.32f,
                        AmbSky = H("#ECEAE6"), AmbEq = H("#D6D1C8"), AmbGround = H("#A39D93"),
                        Contrast = 4f, Grain = 0.22f,
                        Tex = "paper", TexDensity = 0.35f,
                        Edges = true, EdgeColor = H("#1A1918"), EdgeWidth = 0.05f,
                    };
                case 4: // E 羊毛フェルト：ふわふわの手芸作品のような柔らかい立体
                    return new Look
                    {
                        Name = "E_Felt",
                        Bg = H("#E6DCCB"), Sea = H("#93ADA7"), Top = H("#F2E8D7"),
                        Main = new[] { H("#C98B6B"), H("#7E9C7B"), H("#D9B66A") },
                        Char = H("#F6F2EA"), CharAccent = H("#3B3431"), Eye = H("#2B2522"), Prop = H("#5F7F5C"),
                        LanternPost = H("#3B3431"), Lamp = H("#D9B66A"),
                        Smooth = 0f,
                        Sun = H("#FFF0DC"), SunI = 1.2f, SunRot = new Vector3(48f, -40f, 0f), SoftShadow = true, ShadowStrength = 0.55f,
                        AmbSky = H("#D9DBE2"), AmbEq = H("#CDBFAC"), AmbGround = H("#8B7F78"),
                        Contrast = 2f, Saturation = -4f, PostExposure = 0.08f, Vignette = 0.12f,
                        Tex = "felt", TexDensity = 0.3f,
                    };
                case 5: // F ドット3D：わざと解像度を落とした立体。くっきりした少色
                    return new Look
                    {
                        Name = "F_LowRes",
                        Bg = H("#F7E7CE"), Sea = H("#2D5D7B"), Top = H("#FFF8EC"),
                        Main = new[] { H("#E4572E"), H("#17BEBB"), H("#2E282A") },
                        Char = H("#FFC914"), CharAccent = H("#E4572E"), Eye = H("#2E282A"), Prop = H("#17BEBB"),
                        LanternPost = H("#2E282A"), Lamp = H("#FFC914"),
                        Sun = H("#FFFFFF"), SunI = 1.5f, SunRot = new Vector3(50f, -30f, 0f), SoftShadow = false, ShadowStrength = 0.6f,
                        AmbSky = H("#C9D6EA"), AmbEq = H("#D8C7B0"), AmbGround = H("#6F6A80"),
                        Contrast = 8f, Saturation = 6f,
                        NoAA = true,
                    };
                case 6: // G 段ボール工作：机の上で段ボールを切って作った世界
                    return new Look
                    {
                        Name = "G_Cardboard",
                        Bg = H("#D9D3C7"), Sea = H("#5C9C80"), Top = H("#D2AE7E"),
                        Main = new[] { H("#B98A56"), H("#A9784A"), H("#C49565") },
                        Char = H("#C99B66"), CharAccent = H("#ECE4D3"), Eye = H("#1E1A17"), Prop = H("#6F8F5A"),
                        LanternPost = H("#6B4A2B"), Lamp = H("#ECE4D3"),
                        Smooth = 0f,
                        Sun = H("#FFF4E2"), SunI = 1.3f, SunRot = new Vector3(50f, -30f, 0f), SoftShadow = true, ShadowStrength = 0.7f,
                        AmbSky = H("#D6D8DE"), AmbEq = H("#C2B39E"), AmbGround = H("#7D6E60"),
                        Contrast = 4f, Grain = 0.12f, Vignette = 0.1f,
                        Tex = "cardboard", TexDensity = 0.6f,
                        Edges = true, EdgeColor = H("#6B4A2B"), EdgeWidth = 0.03f,
                        MatGrid = true,
                    };
                // ---- 第3弾：Aの作り方（平面的な色面・硬い影・少ない色数）のまま、色をきれいに ----
                // 共通：ざらつき無し／影は灰色でなく青紫に寄せる／明るく鮮やか（ただし蛍光色にはしない）
                case 7: // A2 澄んだ刷り色：Aの配色をそのまま澄ませた案
                    return Clean("A2_ClearPrint", bg: "#FCEFD9", sea: "#F1D9B4", top: "#F7EBD3",
                        m0: "#1B9F98", m1: "#F0503A", m2: "#3554B8", chr: "#FFC22E", acc: "#F0503A", prop: "#1B9F98",
                        sky: "#A9BFFF", eq: "#EBCDB4", gnd: "#6B5AAE");
                case 8: // H ソーダ：ミントの水面に、コーラル・ひまわり・コバルト
                    return Clean("H_Soda", bg: "#BFE6DE", sea: "#5A9C93", top: "#F4F0E2",
                        m0: "#FF6A55", m1: "#FFC53A", m2: "#3F5BD8", chr: "#FFF4E4", acc: "#FF6A55", prop: "#3F5BD8",
                        sky: "#B5D8FF", eq: "#D9E6DC", gnd: "#4D73B0");
                case 9: // I 果実：桃色の空気に、みかん・ラズベリー・ライム
                    return Clean("I_Fruit", bg: "#FFE0C4", sea: "#FFBE93", top: "#FBE8D2",
                        m0: "#FF7B33", m1: "#E23A6C", m2: "#86C93A", chr: "#FFE34F", acc: "#E23A6C", prop: "#86C93A",
                        sky: "#FFC9D8", eq: "#F2C6A8", gnd: "#8A4D9E");
                case 10: // J ラベンダー：薄紫の地面に、ピンク・山吹・ターコイズ
                    return Clean("J_Lavender", bg: "#E9E1FF", sea: "#B6A5EE", top: "#F4EBF1",
                        m0: "#FF5C7C", m1: "#FFAF36", m2: "#20B2BE", chr: "#FFE65A", acc: "#FF5C7C", prop: "#20B2BE",
                        sky: "#C8C4FF", eq: "#E6D5EA", gnd: "#5A47A6");
                default: // C 夜灯：夜の足場に小さな明かりが灯る
                    return new Look
                    {
                        Name = "C_NightLanterns",
                        Bg = H("#0E1524"), Sea = H("#111B2E"), Top = H("#46536F"),
                        Main = new[] { H("#283250"), H("#323C5A"), H("#22293F") },
                        Char = H("#EFE7D6"), CharAccent = H("#E9A44A"), Eye = H("#14121A"), Prop = H("#3F6B66"),
                        LanternPost = H("#1A1F2E"), Lamp = H("#FF7F1F"),
                        Sun = H("#9BB0E0"), SunI = 0.9f, SunRot = new Vector3(58f, 25f, 0f), SoftShadow = true, ShadowStrength = 0.7f,
                        AmbSky = H("#4A5F8E"), AmbEq = H("#2E3A5E"), AmbGround = H("#141A30"),
                        Fog = true, FogColor = H("#131C30"), FogStart = 46f, FogEnd = 90f,
                        Lanterns = true, LampEmission = 2.2f,
                        Contrast = 10f, Saturation = 4f, PostExposure = 0.15f,
                        Bloom = 0.9f, BloomThreshold = 0.95f, Vignette = 0.28f,
                    };
            }
        }

        public static string Apply(int index)
        {
            if (EditorSceneManager.GetActiveScene().path != ScenePath)
                EditorSceneManager.OpenScene(ScenePath);
            Mats.Clear();
            var L = GetLook(index);

            void Set(string role, Color c, float emission = 0f)
            {
                var m = Mat(role);
                m.SetColor("_BaseColor", c);
                m.SetFloat("_Smoothness", L.Smooth);
                m.SetFloat("_SpecularHighlights", 0f);
                m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
                m.SetFloat("_EnvironmentReflections", 0f);
                m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
                if (emission > 0f)
                {
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    m.SetColor("_EmissionColor", c * emission);
                }
                else
                {
                    m.DisableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", Color.black);
                }
                EditorUtility.SetDirty(m);
            }

            Set("sea", L.Sea);
            Set("top", L.Top);
            for (int i = 0; i < 3; i++) Set($"main{i}", L.Main[i]);
            Set("char", L.Char);
            Set("charAccent", L.CharAccent);
            Set("eye", L.Eye);
            Set("prop", L.Prop);
            Set("lanternPost", L.LanternPost);
            Set("lamp", L.Lamp, L.Lanterns ? L.LampEmission : 0f);

            // 質感テクスチャ（目・ランプ以外）
            var tex = L.Tex == null ? null : NoiseTex(L.Tex);
            foreach (var role in new[] { "sea", "top", "main0", "main1", "main2", "char", "charAccent", "prop", "lanternPost" })
                Mat(role).SetTexture("_BaseMap", tex);
            Mat("eye").SetTexture("_BaseMap", null);
            Mat("lamp").SetTexture("_BaseMap", null);
            if (L.MatGrid) Mat("sea").SetTexture("_BaseMap", NoiseTex("matgrid"));

            // 箱ごとに、大きさに合わせてテクスチャの繰り返し回数を変える（細長い柱で模様が伸びないように）
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (r.transform.parent != null && r.transform.parent.name == EdgeRoot) continue;
                var s = r.transform.lossyScale;
                var mpb = new MaterialPropertyBlock();
                if (tex != null || (L.MatGrid && r.name == "Sea"))
                {
                    float d = (L.MatGrid && r.name == "Sea") ? 0.25f : L.TexDensity;
                    float u = Mathf.Max(1f, Mathf.Max(s.x, s.z) * d), v = Mathf.Max(1f, s.y * d);
                    if (r.name == "Sea") v = Mathf.Max(1f, s.z * d);
                    mpb.SetVector("_BaseMap_ST", new Vector4(u, v, 0f, 0f));
                    r.SetPropertyBlock(mpb);
                }
                else r.SetPropertyBlock(null);
            }

            // フチの線
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (t != null && t.name == EdgeRoot) Object.DestroyImmediate(t.gameObject);
            if (L.Edges)
            {
                var em = EdgeMat();
                em.SetColor("_BaseColor", L.EdgeColor);
                EditorUtility.SetDirty(em);
                foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                {
                    if (r.name == "Sea" || r.name.StartsWith("Eye")) continue;
                    if (r.transform.parent != null && r.transform.parent.name == EdgeRoot) continue;
                    AddEdges(r.transform, L.EdgeWidth, em);
                }
            }

            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (!t.name.StartsWith("Lantern_")) continue;
                t.gameObject.SetActive(L.Lanterns);
                var l = t.GetComponentInChildren<Light>(true);
                l.color = H("#FFB070");
                l.intensity = 4f;
                l.range = 5f;
            }

            var cam = Camera.main;
            cam.GetUniversalAdditionalCameraData().antialiasing =
                L.NoAA ? AntialiasingMode.None : AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = L.Bg;

            var sun = Object.FindFirstObjectByType<Light>();
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) sun = l;
            sun.color = L.Sun;
            sun.intensity = L.SunI;
            sun.transform.rotation = Quaternion.Euler(L.SunRot);
            sun.shadows = L.SoftShadow ? LightShadows.Soft : LightShadows.Hard;
            sun.shadowStrength = L.ShadowStrength;

            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = L.AmbSky;
            RenderSettings.ambientEquatorColor = L.AmbEq;
            RenderSettings.ambientGroundColor = L.AmbGround;
            RenderSettings.fog = L.Fog;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = L.FogColor;
            RenderSettings.fogStartDistance = L.FogStart;
            RenderSettings.fogEndDistance = L.FogEnd;

            // ポストエフェクト
            var profPath = $"{Root}/Profile_{L.Name}.asset";
            var prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profPath);
            if (prof == null)
            {
                prof = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(prof, profPath);
            }
            T Get<T>() where T : VolumeComponent
            {
                if (!prof.TryGet<T>(out var c)) { c = prof.Add<T>(true); AssetDatabase.AddObjectToAsset(c, prof); }
                c.active = true;
                return c;
            }
            Get<Tonemapping>().mode.Override(L.NoTonemap ? TonemappingMode.None : TonemappingMode.Neutral);
            var urp = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            urp.shadowDistance = L.ShadowDistance;
            EditorUtility.SetDirty(urp);
            var ca = Get<ColorAdjustments>();
            ca.contrast.Override(L.Contrast);
            ca.saturation.Override(L.Saturation);
            ca.postExposure.Override(L.PostExposure);
            ca.colorFilter.Override(L.Filter);
            var bloom = Get<Bloom>();
            bloom.intensity.Override(L.Bloom);
            bloom.threshold.Override(L.BloomThreshold);
            Get<Vignette>().intensity.Override(L.Vignette);
            var grain = Get<FilmGrain>();
            grain.intensity.Override(L.Grain);
            grain.type.Override(FilmGrainLookup.Medium3);
            var dof = Get<DepthOfField>();
            dof.mode.Override(L.Dof ? DepthOfFieldMode.Bokeh : DepthOfFieldMode.Off);
            dof.focusDistance.Override(L.DofFocus);
            dof.aperture.Override(L.Dof ? L.DofAperture : 5.6f);
            dof.focalLength.Override(L.Dof ? L.DofFocal : 50f);
            EditorUtility.SetDirty(prof);

            Object.FindFirstObjectByType<Volume>().sharedProfile = prof;

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            AssetDatabase.SaveAssets();
            return "applied " + L.Name;
        }
    }
}
