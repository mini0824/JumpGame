using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 足場の下に広がる原っぱ。地面、スタート地点のレジャーシート、足場のまわりの草花・木、流れる雲の影をつくる。
    ///
    /// 木や茂みは、これから出てくる足場と重ならない場所にだけ置く。
    /// 足場は必ず「前（+Z）」か「右（+X）」に進むので、ある足場から見て
    ///   左奥（x が小さく z が大きい）と 右手前（x が大きく z が小さい）
    /// には、過去の足場も未来の足場も来ない。そこに置けば、あとから足場が木に刺さることはない。
    /// </summary>
    public class Meadow : MonoBehaviour
    {
        static readonly Color Grass = PicnicProps.Hex("#8DCB5C"), Stem = PicnicProps.Hex("#4C9A3F"),
                              Center = PicnicProps.Hex("#FFB81F"), Leaf = PicnicProps.Hex("#3FA35E"),
                              LeafDark = PicnicProps.Hex("#2E8455"), Trunk = PicnicProps.Hex("#8E5E3C"),
                              Rock = PicnicProps.Hex("#BDBACB");
        static readonly Color[] Petals =
            { PicnicProps.Hex("#FFF6E8"), PicnicProps.Hex("#FFD23F"), PicnicProps.Hex("#FF8FB1"), PicnicProps.Hex("#B7A4FF") };

        GameConfig _config;
        MaterialCache _mats;
        Camera _cam;
        GameObject _tuft, _flower, _bush, _tree, _rock;

        // 雲の影
        Transform[] _clouds;
        static readonly Vector3 Wind = new Vector3(0.9f, 0f, 0.35f);
        const float CloudArea = 46f;

        public void Init(GameConfig config, WorldPalette palette, MaterialCache mats, Material baseMaterial,
                         Material cloudMaterial, Camera cam)
        {
            _config = config;
            _mats = mats;
            _cam = cam;
            _tuft = Load("Tuft"); _flower = Load("Flower"); _bush = Load("Bush"); _tree = Load("Tree"); _rock = Load("Rock");

            float gy = config.groundY;
            // 原っぱ：ほんの少しだけ明るさの違うまだら模様（刈った芝生のむら）。のっぺりした一色に見えないように
            var ground = mats.Box("Ground", transform, new Vector3(0f, gy - 0.5f, 0f), new Vector3(2000f, 1f, 2000f), Color.white, false);
            var gm = new Material(baseMaterial) { name = "Mat_Grass" };
            gm.SetColor("_BaseColor", Color.white);
            gm.SetTexture("_BaseMap", Patches(palette.ground, Color.Lerp(palette.ground, Color.white, 0.07f)));
            gm.SetTextureScale("_BaseMap", new Vector2(2000f / 36f, 2000f / 36f)); // 36 ごとに繰り返す
            ground.GetComponent<MeshRenderer>().sharedMaterial = gm;

            // スタート地点のレジャーシート（赤と白のギンガムチェック）
            var sheet = mats.Box("PicnicSheet", transform, new Vector3(-0.6f, gy + 0.015f, -0.6f), new Vector3(7f, 0.03f, 7f), Color.white, false);
            var m = new Material(baseMaterial) { name = "Mat_Gingham" };
            m.SetColor("_BaseColor", Color.white);
            m.SetTexture("_BaseMap", GinghamTexture(PicnicProps.Hex("#EE5A4E"), PicnicProps.Hex("#FFF4E0")));
            m.SetTextureScale("_BaseMap", new Vector2(7f, 7f)); // 1マス＝0.5
            sheet.GetComponent<MeshRenderer>().sharedMaterial = m;

            if (cloudMaterial != null) MakeClouds(cloudMaterial);
        }

        static GameObject Load(string name) => Resources.Load<GameObject>("Models/Decor/" + name);

        /// <summary>新しい足場のまわりに、草花と（置ける場所なら）茂み・岩・木を置く。足場が消えると一緒に消える。</summary>
        public void Decorate(Transform platformRoot, Vector3 top, float size)
        {
            float gy = _config.groundY;
            var c = new Vector3(top.x, gy, top.z);

            // 小さな草花はどこに置いてもよい（足場と重なっても、足場の中に隠れるだけ）
            for (int i = 0; i < 9; i++)
                Place(_tuft, platformRoot, c + Scatter(1.2f, 7f), Random.Range(0.8f, 1.3f), Grass);
            for (int i = 0; i < 7; i++)
                Place(_flower, platformRoot, c + Scatter(1.2f, 7f), Random.Range(1.2f, 1.7f), Petals[Random.Range(0, Petals.Length)]);

            // 大きな物は「左奥」と「右手前」だけ（上の説明）
            for (int side = 0; side < 2; side++)
            {
                if (Random.value < 0.55f) Place(_bush, platformRoot, c + Quadrant(side, 1.9f, 5f), Random.Range(0.8f, 1.3f), Leaf);
                if (Random.value < 0.35f) Place(_rock, platformRoot, c + Quadrant(side, 1.7f, 4f), Random.Range(0.7f, 1.4f), Rock);
                if (Random.value < 0.4f) Place(_tree, platformRoot, c + Quadrant(side, 3.4f, 8f), Random.Range(1.0f, 1.5f), Leaf);
            }
        }

        static Vector3 Scatter(float min, float max)
        {
            float a = Random.Range(0f, Mathf.PI * 2f), r = Random.Range(min, max);
            return new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
        }

        /// <summary>side 0 = 左奥（-X, +Z）、1 = 右手前（+X, -Z）。margin は足場の中心からの最低距離（x と z の両方）。</summary>
        static Vector3 Quadrant(int side, float margin, float spread)
        {
            float a = margin + Random.Range(0f, spread), b = margin + Random.Range(0f, spread);
            return side == 0 ? new Vector3(-a, 0f, b) : new Vector3(a, 0f, -b);
        }

        void Place(GameObject prefab, Transform parent, Vector3 pos, float scale, Color main)
        {
            if (prefab == null) return;
            var go = Instantiate(prefab, pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), parent);
            go.transform.localScale = Vector3.one * scale;
            var r = go.GetComponentInChildren<MeshRenderer>();
            r.sharedMaterials = PicnicProps.Recolor(r.sharedMaterials, n => DecorColor(n, main), _mats, out _);
            // 草花は小さいので影を落とさない（地面がちらつかないように）
            bool big = prefab == _tree || prefab == _bush || prefab == _rock;
            r.shadowCastingMode = big ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static Color DecorColor(string part, Color main)
        {
            switch (part)
            {
                case "Stem": return Stem;
                case "Center": return Center;
                case "LeafDark": return LeafDark;
                case "Trunk": return Trunk;
                default: return main; // Grass, Petal, Leaf, Rock
            }
        }

        // ---------------------------------------------------------------- 雲の影

        /// <summary>
        /// 空は画面に映らないので、「雲の影」が地面を流れることで青空の下だとわかるようにする。
        /// 半透明の丸い影を地面すれすれに置き、風で流す。画面の外に出たら反対側へ回り込ませる。
        /// </summary>
        void MakeClouds(Material mat)
        {
            mat = new Material(mat); // 元のマテリアル（ファイル）を書き換えないよう、複製して使う
            mat.SetTexture("_BaseMap", SoftDisc());
            _clouds = new Transform[5];
            for (int i = 0; i < _clouds.Length; i++)
            {
                var cloud = new GameObject("CloudShadow").transform;
                cloud.SetParent(transform, false);
                // 丸を3つ重ねて、雲らしいでこぼこの形に
                for (int k = 0; k < 3; k++)
                {
                    var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                    Destroy(q.GetComponent<Collider>());
                    q.transform.SetParent(cloud, false);
                    q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                    q.transform.localPosition = new Vector3((k - 1) * 3.2f, k * 0.002f, Random.Range(-1.2f, 1.2f));
                    q.transform.localScale = Vector3.one * Random.Range(5f, 8f);
                    var r = q.GetComponent<MeshRenderer>();
                    r.sharedMaterial = mat;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    r.receiveShadows = false;
                }
                cloud.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                _clouds[i] = cloud;
                cloud.position = new Vector3(Random.Range(-0.5f, 0.5f) * CloudArea, _config.groundY + 0.04f + i * 0.004f,
                                             Random.Range(-0.5f, 0.5f) * CloudArea);
            }
        }

        void Update()
        {
            if (_clouds == null || _cam == null) return;
            // カメラが見ている地面の点
            var ct = _cam.transform;
            float t = (ct.position.y - _config.groundY) / Mathf.Max(0.01f, -ct.forward.y);
            var focus = ct.position + ct.forward * t;
            float half = CloudArea * 0.5f;
            for (int i = 0; i < _clouds.Length; i++)
            {
                var p = _clouds[i].position + Wind * Time.deltaTime;
                // 見ている点のまわりの四角い範囲から出たら、反対側に回り込む
                p.x = focus.x + Mathf.Repeat(p.x - focus.x + half, CloudArea) - half;
                p.z = focus.z + Mathf.Repeat(p.z - focus.z + half, CloudArea) - half;
                _clouds[i].position = p;
            }
        }

        /// <summary>なめらかなまだら模様（小さな乱数の格子を、なめらかに引き伸ばす）。</summary>
        static Texture2D Patches(Color a, Color b)
        {
            const int n = 12;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Repeat,
                name = "GrassPatches",
            };
            var rng = new System.Random(3);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                tex.SetPixel(x, y, rng.NextDouble() < 0.45 ? b : a);
            tex.Apply();
            return tex;
        }

        /// <summary>ふちがやわらかい丸（中心は不透明、ふちに向かって消える）。</summary>
        static Texture2D SoftDisc()
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "SoftDisc" };
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = new Vector2(x - n / 2f + 0.5f, y - n / 2f + 0.5f).magnitude / (n / 2f);
                float a = 1f - Mathf.SmoothStep(0.55f, 1f, d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            tex.Apply();
            return tex;
        }

        /// <summary>
        /// ギンガムチェックを4×4ピクセルで作る。縦と横の帯が重なる所が一番濃く、片方だけの所が中間、どちらもない所が淡い。
        /// 点で拡大（Point）するので、ぼやけず、くっきりした格子になる。
        /// </summary>
        static Texture2D GinghamTexture(Color dark, Color light)
        {
            var mid = Color.Lerp(dark, light, 0.5f);
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                name = "Gingham",
            };
            for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
            {
                bool bx = x < 2, by = y < 2;
                tex.SetPixel(x, y, bx && by ? dark : (bx || by ? mid : light));
            }
            tex.Apply();
            return tex;
        }
    }
}
