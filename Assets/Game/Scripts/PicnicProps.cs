using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// ピクニックの世界の足場（マグカップ、重ねたお皿、サンドイッチの山、ジャムの瓶、バスケット）を、ブロックだけで組み立てる。
    ///
    /// どの足場も同じ決まりで作る：
    ///  - 天面のグループ（Top）は、原点が天面の高さ（y=0）。押されたときはこのグループごと潰す
    ///  - 天面の真ん中に、「ぴったり」の範囲と同じ大きさの目印を置く（どこを狙えばいいか見てわかる）
    ///  - 天面は白にしない（白いマシュマロが埋もれないように）
    ///  - 着地で色が変わるのは「天面の板」（Paint）
    /// </summary>
    public static class PicnicProps
    {
        public enum Kind { Mug, Plates, Sandwich, Jar, Basket }
        public const int KindCount = 5;
        public const float TopThickness = 0.28f;

        public struct Built
        {
            public Transform Top;
            public MeshRenderer Paint;
        }

        static readonly Color Cocoa = Hex("#9B6A52"), Foam = Hex("#FFE9D2");
        static readonly Color Bread = Hex("#F3D49A"), Crust = Hex("#D99A55"), Lettuce = Hex("#7CCB5B"),
                              Tomato = Hex("#FF6B5C"), Egg = Hex("#FFE066");
        static readonly Color WoodLight = Hex("#D9A066"), WoodDark = Hex("#B87D48"), Lid = Hex("#E8BD86");
        static readonly Color Cream = Hex("#FFF6E6");

        /// <param name="s">天面の一辺（当たり判定と同じ）</param>
        /// <param name="side">この足場の色（パレットの柱の色）</param>
        /// <param name="accent">パレットの差し色</param>
        /// <param name="mark">真ん中の目印の一辺（「ぴったり」の範囲の直径）</param>
        public static Built Build(Kind kind, Transform visual, float s, float groundY, Color side, Color accent, float mark, MaterialCache m)
        {
            var top = new GameObject("Top").transform;
            top.SetParent(visual, false);
            float w = s - 0.12f;                                   // 胴体は天面より少し細い
            float bottom = groundY - 0.2f;                         // 地面の少し下まで伸ばす（沈んでもすき間が出ないように）
            float colTop = -TopThickness * 0.4f;                   // 天面の板の中に少し食い込ませる
            var pastel = Color.Lerp(side, Color.white, 0.62f);
            Built b = default;
            b.Top = top;

            switch (kind)
            {
                case Kind.Mug:
                    Rounded(m, visual, bottom, colTop, w, side, 0.14f);
                    // 取っ手（カメラから見える -X 側）
                    float hx = -(w * 0.5f + 0.2f);
                    m.Box("Handle", visual, new Vector3(hx - 0.08f, -0.95f, 0f), new Vector3(0.22f, 0.95f, 0.26f), side);
                    m.Box("Handle", visual, new Vector3(hx + 0.08f, -0.55f, 0f), new Vector3(0.42f, 0.2f, 0.26f), side);
                    m.Box("Handle", visual, new Vector3(hx + 0.08f, -1.35f, 0f), new Vector3(0.42f, 0.2f, 0.26f), side);
                    b.Paint = Slab(m, top, s - 0.2f, Cocoa);           // ココアの表面
                    Rim(m, top, s, 0.11f, pastel);                    // 縁
                    Mark(m, top, mark, Foam);
                    break;

                case Kind.Plates:
                {
                    // お皿を交互の色・幅で積み重ねる
                    int i = 0;
                    for (float y = colTop; y > bottom; y -= 0.3f, i++)
                    {
                        float h = Mathf.Min(0.3f, y - bottom);
                        float pw = (i % 2 == 0) ? w : w - 0.1f;
                        m.Box("Plate", visual, new Vector3(0f, y - h * 0.5f, 0f), new Vector3(pw, h, pw), i % 2 == 0 ? side : pastel);
                    }
                    b.Paint = Slab(m, top, s, pastel);
                    Rim(m, top, s, 0.1f, side, 0.05f);                // 少し立ち上がったお皿の縁
                    Mark(m, top, mark, Cream);
                    break;
                }

                case Kind.Sandwich:
                {
                    // パン・レタス・トマト・たまご を繰り返し重ねる
                    Color[] layers = { Bread, Lettuce, Tomato, Egg };
                    float[] heights = { 0.34f, 0.08f, 0.1f, 0.1f };
                    float[] extra = { 0f, 0.08f, -0.04f, 0f };
                    int i = 0;
                    for (float y = colTop; y > bottom; i++)
                    {
                        int k = i % layers.Length;
                        float h = Mathf.Min(heights[k], y - bottom);
                        m.Box("Layer", visual, new Vector3(0f, y - h * 0.5f, 0f), new Vector3(w + extra[k], h, w + extra[k]), layers[k]);
                        y -= h;
                    }
                    b.Paint = Slab(m, top, s, Bread);
                    Rim(m, top, s, 0.1f, Crust);                      // パンの耳
                    Mark(m, top, mark, Tomato);
                    break;
                }

                case Kind.Jar:
                {
                    var jam = Color.Lerp(side, Color.black, 0.12f);
                    Rounded(m, visual, bottom, colTop - 0.35f, w, jam, 0.14f);
                    m.Box("Neck", visual, new Vector3(0f, colTop - 0.2f, 0f), new Vector3(w - 0.12f, 0.36f, w - 0.12f), Lid);
                    m.Box("Label", visual, new Vector3(0f, -1.3f, 0f), new Vector3(w + 0.02f, 0.6f, w + 0.02f), Cream);
                    // ふたにかぶせたギンガムチェックの布（4×4）
                    b.Paint = Slab(m, top, s, pastel);
                    float cell = s / 4f;
                    for (int x = 0; x < 4; x++)
                    for (int z = 0; z < 4; z++)
                    {
                        if ((x + z) % 2 == 1) continue;
                        m.Box("Check", top, new Vector3((x - 1.5f) * cell, 0.004f, (z - 1.5f) * cell),
                              new Vector3(cell, 0.01f, cell), Color.Lerp(side, Color.white, 0.3f), false);
                    }
                    Mark(m, top, mark, accent, 0.012f);
                    break;
                }

                default: // Basket
                {
                    // 編み目（横じまの2色）
                    int i = 0;
                    for (float y = colTop; y > bottom; y -= 0.24f, i++)
                    {
                        float h = Mathf.Min(0.24f, y - bottom);
                        float bw = (i % 2 == 0) ? w : w - 0.06f;
                        m.Box("Weave", visual, new Vector3(0f, y - h * 0.5f, 0f), new Vector3(bw, h, bw), i % 2 == 0 ? WoodLight : WoodDark);
                    }
                    b.Paint = Slab(m, top, s, Lid);
                    Rim(m, top, s, 0.1f, WoodDark);
                    Mark(m, top, mark, side);                          // ふたの上のナプキン
                    break;
                }
            }
            return b;
        }

        /// <summary>天面の板（上面が y=0）。着地で色が変わる部分。</summary>
        static MeshRenderer Slab(MaterialCache m, Transform top, float s, Color c)
        {
            return m.Box("Slab", top, new Vector3(0f, -TopThickness * 0.5f, 0f), new Vector3(s, TopThickness, s), c)
                    .GetComponent<MeshRenderer>();
        }

        /// <summary>天面のふち（4本の細い箱）。raise &gt; 0 で少し立ち上がる。</summary>
        static void Rim(MaterialCache m, Transform top, float s, float t, Color c, float raise = 0f)
        {
            float h = TopThickness + raise + 0.004f;
            float y = -TopThickness + h * 0.5f;
            m.Box("Rim", top, new Vector3(0f, y, (s - t) * 0.5f), new Vector3(s, h, t), c);
            m.Box("Rim", top, new Vector3(0f, y, -(s - t) * 0.5f), new Vector3(s, h, t), c);
            m.Box("Rim", top, new Vector3((s - t) * 0.5f, y, 0f), new Vector3(t, h, s - 2 * t), c);
            m.Box("Rim", top, new Vector3(-(s - t) * 0.5f, y, 0f), new Vector3(t, h, s - 2 * t), c);
        }

        /// <summary>真ん中の目印。大きさ＝「ぴったり」の範囲。</summary>
        static void Mark(MaterialCache m, Transform top, float size, Color c, float y = 0.006f)
        {
            m.Box("Mark", top, new Vector3(0f, y, 0f), new Vector3(size, 0.012f, size), c, false);
        }

        /// <summary>角を一段削った柱（3つの箱を十字に重ねる）。</summary>
        static void Rounded(MaterialCache m, Transform parent, float y0, float y1, float w, Color c, float b)
        {
            float h = y1 - y0;
            var center = new Vector3(0f, (y0 + y1) * 0.5f, 0f);
            m.Box("Body", parent, center, new Vector3(w, h, w - 2 * b), c);
            m.Box("Body", parent, center, new Vector3(w - 2 * b, h, w), c);
        }

        static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    }
}
