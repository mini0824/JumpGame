using UnityEngine;

namespace JumpGame.DesignLab
{
    /// <summary>
    /// 追いかけてくるダチョウの見た目の候補を並べて撮る（Art/Blender/build_ostrich.py が作るモデル）。
    /// 使い方：CatalogLab.Build() のあとに OstrichLab.Build() → OstrichLab.Shot(i)。
    /// </summary>
    public static class OstrichLab
    {
        public static string[] Items = { "O1_Round", "O2_Fluffy", "O3_Chick", "O4_Giant" };
        static string _folder = "Ostrich";
        static float _side = 3.2f, _fov = 13f, _up = 1.6f;   // 追っ手の位置（足場からの距離）・撮るときの画角・注視点の高さ
        const float X0 = 1650f, Step = 60f;

        /// <summary>グース（ガチョウ）の候補。Art/Blender/build_goose.py が作る。ダチョウより大きいので少し離して置く。</summary>
        public static string BuildGoose()
        {
            Items = new[] { "G1_ScarfGoose", "G2_GreyGoose", "G3_ChubbyGoose", "G4_GiantGoose" };
            _folder = "Goose"; _side = 4.6f; _fov = 18f; _up = 2.4f;
            return Build();
        }

        static Vector3 Center(int i) => new Vector3(X0 + i * Step, StyleLab.Ground, 0f);

        public static string Build()
        {
            var root = new GameObject("Ostriches").transform;
            var cam = Camera.main.transform;
            var toCam = -new Vector3(cam.forward.x, 0f, cam.forward.z).normalized;
            var right = new Vector3(cam.right.x, 0f, cam.right.z).normalized;
            for (int i = 0; i < Items.Length; i++)
            {
                var c = Center(i);
                bool giant = i == 3;
                // 足場（マグカップ）とマシュマロ
                var mug = StyleLab.Place("Catalog", "01_Mug", root, c, 0f, 1f);
                var hero = StyleLab.Place("C", "Marshmallow", root, c + toCam * 0.35f + Vector3.up * 2.5f, 0f, 1f);
                hero.rotation = Quaternion.LookRotation(Vector3.Slerp(toCam, right, 0.35f));   // 顔はカメラ側、少し逃げる向き
                // ダチョウはマシュマロの後ろ（画面の左奥）から追いかけてくる
                var at = c - right * (giant ? 9f : _side) - toCam * (giant ? 6f : 1.2f);
                var o = StyleLab.Place(_folder, Items[i], root, at, 0f, 1f);
                var look = (c - at); look.y = 0f;
                o.rotation = Quaternion.LookRotation(Vector3.Slerp(look.normalized, toCam, 0.6f));
                // まわりに草花
                var rng = new System.Random(i + 3);
                for (int k = 0; k < (giant ? 40 : 14); k++)
                {
                    float a = (float)rng.NextDouble() * Mathf.PI * 2f, r = 2f + (float)rng.NextDouble() * (giant ? 14f : 6f);
                    StyleLab.Place("C", k % 3 == 0 ? "FlowerWhite" : k % 5 == 0 ? "FlowerPink" : "Tuft", root,
                        c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r), a * 57f, 0.9f);
                }
            }
            return "ostriches built";
        }

        public static string Shot(int i)
        {
            var cam = Camera.main;
            var t = cam.transform;
            t.rotation = Quaternion.Euler(50f, 45f, 0f);
            bool giant = i == 3;
            cam.fieldOfView = giant ? 22f : _fov;
            var right = new Vector3(t.right.x, 0f, t.right.z).normalized;
            var focus = Center(i) - right * (giant ? 3f : _side * 0.47f) + Vector3.up * (giant ? 1f : _up);
            t.position = focus - t.forward * 31f;
            return Items[i];
        }
    }
}
