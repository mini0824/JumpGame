using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// ピクニックの世界の足場（マグカップ、重ねたお皿、サンドイッチ、ジャムの瓶、バスケット、切り株）。
    /// 形は Blender で作ったモデル（Art/Blender/build_props.py が自動生成 → Resources/Models/Props）。
    ///
    /// モデルの決まり：
    ///  - 原点＝天面の中心。幅は 1 なので、足場の大きさに合わせて横方向だけ拡大する
    ///  - 色はモデルに持たせず、マテリアルの「名前」（Body, Paint など）を見てここで塗る
    ///    → 配色を変えてもモデルを作り直さなくてよい
    ///  - 「Paint」が、着地で色が変わる部分
    /// </summary>
    public static class PicnicProps
    {
        public enum Kind { Mug, Plates, Sandwich, Jar, Basket, Stump }
        public const int KindCount = 6;

        public struct Built
        {
            public Transform Model;
            public MeshRenderer Renderer;
            public int PaintSlot;
        }

        // 食べ物や木の色は、世界の配色が変わっても「その物の色」のまま
        static readonly Color Cocoa = Hex("#8C5A43"), Cream = Hex("#FFF4E0");
        static readonly Color Bread = Hex("#F6D49A"), BreadTop = Hex("#EDBB73"), Cheese = Hex("#FFD34D"),
                              Tomato = Hex("#F2493A"), Lettuce = Hex("#6CC24A"), Board = Hex("#C98B55");
        static readonly Color Lid = Hex("#E2B06E"), WoodA = Hex("#DDA468"), WoodB = Hex("#B97D48"),
                              Bark = Hex("#9A6B46"), Ring = Hex("#C9935E"), StumpTop = Hex("#F0CF98");

        static GameObject[] s_models;

        public static Built Build(Kind kind, Transform parent, float size, Color side, MaterialCache m)
        {
            if (s_models == null)
            {
                s_models = new GameObject[KindCount];
                for (int i = 0; i < KindCount; i++)
                    s_models[i] = Resources.Load<GameObject>("Models/Props/" + (Kind)i);
            }
            var go = Object.Instantiate(s_models[(int)kind], parent, false);
            go.name = kind.ToString();
            go.transform.localScale = new Vector3(size, 1f, size);

            var r = go.GetComponentInChildren<MeshRenderer>();
            r.sharedMaterials = Recolor(r.sharedMaterials, n => ColorOf(kind, n, side), m, out int paint);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return new Built { Model = go.transform, Renderer = r, PaintSlot = paint };
        }

        /// <summary>モデルのマテリアルを、名前に応じた色のマテリアルに置き換える。「Paint」の番号も返す。</summary>
        public static Material[] Recolor(Material[] mats, System.Func<string, Color> colorOf, MaterialCache m, out int paintSlot)
        {
            paintSlot = -1;
            var result = new Material[mats.Length];
            for (int i = 0; i < mats.Length; i++)
            {
                string n = mats[i] != null ? mats[i].name.Split(' ')[0] : "";
                if (n == "Paint") paintSlot = i;
                result[i] = m.Get(colorOf(n));
            }
            return result;
        }

        /// <summary>マテリアルの名前 → 色。side はこの足場に割り当てた色（パレットの足場の色）。</summary>
        static Color ColorOf(Kind kind, string part, Color side)
        {
            switch (part)
            {
                case "Body": return side;
                case "Accent": return kind == Kind.Jar ? side : Cream;
                case "PlateA": return side;
                case "PlateB": return Cream;
                case "Rim": return side;
                case "Bread": return Bread;
                case "Cheese": return Cheese;
                case "Tomato": return Tomato;
                case "Lettuce": return Lettuce;
                case "Board": return Board;
                case "Jam": return Color.Lerp(side, Color.black, 0.12f);
                case "Label": return Cream;
                case "Lid": return Lid;
                case "WoodA": return WoodA;
                case "WoodB": return WoodB;
                case "Bark": return Bark;
                case "Ring": return Ring;
                case "Paint":
                    switch (kind)
                    {
                        case Kind.Mug: return Cocoa;
                        case Kind.Sandwich: return BreadTop;
                        case Kind.Basket: return Lid;
                        case Kind.Stump: return StumpTop;
                        default: return Color.Lerp(side, Color.white, 0.6f); // お皿の内側、瓶にかぶせた布
                    }
                default: return side;
            }
        }

        public static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    }
}
