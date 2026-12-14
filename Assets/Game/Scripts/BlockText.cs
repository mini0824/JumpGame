using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace JumpGame
{
    /// <summary>
    /// ブロック（四角いマス）を並べて文字を描く。ゲームの世界がブロックでできているので、
    /// タイトルと点数の数字も同じタッチにそろえる。下に濃い色のマスをずらして重ね、厚みを出す。
    /// フォントのファイルを使わず、5段の点の並び（下の表）だけで描く。
    /// </summary>
    public class BlockText : MonoBehaviour
    {
        // 各文字の形。'#' がマス。高さはすべて5段、幅は文字ごとに違う
        static readonly Dictionary<char, string[]> Glyphs = new Dictionary<char, string[]>
        {
            ['0'] = new[] { "###", "#.#", "#.#", "#.#", "###" },
            ['1'] = new[] { ".#.", "##.", ".#.", ".#.", "###" },
            ['2'] = new[] { "###", "..#", "###", "#..", "###" },
            ['3'] = new[] { "###", "..#", ".##", "..#", "###" },
            ['4'] = new[] { "#.#", "#.#", "###", "..#", "..#" },
            ['5'] = new[] { "###", "#..", "###", "..#", "###" },
            ['6'] = new[] { "###", "#..", "###", "#.#", "###" },
            ['7'] = new[] { "###", "..#", "..#", ".#.", ".#." },
            ['8'] = new[] { "###", "#.#", "###", "#.#", "###" },
            ['9'] = new[] { "###", "#.#", "###", "..#", "###" },
            ['A'] = new[] { ".##.", "#..#", "####", "#..#", "#..#" },
            ['B'] = new[] { "###.", "#..#", "###.", "#..#", "###." },
            ['C'] = new[] { ".###", "#...", "#...", "#...", ".###" },
            ['D'] = new[] { "###.", "#..#", "#..#", "#..#", "###." },
            ['E'] = new[] { "####", "#...", "###.", "#...", "####" },
            ['F'] = new[] { "####", "#...", "###.", "#...", "#..." },
            ['G'] = new[] { ".###", "#...", "#.##", "#..#", ".###" },
            ['H'] = new[] { "#..#", "#..#", "####", "#..#", "#..#" },
            ['I'] = new[] { "###", ".#.", ".#.", ".#.", "###" },
            ['J'] = new[] { "...#", "...#", "...#", "#..#", ".##." },
            ['K'] = new[] { "#..#", "#.#.", "##..", "#.#.", "#..#" },
            ['L'] = new[] { "#...", "#...", "#...", "#...", "####" },
            ['M'] = new[] { "#...#", "##.##", "#.#.#", "#...#", "#...#" },
            ['N'] = new[] { "#..#", "##.#", "#.##", "#..#", "#..#" },
            ['O'] = new[] { ".##.", "#..#", "#..#", "#..#", ".##." },
            ['P'] = new[] { "####", "#..#", "####", "#...", "#..." }, // 右上の角も埋めて、輪を閉じる（F に見えないように）
            ['R'] = new[] { "###.", "#..#", "###.", "#.#.", "#..#" },
            ['S'] = new[] { ".###", "#...", ".##.", "...#", "###." },
            ['T'] = new[] { "#####", "..#..", "..#..", "..#..", "..#.." },
            ['U'] = new[] { "#..#", "#..#", "#..#", "#..#", ".##." },
            ['V'] = new[] { "#...#", "#...#", "#...#", ".#.#.", "..#.." },
            ['W'] = new[] { "#...#", "#...#", "#.#.#", "##.##", "#...#" },
            ['X'] = new[] { "#...#", ".#.#.", "..#..", ".#.#.", "#...#" },
            ['Y'] = new[] { "#...#", ".#.#.", "..#..", "..#..", "..#.." },
            ['!'] = new[] { "#", "#", "#", ".", "#" },
            ['+'] = new[] { "...", ".#.", "###", ".#.", "..." },
            [' '] = new[] { "..", "..", "..", "..", ".." },
        };

        /// <summary>タイトル用の縦7マスの文字。5マスでは P の輪が小さすぎて読みにくいので、
        /// 縦を伸ばし、丸いところは「角を1マス欠く」という同じ決まりで全部の文字をそろえる。</summary>
        static readonly Dictionary<char, string[]> Tall = new Dictionary<char, string[]>
        {
            ['J'] = new[] { "...#", "...#", "...#", "...#", "...#", "#..#", ".##." },
            ['U'] = new[] { "#..#", "#..#", "#..#", "#..#", "#..#", "#..#", ".##." },
            ['M'] = new[] { "#...#", "##.##", "#.#.#", "#.#.#", "#...#", "#...#", "#...#" },
            ['P'] = new[] { "###.", "#..#", "#..#", "###.", "#...", "#...", "#..." },
            ['!'] = new[] { "#", "#", "#", "#", "#", ".", "#" },
        };

        Dictionary<char, string[]> _glyphs = Glyphs;
        RectTransform _rt, _shadowRoot, _mainRoot;
        readonly List<Image> _main = new List<Image>();
        readonly List<Image> _shadow = new List<Image>();
        float _cell, _align;
        Color _mainColor, _shadowColor;
        string _text;

        public RectTransform Rect => _rt;

        /// <summary>align：0 = 左寄せ、0.5 = 中央、1 = 右寄せ（anchor の位置を基準に）。</summary>
        public static BlockText Create(Transform parent, string name, float cell, Color main, Color shadow,
                                       Vector2 anchor, Vector2 offset, float align)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var b = go.AddComponent<BlockText>();
            b._rt = (RectTransform)go.transform;
            b._rt.anchorMin = b._rt.anchorMax = anchor;
            b._rt.pivot = new Vector2(align, 0.5f);
            b._rt.anchoredPosition = offset;
            b._cell = cell;
            b._align = align;
            b._mainColor = main;
            b._shadowColor = shadow;
            b._shadowRoot = Child(b._rt, "Shadow");
            b._mainRoot = Child(b._rt, "Main");
            return b;
        }

        static RectTransform Child(RectTransform parent, string name)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        /// <summary>タイトル用の縦長の文字に切りかえる（Set の前に呼ぶ）。</summary>
        public BlockText UseTall()
        {
            _glyphs = Tall;
            _text = null;
            return this;
        }

        public void SetColors(Color main, Color shadow)
        {
            _mainColor = main;
            _shadowColor = shadow;
            foreach (var i in _main) i.color = main;
            foreach (var i in _shadow) i.color = shadow;
        }

        public void Set(string text)
        {
            if (text == _text) return;
            _text = text;
            text = text.ToUpperInvariant();

            // 全体の幅（マスの数）を先に数える
            int width = 0;
            for (int c = 0; c < text.Length; c++)
            {
                if (!_glyphs.TryGetValue(text[c], out var g)) continue;
                width += g[0].Length + (c < text.Length - 1 ? 1 : 0);
            }
            int rows = _glyphs == Tall ? 7 : 5;
            _rt.sizeDelta = new Vector2(width * _cell, rows * _cell);

            int used = 0, x = 0;
            float drop = _cell * 0.3f; // 影を右下にどれだけずらすか（ブロックの厚みに見える）
            foreach (char ch in text)
            {
                if (!_glyphs.TryGetValue(ch, out var g)) continue;
                for (int row = 0; row < rows; row++)
                    for (int col = 0; col < g[row].Length; col++)
                    {
                        if (g[row][col] != '#') continue;
                        var pos = new Vector2((x + col) * _cell, (rows - 1 - row) * _cell);
                        Place(Cell(_shadow, _shadowRoot, used, _shadowColor), pos + new Vector2(drop, -drop));
                        Place(Cell(_main, _mainRoot, used, _mainColor), pos);
                        used++;
                    }
                x += g[0].Length + 1;
            }
            for (int i = used; i < _main.Count; i++)
            {
                _main[i].gameObject.SetActive(false);
                _shadow[i].gameObject.SetActive(false);
            }
        }

        Image Cell(List<Image> list, RectTransform root, int index, Color color)
        {
            while (list.Count <= index)
            {
                var go = new GameObject("Cell", typeof(RectTransform));
                go.transform.SetParent(root, false);
                var img = go.AddComponent<Image>();
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = Vector2.zero;
                rt.pivot = Vector2.zero;
                list.Add(img);
            }
            var cell = list[index];
            cell.gameObject.SetActive(true);
            cell.color = color;
            return cell;
        }

        void Place(Image img, Vector2 pos)
        {
            img.rectTransform.anchoredPosition = pos;
            img.rectTransform.sizeDelta = new Vector2(_cell, _cell);
        }
    }
}
