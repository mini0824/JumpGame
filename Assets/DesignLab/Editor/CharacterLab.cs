using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JumpGame.DesignLab
{
    /// <summary>
    /// 操作キャラの候補（ピクニックの食べ物）を、ゲームと同じ光・カメラの角度で並べて撮るための比較シーン。
    /// どれもブロックの組み合わせだけで作る。角は一段ずつ削って、丸みと柔らかさを出す。
    /// </summary>
    public static class CharacterLab
    {
        static readonly Dictionary<Color, Material> Mats = new Dictionary<Color, Material>();
        static Material _template;
        static readonly List<Transform> Chars = new List<Transform>();

        const float Yaw = 45f, Pitch = 50f;
        static readonly Color Eye = H("#1D1A26");
        static readonly Color Cheek = H("#FF9DB0");

        [MenuItem("JumpGame/Design Lab/Build Character Lab")]
        public static string Build()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Mats.Clear();
            Chars.Clear();
            _template = AssetDatabase.LoadAssetAtPath<Material>("Assets/Game/Settings/Mat_Base.mat");

            // ゲームと同じ環境（配色J）
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = H("#C8C4FF");
            RenderSettings.ambientEquatorColor = H("#E6D5EA");
            RenderSettings.ambientGroundColor = H("#5A47A6");

            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = H("#FFF1DA");
            sun.intensity = 1.15f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sunGo.transform.rotation = Quaternion.Euler(48f, Yaw - 52f, 0f);

            var volGo = new GameObject("Global Volume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>("Assets/Game/Settings/VolumeProfile_Clean.asset");

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = H("#E9E1FF");
            cam.fieldOfView = 16f;
            cam.nearClipPlane = 1f;
            cam.farClipPlane = 200f;
            var data = camGo.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            camGo.transform.rotation = Quaternion.Euler(Pitch, Yaw, 0f);
            camGo.transform.position = new Vector3(0f, 0.5f, 0f) - camGo.transform.forward * 22f;

            var world = new GameObject("World").transform;
            Box("Ground", world, new Vector3(0f, -2.5f, 0f), new Vector3(400f, 1f, 400f), H("#B6A5EE"), false);

            // カメラから見て横一列に並べる
            var right = camGo.transform.right; right.y = 0f; right.Normalize();
            var toCam = -camGo.transform.forward; toCam.y = 0f; toCam.Normalize();
            var sides = new[] { H("#FF5C7C"), H("#FFAF36"), H("#20B2BE"), H("#FF5C7C"), H("#FFAF36") };
            System.Action<Transform>[] makers = { Marshmallow, Dango, Onigiri, Jelly, Sandwich };
            string[] names = { "Marshmallow", "Dango", "Onigiri", "Jelly", "Sandwich" };
            for (int i = 0; i < makers.Length; i++)
            {
                var pos = right * ((i - 2) * 2.6f);
                // 足場（ゲームと同じ作り）
                var plat = new GameObject("Platform_" + names[i]).transform;
                plat.SetParent(world, false);
                plat.position = pos;
                Box("Column", plat, new Vector3(0f, -1.1f, 0f), new Vector3(1.6f, 1.9f, 1.6f), sides[i]);
                Box("Top", plat, new Vector3(0f, -0.14f, 0f), new Vector3(1.72f, 0.28f, 1.72f), Color.Lerp(sides[i], Color.white, 0.55f)); // 白いキャラが埋もれないよう、天面は淡い色

                var ch = new GameObject(names[i]).transform;
                ch.SetParent(world, false);
                ch.position = pos;
                ch.rotation = Quaternion.LookRotation(toCam, Vector3.up);
                var squash = new GameObject("Squash").transform;
                squash.SetParent(ch, false);
                makers[i](squash);
                Chars.Add(squash);
            }
            return "built " + Chars.Count;
        }

        /// <summary>0 = 普段の形、1 = 溜めきって潰れた形（ゲームと同じ潰れ方）。</summary>
        public static string Squash(float amount)
        {
            foreach (var go in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                if (go.name != "Squash") continue;
                float sy = 1f - 0.42f * amount;
                float sxz = 1f + (1f - sy) * 0.5f;
                go.localScale = new Vector3(sxz, sy, sxz);
            }
            return "squash " + amount;
        }

        // ---------- キャラ ----------

        // マシュマロ：ころんとした円柱。いちばん柔らかく潰れる
        static void Marshmallow(Transform t)
        {
            Rounded(t, new Vector3(0f, 0.42f, 0f), new Vector3(0.78f, 0.84f, 0.78f), H("#FFF8F1"), 0.1f);
            Face(t, 0.52f, 0.39f, 0.16f);
        }

        // だんご：串に3つ（成長で1つずつ増える想定）
        static void Dango(Transform t)
        {
            Box("Stick", t, new Vector3(0f, 0.62f, 0f), new Vector3(0.07f, 1.3f, 0.07f), H("#D9B27C"));
            Rounded(t, new Vector3(0f, 0.2f, 0f), new Vector3(0.5f, 0.4f, 0.5f), H("#A8D98A"), 0.08f);
            Rounded(t, new Vector3(0f, 0.6f, 0f), new Vector3(0.52f, 0.42f, 0.52f), H("#FFF8EE"), 0.08f);
            Rounded(t, new Vector3(0f, 1.0f, 0f), new Vector3(0.5f, 0.4f, 0.5f), H("#FFB8C9"), 0.08f);
            Face(t, 0.62f, 0.26f, 0.11f);
        }

        // おにぎり：段で三角を作り、下にのり
        static void Onigiri(Transform t)
        {
            var rice = H("#FFFDF7");
            Rounded(t, new Vector3(0f, 0.2f, 0f), new Vector3(0.86f, 0.4f, 0.5f), rice, 0.07f);
            Rounded(t, new Vector3(0f, 0.5f, 0f), new Vector3(0.64f, 0.3f, 0.5f), rice, 0.07f);
            Rounded(t, new Vector3(0f, 0.74f, 0f), new Vector3(0.38f, 0.2f, 0.48f), rice, 0.06f);
            Box("Nori", t, new Vector3(0f, 0.17f, 0.02f), new Vector3(0.46f, 0.34f, 0.52f), H("#2F3B33"));
            Face(t, 0.5f, 0.26f, 0.12f);
        }

        // ゼリー：型抜きの段つき。上に果物
        static void Jelly(Transform t)
        {
            Rounded(t, new Vector3(0f, 0.22f, 0f), new Vector3(0.82f, 0.44f, 0.82f), H("#FF6F91"), 0.08f);
            Rounded(t, new Vector3(0f, 0.56f, 0f), new Vector3(0.62f, 0.26f, 0.62f), H("#FF8AA6"), 0.07f);
            Box("Fruit", t, new Vector3(0.08f, 0.76f, 0f), new Vector3(0.2f, 0.16f, 0.2f), H("#FFAF36"));
            Box("Leaf", t, new Vector3(0.12f, 0.86f, 0f), new Vector3(0.12f, 0.05f, 0.06f), H("#7CCB5B"));
            Face(t, 0.4f, 0.41f, 0.14f);
        }

        // サンドイッチ：パンと具の層が横から見える
        static void Sandwich(Transform t)
        {
            float w = 0.86f, d = 0.7f;
            var bread = H("#FFF1D6");
            Rounded(t, new Vector3(0f, 0.11f, 0f), new Vector3(w, 0.22f, d), bread, 0.05f);
            Box("Lettuce", t, new Vector3(0f, 0.25f, 0f), new Vector3(w + 0.06f, 0.07f, d + 0.06f), H("#7CCB5B"));
            Box("Tomato", t, new Vector3(0f, 0.32f, 0f), new Vector3(w - 0.04f, 0.07f, d - 0.04f), H("#FF5C5C"));
            Box("Egg", t, new Vector3(0f, 0.39f, 0f), new Vector3(w, 0.07f, d), H("#FFE066"));
            Rounded(t, new Vector3(0f, 0.53f, 0f), new Vector3(w, 0.22f, d), bread, 0.05f);
            Face(t, 0.54f, d * 0.5f + 0.005f, 0.14f);
        }

        // ---------- 部品 ----------

        /// <summary>目2つとほっぺ。z = 顔の面の位置。</summary>
        static void Face(Transform t, float y, float z, float gap)
        {
            Box("EyeL", t, new Vector3(-gap, y, z), new Vector3(0.08f, 0.13f, 0.02f), Eye, false);
            Box("EyeR", t, new Vector3(gap, y, z), new Vector3(0.08f, 0.13f, 0.02f), Eye, false);
            Box("CheekL", t, new Vector3(-gap - 0.1f, y - 0.11f, z), new Vector3(0.1f, 0.05f, 0.02f), Cheek, false);
            Box("CheekR", t, new Vector3(gap + 0.1f, y - 0.11f, z), new Vector3(0.1f, 0.05f, 0.02f), Cheek, false);
        }

        /// <summary>角を一段削った箱（3つの箱を十字に重ねる）。ブロック調のまま丸みが出る。</summary>
        static void Rounded(Transform t, Vector3 c, Vector3 s, Color col, float b)
        {
            Box("R", t, c, new Vector3(s.x, s.y - 2 * b, s.z - 2 * b), col);
            Box("R", t, c, new Vector3(s.x - 2 * b, s.y - 2 * b, s.z), col);
            Box("R", t, c, new Vector3(s.x - 2 * b, s.y, s.z - 2 * b), col);
        }

        static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Color color, bool shadow = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = size;
            var r = go.GetComponent<MeshRenderer>();
            if (!Mats.TryGetValue(color, out var m))
            {
                m = new Material(_template);
                m.SetColor("_BaseColor", color);
                Mats[color] = m;
            }
            r.sharedMaterial = m;
            r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return go;
        }

        static Color H(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
    }
}
