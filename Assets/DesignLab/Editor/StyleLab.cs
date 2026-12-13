using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JumpGame.DesignLab
{
    /// <summary>
    /// 同じ場面を3つの様式（A ボクセル / B やわらかブロック / C まる）で作って並べる比較シーン。
    /// モデルは Art/Blender/build_stylelab.py が作る。配置・光・カメラはゲームと同じにして、形の違いだけを比べる。
    /// 使い方：StyleLab.Build() → StyleLab.Shot(0〜2, close) でカメラを合わせて撮影。
    /// </summary>
    public static class StyleLab
    {
        const string ModelDir = "Assets/DesignLab/Models/StyleLab/";
        public static readonly string[] Styles = { "A", "B", "C" };
        internal const float Ground = -1.44f;
        const float Spacing = 400f;

        // ゲームと同じカメラ
        const float Pitch = 50f, Yaw = 45f, Fov = 22f, Distance = 31f;

        static readonly Dictionary<string, Material> Mats = new Dictionary<string, Material>();
        internal static Material _template;

        // 足場の並び（ゲームと同じく、前 +Z か 右 +X に進む）
        static readonly (string model, Vector3 pos)[] Platforms =
        {
            ("Basket", new Vector3(0f, 0f, 0f)),
            ("Mug", new Vector3(0f, 0f, 3.4f)),          // マシュマロはココアの上（白が映える）
            ("Watermelon", new Vector3(3.4f, 0f, 3.4f)),
            ("Cake", new Vector3(3.4f, 0f, 6.8f)),
            ("Pancakes", new Vector3(6.8f, 0f, 6.8f)),
        };
        static readonly Vector3 HeroOn = new Vector3(0f, 0f, 3.4f);
        static readonly Vector3 Focus = new Vector3(1.7f, 0f, 3.6f);

        [MenuItem("JumpGame/Design Lab/Build Style Lab")]
        public static string Build()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Mats.Clear();
            _template = AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Settings/Mat_Base.mat");

            // 光：配色「ピクニック」と同じ
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = H("#CDEBFF");
            RenderSettings.ambientEquatorColor = H("#E4EDD9");
            RenderSettings.ambientGroundColor = H("#5A64AE");
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = H("#FFF1DA");
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sunGo.transform.rotation = Quaternion.Euler(48f, Yaw - 52f, 0f);

            var vol = new GameObject("Global Volume").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Game/Settings/VolumeProfile_Clean.asset");

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = H("#A9DDF6");
            cam.nearClipPlane = 1f;
            cam.farClipPlane = 300f;
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            // 地面（3つの場面で共通）
            var world = new GameObject("World").transform;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(ground.GetComponent<Collider>());
            ground.name = "Ground";
            ground.transform.SetParent(world, false);
            ground.transform.localPosition = new Vector3(Spacing, Ground - 0.5f, 0f);
            ground.transform.localScale = new Vector3(3000f, 1f, 3000f);
            var gm = new Material(_template);
            gm.SetColor("_BaseColor", Color.white);
            gm.SetTexture("_BaseMap", Patches(H("#4F9A48"), Color.Lerp(H("#4F9A48"), Color.white, 0.07f)));
            gm.SetTextureScale("_BaseMap", new Vector2(3000f / 36f, 3000f / 36f));
            ground.GetComponent<MeshRenderer>().sharedMaterial = gm;

            for (int s = 0; s < Styles.Length; s++)
                BuildSet(world, Styles[s], new Vector3(s * Spacing, 0f, 0f));

            Shot(0, false);
            return "built";
        }

        static void BuildSet(Transform world, string style, Vector3 o)
        {
            var root = new GameObject("Set_" + style).transform;
            root.SetParent(world, false);
            root.position = o;

            // スタート地点のレジャーシート
            var sheet = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(sheet.GetComponent<Collider>());
            sheet.transform.SetParent(root, false);
            sheet.transform.localPosition = new Vector3(-0.4f, Ground + 0.015f, 0.6f);
            sheet.transform.localScale = new Vector3(6f, 0.03f, 6.4f);
            var sm = new Material(_template);
            sm.SetColor("_BaseColor", Color.white);
            sm.SetTexture("_BaseMap", Gingham(H("#EE5A4E"), H("#FFF4E0")));
            sm.SetTextureScale("_BaseMap", new Vector2(6f, 6.4f));
            sheet.GetComponent<MeshRenderer>().sharedMaterial = sm;

            foreach (var (model, pos) in Platforms)
                Place(style, model, root, pos, 0f, 1f);

            // マシュマロ：顔をカメラに向ける
            var hero = Place(style, "Marshmallow", root, HeroOn, 0f, 1f);
            var f = Quaternion.Euler(0f, Yaw, 0f) * Vector3.forward;
            hero.rotation = Quaternion.LookRotation(-f) * Quaternion.Euler(0f, 20f, 0f);

            // 木（大きい物は、足場が来ない「左奥」「右手前」だけ）
            Place(style, "Tree", root, new Vector3(-6.5f, Ground, 7f), 20f, 1f);
            Place(style, "Tree", root, new Vector3(-3.5f, Ground, 12.5f), 140f, 1.15f);
            Place(style, "Tree", root, new Vector3(9.5f, Ground, -3f), 260f, 1.05f);
            Place(style, "Tree", root, new Vector3(12.5f, Ground, 2.5f), 80f, 0.95f);
            Place(style, "Bush", root, new Vector3(-3.6f, Ground, 3.2f), 30f, 1.1f);
            Place(style, "Bush", root, new Vector3(6.6f, Ground, 1.6f), 200f, 1f);
            Place(style, "Bush", root, new Vector3(0.6f, Ground, 9.8f), 110f, 0.9f);
            Place(style, "Rock", root, new Vector3(5.4f, Ground, 0.4f), 15f, 1f);
            Place(style, "Rock", root, new Vector3(-2.2f, Ground, 6.4f), 70f, 0.8f);

            // 草と花（どの様式でも同じ場所）
            var rng = new System.Random(42);
            for (int i = 0; i < 70; i++)
            {
                var p = new Vector3(Lerp(rng, -9f, 13f), Ground, Lerp(rng, -6f, 14f));
                bool flower = i % 3 == 0;
                float yaw = Lerp(rng, 0f, 360f), sc = Lerp(rng, 0.8f, 1.3f);
                if (OnPlatform(p) || OnSheet(p)) continue;
                Place(style, flower ? (i % 2 == 0 ? "FlowerWhite" : "FlowerPink") : "Tuft", root, p, yaw, sc);
            }
        }

        static float Lerp(System.Random r, float a, float b) => a + (float)r.NextDouble() * (b - a);

        static bool OnPlatform(Vector3 p)
        {
            foreach (var (_, pos) in Platforms)
                if (Mathf.Abs(p.x - pos.x) < 1.3f && Mathf.Abs(p.z - pos.z) < 1.3f) return true;
            return false;
        }

        static bool OnSheet(Vector3 p) => Mathf.Abs(p.x + 0.4f) < 3.2f && Mathf.Abs(p.z - 0.6f) < 3.4f;

        internal static Transform Place(string style, string model, Transform parent, Vector3 localPos, float yaw, float scale)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelDir}{style}/{model}.fbx");
            var go = (GameObject)Object.Instantiate(asset, parent, false);
            go.name = model;
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.transform.localScale = Vector3.one * scale;
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>())
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++) mats[i] = Get(mats[i] != null ? mats[i].name : "");
                r.sharedMaterials = mats;
                bool small = model.StartsWith("Flower") || model == "Tuft";
                r.shadowCastingMode = small ? ShadowCastingMode.Off : ShadowCastingMode.On;
            }
            return go.transform;
        }

        /// <summary>マテリアル名「C_RRGGBB」から色を作る。</summary>
        internal static Material Get(string name)
        {
            string key = name.Split(' ')[0];
            if (Mats.TryGetValue(key, out var m)) return m;
            var c = key.StartsWith("C_") ? H("#" + key.Substring(2, 6)) : Color.magenta;
            m = new Material(_template) { name = key };
            m.SetColor("_BaseColor", c);
            Mats[key] = m;
            return m;
        }

        /// <summary>様式 s の場面にカメラを合わせる。close = マシュマロの寄り。</summary>
        public static string Shot(int s, bool close)
        {
            var cam = Camera.main;
            var t = cam.transform;
            t.rotation = Quaternion.Euler(Pitch, Yaw, 0f);
            var o = new Vector3(s * Spacing, 0f, 0f);
            var focus = close ? HeroOn + new Vector3(0.6f, 0f, 0.4f) : Focus;
            cam.fieldOfView = close ? 9f : Fov;
            var flat = new Vector3(t.forward.x, 0f, t.forward.z).normalized;
            t.position = o + focus + flat * 0.6f - t.forward * Distance;
            return $"style {Styles[s]} close={close}";
        }

        internal static Texture2D Patches(Color a, Color b)
        {
            const int n = 12;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Repeat };
            var rng = new System.Random(3);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                tex.SetPixel(x, y, rng.NextDouble() < 0.45 ? b : a);
            tex.Apply();
            return tex;
        }

        internal static Texture2D Gingham(Color dark, Color light)
        {
            var mid = Color.Lerp(dark, light, 0.5f);
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
            {
                bool bx = x < 2, by = y < 2;
                tex.SetPixel(x, y, bx && by ? dark : (bx || by ? mid : light));
            }
            tex.Apply();
            return tex;
        }

        internal static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
    }
}
