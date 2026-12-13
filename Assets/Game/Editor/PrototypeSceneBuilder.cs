// 試作シーンと設定ファイルを、コードから組み立てるエディタ専用スクリプト。
// 手作業のクリックに頼らないので、何度でも同じ状態を作り直せる。
// 使い方：メニュー JumpGame > Build Prototype Scene、または PrototypeSceneBuilder.Build() を実行。
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JumpGame.EditorTools
{
    public static class PrototypeSceneBuilder
    {
        const string Root = "Assets/Game";
        const string SettingsDir = Root + "/Settings";
        const string ScenePath = Root + "/Scenes/Prototype.unity";

        [MenuItem("JumpGame/Build Prototype Scene")]
        public static string Build()
        {
            System.IO.Directory.CreateDirectory(SettingsDir);
            System.IO.Directory.CreateDirectory(Root + "/Scenes");
            // 先に新しいシーンを開く（後から開くと、読み込んだばかりの設定ファイルがメモリから手放されてしまう）
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var config = LoadOrCreate<GameConfig>($"{SettingsDir}/GameConfig.asset");
            var palettes = new[]
            {
                // ピクニック：青空の下の原っぱ。影は青紫に寄せて、日なたの暖かさと対比させる
                Palette("P_Picnic", "ピクニック", "#A9DDF6", "#4F9A48", "#FFF4E0", new[] { "#FF6B5C", "#3C9BE0", "#FFC23A", "#FF8FB1" },
                    "#FFF8F1", "#FF6B5C", "#CDEBFF", "#E4EDD9", "#5A64AE"),
                Palette("J_Lavender", "ラベンダー", "#E9E1FF", "#B6A5EE", "#F4EBF1", new[] { "#FF5C7C", "#FFAF36", "#20B2BE" },
                    "#FFE65A", "#FF5C7C", "#C8C4FF", "#E6D5EA", "#5A47A6"),
                Palette("H_Soda", "ソーダ", "#BFE6DE", "#5A9C93", "#F4F0E2", new[] { "#FF6A55", "#FFC53A", "#3F5BD8" },
                    "#FFF4E4", "#FF6A55", "#B5D8FF", "#D9E6DC", "#4D73B0"),
                Palette("A2_ClearPrint", "澄んだ刷り色", "#FCEFD9", "#F1D9B4", "#F7EBD3", new[] { "#1B9F98", "#F0503A", "#3554B8" },
                    "#FFC22E", "#F0503A", "#A9BFFF", "#EBCDB4", "#6B5AAE"),
            };
            var baseMat = BaseMaterial();
            var profile = VolumeProfileAsset();

            var urp = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
            urp.shadowDistance = 70f;
            EditorUtility.SetDirty(urp);

            // ---- シーン ----

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.nearClipPlane = 1f;
            cam.farClipPlane = 300f;
            camGo.AddComponent<AudioListener>();
            var camData = cam.GetUniversalAdditionalCameraData();
            camData.renderPostProcessing = true;
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            // 光はカメラの左奥から。影が手前右に落ちて、足場の形が読みやすくなる
            sunGo.transform.rotation = Quaternion.Euler(48f, config.cameraYaw - 52f, 0f);

            var vol = new GameObject("Global Volume").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;

            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            var so = new SerializedObject(gm);
            so.FindProperty("config").objectReferenceValue = config;
            so.FindProperty("baseMaterial").objectReferenceValue = baseMat;
            so.FindProperty("cloudShadowMaterial").objectReferenceValue = CloudShadowMaterial();
            so.FindProperty("sun").objectReferenceValue = sun;
            so.FindProperty("cam").objectReferenceValue = cam;
            var arr = so.FindProperty("palettes");
            arr.arraySize = palettes.Length;
            for (int i = 0; i < palettes.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = palettes[i];
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            return "built " + ScenePath;
        }

        static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a != null) return a;
            a = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(a, path);
            return a;
        }

        static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

        static WorldPalette Palette(string file, string label, string bg, string ground, string top, string[] sides,
            string body, string accent, string sky, string eq, string gnd)
        {
            var p = LoadOrCreate<WorldPalette>($"{SettingsDir}/Palette_{file}.asset");
            p.displayName = file.Split('_')[0];
            p.background = H(bg);
            p.ground = H(ground);
            p.platformTop = H(top);
            p.platformSides = System.Array.ConvertAll(sides, H);
            p.body = H(body);
            p.accent = H(accent);
            p.eye = H("#1D1A26");
            p.sun = H("#FFF1DA");
            p.sunIntensity = 1.15f;
            p.ambientSky = H(sky);
            p.ambientEquator = H(eq);
            p.ambientGround = H(gnd);
            EditorUtility.SetDirty(p);
            return p;
        }

        // すべての箱の元になるマテリアル。テカりと周囲の映り込みを切って、色面をはっきり見せる
        static Material BaseMaterial()
        {
            const string path = SettingsDir + "/Mat_Base.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetFloat("_Smoothness", 0.08f);
            m.SetFloat("_SpecularHighlights", 0f);
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.SetFloat("_EnvironmentReflections", 0f);
            m.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            EditorUtility.SetDirty(m);
            return m;
        }

        // 雲の影：光の影響を受けない半透明の色。地面に重ねて、少し暗く青紫に沈める
        static Material CloudShadowMaterial()
        {
            const string path = SettingsDir + "/Mat_CloudShadow.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", new Color(0.24f, 0.26f, 0.55f, 0.16f));
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(m);
            return m;
        }

        // 画面全体の色の処理。明るい色が灰色にくすまないよう、トーンマッピングは切る
        static VolumeProfile VolumeProfileAsset()
        {
            const string path = SettingsDir + "/VolumeProfile_Clean.asset";
            var prof = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (prof == null)
            {
                prof = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(prof, path);
            }
            T Get<T>() where T : VolumeComponent
            {
                if (!prof.TryGet<T>(out var c)) { c = prof.Add<T>(true); AssetDatabase.AddObjectToAsset(c, prof); }
                c.active = true;
                return c;
            }
            Get<Tonemapping>().mode.Override(TonemappingMode.None);
            Get<ColorAdjustments>().contrast.Override(3f);
            Get<Vignette>().intensity.Override(0f); // 画面の隅を暗くしない（くっきりした画面のため）
            Get<Bloom>().intensity.Override(0f);    // 白い天面のまわりがにじまないように
            EditorUtility.SetDirty(prof);
            return prof;
        }
    }
}
