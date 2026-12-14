using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace JumpGame
{
    /// <summary>
    /// 画面表示。3つの画面を切り替える：
    ///  ① タイトル（ゲーム名・始め方・最高記録）
    ///  ② 遊んでいる間（点数・はらぺこの近さ）
    ///  ③ 結果（点数・最高記録・ぴったりの回数など）
    /// デザインは、出てくるキャラクターの形と色から作る：
    ///  ・スタートボタンと「落ちた」ときの結果は、主人公（黄色い体・ピンクの帽子・黒い目）の顔
    ///  ・「食べられた」ときの結果は、はらぺこの口の中（紫のあご・白い歯・飛び出た目）
    ///  ・うんちの姿で「踏まれた」ときの結果は、うんちの形（3段重ね）
    /// 世界がブロックでできているので、UI も角ばった板と「ブロック文字」でそろえ、
    /// 影は色を変えた板をずらして重ねる（ぼかし影や丸い角は使わない）。
    /// 言葉は、日本の小学生でも読めるくらいの簡単な英語だけにする。
    /// </summary>
    public class Hud : MonoBehaviour
    {
        /// <summary>どうやって終わったか。結果のカードの形が変わる。</summary>
        public enum End { Fell, Eaten, Stomped }

        static readonly Color Poop = new Color(0.56f, 0.36f, 0.22f);
        static readonly Color PoopChoc = new Color(0.2f, 0.13f, 0.08f), PoopCaramel = new Color(0.87f, 0.6f, 0.31f), PoopCocoa = new Color(0.46f, 0.28f, 0.15f);

        Color _ink, _paper, _shade, _deep, _accent, _body;
        Predator.Colors _hunter;
        RectTransform _canvas;

        // ① タイトル
        CanvasGroup _title;
        RectTransform _pad, _padFace, _gaugeFill;
        Text _padLabel;
        Text _titleBest;
        float _titleAlpha = 1f;
        RectTransform[] _titleLetters;
        float[] _titleX;
        float _titleBaseY, _titleAnimT;

        // ② 遊んでいる間
        CanvasGroup _play;
        BlockText _score;
        Text _message, _hint, _dangerLabel;
        RectTransform _popup;
        CanvasGroup _popupGroup;
        BlockText _popMain, _popSub;
        Image[] _danger;
        int _dangerLevel;
        float _popupT = 1f;

        // ③ 結果（食べられた／落ちた で別のカード）
        class Card
        {
            public RectTransform Root, Retry, NewBest, PoopMark;
            public Image Face;
            public BlockText Title, Reason, Label, Score, Best, Stats, Stats2;
            public readonly List<Image> Deep = new List<Image>(), Darker = new List<Image>(), Faint = new List<Image>();

            /// <summary>その回の空の色に合わせて、濃い色の部分を塗り直す。</summary>
            public void Tint(Color deep, Color shade, Color ink)
            {
                foreach (var i in Deep) i.color = deep;
                foreach (var i in Darker) i.color = Color.Lerp(deep, ink, 0.45f);
                foreach (var i in Faint) i.color = shade;
                Title.SetColors(deep, shade);
                Score.SetColors(deep, shade);
                var soft = new Color(deep.r, deep.g, deep.b, 0.7f);
                foreach (var b in new[] { Reason, Label, Best, Stats, Stats2 }) b.SetColors(soft, Color.clear);
            }
        }
        CanvasGroup _result;
        Image _dim;
        Card _eatenCard, _fellCard, _poopCard, _card;
        Spring _cardDrop;
        float _resultT = -1f;
        float _cardY = -20f, _dimAlpha = 0.6f;
        bool _hiding;
        int _finalScore;
        Color _dimColor;

        float _time;
        const float PadW = 500f;

        /// <summary>ground = 始まったときの地面の色。タイトルはこの色の濃い版と白だけで作る（空の色になじむように）。</summary>
        public void Init(WorldPalette pal, Predator.Colors hunter, Color ground)
        {
            _ink = pal.eye;
            _paper = new Color(1f, 0.98f, 0.95f);
            _shade = ground;
            _deep = Color.Lerp(ground, _ink, 0.5f);
            _accent = pal.accent;
            _body = pal.body;
            _hunter = hunter;

            var canvasGo = new GameObject("HUD");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            _canvas = (RectTransform)canvasGo.transform;

            BuildPlay();
            BuildTitle();
            BuildResult();
        }

        // ---------------------------------------------------------------- 組み立て

        void BuildTitle()
        {
            _title = Group("Title");
            var t = _title.transform;
            // 長押しするほど遠くへ跳ぶので、名前も「ジャーンプ」と伸ばす
            // タイトルは白い文字に、空の色を濃くした厚み。色数をしぼって、空の色になじませる
            // 1文字ずつ別々に作って、落ちてきて着地する・UUUが順に跳ねる、を文字ごとに動かす
            const string word = "JUUUMP!";
            const float cell = 26f;
            var letters = new BlockText[word.Length];
            float total = cell * (word.Length - 1);
            for (int i = 0; i < word.Length; i++)
            {
                letters[i] = BlockText.Create(t, "Title_" + i, cell, _paper, _deep, new Vector2(0.5f, 0.85f), Vector2.zero, 0.5f).UseTall();
                letters[i].Set(word[i].ToString());
                total += letters[i].Rect.sizeDelta.x;
            }
            _titleLetters = new RectTransform[word.Length];
            _titleX = new float[word.Length];
            float x = -total * 0.5f;
            for (int i = 0; i < word.Length; i++)
            {
                var r = letters[i].Rect;
                float w = r.sizeDelta.x;
                _titleBaseY = -r.sizeDelta.y * 0.5f;
                r.pivot = new Vector2(0.5f, 0f); // 足もとを中心につぶれたり伸びたりする
                _titleX[i] = x + w * 0.5f;
                r.anchoredPosition = new Vector2(_titleX[i], _titleBaseY);
                _titleLetters[i] = r;
                x += w + cell;
            }

            // 始め方の見本：押すと沈む白い板と、溜まっていくゲージ。
            // 「HOLD」で沈んでゲージが溜まり、離すと「JUMP!」と跳ね上がる、をくり返して見せる。
            // （押せるボタンに見えると「START を押す」と思われ、短いクリックで跳んでしまうため、見本は絵として見せるだけ）
            _pad = new GameObject("HowTo", typeof(RectTransform)).GetComponent<RectTransform>();
            _pad.SetParent(t, false);
            _pad.anchorMin = _pad.anchorMax = new Vector2(0.5f, 0.15f);
            _pad.sizeDelta = new Vector2(PadW, 140f);
            Box(_pad, "Side", new Vector2(12f, -12f), new Vector2(PadW, 140f), _deep);
            _padFace = Box(_pad, "Face", Vector2.zero, new Vector2(PadW, 140f), _paper);
            _padLabel = MakeText(_padFace, "Label", "HOLD", 60, _deep, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            Box(_pad, "GaugeBack", new Vector2(0f, -118f), new Vector2(PadW, 22f), new Color(1f, 1f, 1f, 0.6f));
            _gaugeFill = Box(_pad, "GaugeFill", new Vector2(-PadW * 0.5f, -118f), new Vector2(0f, 22f), _deep);
            _gaugeFill.pivot = new Vector2(0f, 0.5f);
            _titleBest = MakeText(t, "Best", "", 40, _deep, new Vector2(0.5f, 0.045f), Vector2.zero, FontStyle.Bold);
        }

        void BuildPlay()
        {
            _play = Group("Play");
            var t = _play.transform;
            _score = BlockText.Create(t, "Score", 24f, _ink, _paper, new Vector2(0f, 1f), new Vector2(64f, -120f), 0f);
            _message = MakeText(t, "Message", "", 56, _ink, new Vector2(0.5f, 0.74f), Vector2.zero, FontStyle.Bold);
            // 点数の下に、このプレイで取ったコインの数（1枚取ってから出す）
            _coinRow = new GameObject("Coins", typeof(RectTransform)).GetComponent<RectTransform>();
            _coinRow.SetParent(t, false);
            _coinRow.anchorMin = _coinRow.anchorMax = new Vector2(0f, 1f);
            _coinRow.anchoredPosition = new Vector2(90f, -240f);
            int[] rim = { 3, 5, 5, 5, 3 };
            for (int r = 0; r < rim.Length; r++) Box(_coinRow, "Rim", new Vector2(0f, (2 - r) * 10f), new Vector2(rim[r] * 10f, 10f), Platform.CoinRim);
            int[] face = { 1, 3, 3, 3, 1 };
            for (int r = 1; r < 4; r++) Box(_coinRow, "Face", new Vector2(0f, (2 - r) * 10f), new Vector2(face[r] * 10f, 10f), Platform.CoinColor);
            _coinText = BlockText.Create(_coinRow, "Count", 12f, _ink, _paper, new Vector2(0.5f, 0.5f), new Vector2(42f, 0f), 0f);
            _coinRow.gameObject.SetActive(false);
            // 「ぴったり」などの表示。点数と同じブロック文字で、白い文字に、空の色を薄くした影。
            // 黒い太字だと画面の上で重たく見えるので、明るく透ける色にして、空に浮かぶように見せる
            _popup = new GameObject("Popup", typeof(RectTransform)).GetComponent<RectTransform>();
            _popup.SetParent(t, false);
            _popup.anchorMin = _popup.anchorMax = new Vector2(0.5f, 0.78f);
            _popupGroup = _popup.gameObject.AddComponent<CanvasGroup>();
            _popupGroup.alpha = 0f;
            _popupGroup.blocksRaycasts = false;
            var faint = new Color(_deep.r, _deep.g, _deep.b, 0.7f);
            _popMain = BlockText.Create(_popup, "Main", 15f, _paper, faint, new Vector2(0.5f, 0.5f), Vector2.zero, 0.5f);
            _popSub = BlockText.Create(_popup, "Sub", 9f, _paper, faint, new Vector2(0.5f, 0.5f), new Vector2(0f, -88f), 0.5f);
            _hint = MakeText(t, "Hint", "", 32, _ink, new Vector2(0.5f, 0f), new Vector2(0f, 48f), FontStyle.Normal);
            _hint.alignment = TextAnchor.LowerCenter;

            // 右上：はらぺこの近さ（3マス。近いほど、はらぺこの色で埋まる）
            _dangerLabel = MakeText(t, "DangerLabel", "DANGER", 30, _ink, new Vector2(1f, 1f), new Vector2(-168f, -78f), FontStyle.Bold);
            _danger = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var rt = new GameObject("Danger" + i, typeof(RectTransform)).GetComponent<RectTransform>();
                rt.SetParent(t, false);
                rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
                rt.sizeDelta = new Vector2(46f, 46f);
                rt.anchoredPosition = new Vector2(-226f + i * 58f, -126f);
                _danger[i] = rt.gameObject.AddComponent<Image>();
                _danger[i].raycastTarget = false;
            }
            SetScore(0);
            SetDanger(0);
            SetGameplayVisible(false);
        }

        void BuildResult()
        {
            _result = Group("Result");
            var t = _result.transform;
            _dim = new GameObject("Dim", typeof(RectTransform)).AddComponent<Image>();
            _dim.transform.SetParent(t, false);
            var drt = _dim.rectTransform;
            drt.anchorMin = Vector2.zero;
            drt.anchorMax = Vector2.one;
            drt.offsetMin = drt.offsetMax = Vector2.zero;
            _dim.raycastTarget = false;

            _eatenCard = BuildEatenCard(t);
            _fellCard = BuildFellCard(t);
            _poopCard = BuildPoopCard(t);
            _result.alpha = 0f;
            _result.gameObject.SetActive(false);
        }

        /// <summary>
        /// 結果のカード。3種類とも「白いカード＋その回の空の色を濃くした色」でそろえ、タイトル画面と同じ配色にする。
        /// どうして終わったかは、カードの上から顔を出す小さな絵（主人公・はらぺこ・うんち）と一言で伝える。
        /// </summary>
        Card BuildCard(Transform parent, string name, string reason, System.Action<Card> motif)
        {
            var c = new Card();
            c.Root = Slab(parent, name, new Vector2(0.5f, 0.5f), new Vector2(800f, 1060f), _paper, _deep, 22f);
            var r = c.Root;
            c.Face = r.Find("Face").GetComponent<Image>();
            c.Deep.Add(r.Find("Side").GetComponent<Image>());
            motif(c);
            c.Title = BlockText.Create(r, "Title", 15f, _deep, _shade, new Vector2(0.5f, 0.5f), new Vector2(0f, 395f), 0.5f);
            c.Title.Set("GAME OVER");
            c.Reason = BlockText.Create(r, "Reason", 8f, _deep, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), 0.5f);
            c.Reason.Set(reason);
            Box(r, "Line", new Vector2(0f, 235f), new Vector2(560f, 6f), _shade).GetComponent<Image>();
            c.Faint.Add(r.Find("Line").GetComponent<Image>());
            c.Label = BlockText.Create(r, "ScoreLabel", 7f, _deep, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0f, 175f), 0.5f);
            c.Label.Set("SCORE");
            c.Score = BlockText.Create(r, "Score", 34f, _deep, _shade, new Vector2(0.5f, 0.5f), new Vector2(0f, 55f), 0.5f);
            // うんちで続けた回だけ、点数の右に小さなうんちの印
            c.PoopMark = new GameObject("PoopMark", typeof(RectTransform)).GetComponent<RectTransform>();
            c.PoopMark.SetParent(r, false);
            c.PoopMark.anchorMin = c.PoopMark.anchorMax = new Vector2(0.5f, 0.5f);
            Box(c.PoopMark, "Tier1", new Vector2(0f, -24f), new Vector2(84f, 26f), Poop);
            Box(c.PoopMark, "Tier2", new Vector2(0f, 0f), new Vector2(62f, 24f), Poop);
            Box(c.PoopMark, "Tier3", new Vector2(4f, 22f), new Vector2(38f, 22f), Poop);
            Box(c.PoopMark, "EyeL", new Vector2(-13f, -2f), new Vector2(8f, 12f), _ink);
            Box(c.PoopMark, "EyeR", new Vector2(13f, -2f), new Vector2(8f, 12f), _ink);
            c.Best = BlockText.Create(r, "Best", 9f, _deep, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0f, -100f), 0.5f);
            c.NewBest = BlockText.Create(r, "NewBest", 10f, _accent, Color.Lerp(_accent, _ink, 0.35f), new Vector2(0.5f, 0.5f), new Vector2(0f, -100f), 0.5f).Rect;
            c.NewBest.GetComponent<BlockText>().Set("NEW RECORD!");
            c.NewBest.localRotation = Quaternion.Euler(0f, 0f, 3f);
            c.Stats = BlockText.Create(r, "Stats", 7f, _deep, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0f, -185f), 0.5f);
            c.Stats2 = BlockText.Create(r, "Stats2", 7f, _deep, Color.clear, new Vector2(0.5f, 0.5f), new Vector2(0f, -235f), 0.5f);
            c.Retry = Slab(r, "Retry", new Vector2(0.5f, 0.5f), new Vector2(460f, 120f), _deep, Color.Lerp(_deep, _ink, 0.45f), 10f);
            c.Retry.anchoredPosition = new Vector2(0f, -385f);
            c.Deep.Add(c.Retry.Find("Face").GetComponent<Image>());
            c.Darker.Add(c.Retry.Find("Side").GetComponent<Image>());
            BlockText.Create(c.Retry.Find("Face"), "Label", 11f, _paper, Color.clear, new Vector2(0.5f, 0.5f), Vector2.zero, 0.5f).Set("RETRY");
            c.Root.gameObject.SetActive(false);
            return c;
        }

        /// <summary>落ちたとき：主人公が、カードの右上の角から、ころんと傾いて顔を出す。</summary>
        Card BuildFellCard(Transform parent) => BuildCard(parent, "FellCard", "YOU FELL", c =>
        {
            var head = Box(c.Root, "Hero", new Vector2(250f, 560f), new Vector2(170f, 150f), _body);
            head.localRotation = Quaternion.Euler(0f, 0f, -14f);
            Box(head, "Cap", new Vector2(0f, 62f), new Vector2(170f, 44f), _accent);
            Box(head, "EyeL", new Vector2(-40f, -10f), new Vector2(20f, 34f), _ink);
            Box(head, "EyeR", new Vector2(40f, -10f), new Vector2(20f, 34f), _ink);
        });

        /// <summary>食べられたとき：はらぺこが、カードの後ろから目だけのぞかせる。</summary>
        Card BuildEatenCard(Transform parent) => BuildCard(parent, "EatenCard", "EATEN", c =>
        {
            var head = Box(c.Root, "Hunter", new Vector2(0f, 590f), new Vector2(380f, 160f), _hunter.body);
            head.SetAsFirstSibling(); // カードの後ろ
            foreach (var sx in new[] { -1f, 1f })
            {
                Box(head, "Eye", new Vector2(95f * sx, 10f), new Vector2(84f, 72f), _hunter.teeth);
                Box(head, "Pupil", new Vector2(95f * sx + 10f, 2f), new Vector2(32f, 40f), _hunter.pupil);
            }
        });

        /// <summary>うんちの姿で踏まれたとき：ぺしゃんこのうんちが、カードの上にのっている。</summary>
        Card BuildPoopCard(Transform parent) => BuildCard(parent, "PoopCard", "STOMPED", c =>
        {
            var dark = Color.Lerp(Poop, _ink, 0.4f);
            Box(c.Root, "PoopSide", new Vector2(8f, 548f), new Vector2(300f, 56f), dark);
            Box(c.Root, "Poop", new Vector2(0f, 556f), new Vector2(300f, 56f), Poop);
            Box(c.Root, "Poop2", new Vector2(10f, 596f), new Vector2(170f, 30f), Poop);
            Box(c.Root, "EyeL", new Vector2(-50f, 556f), new Vector2(18f, 22f), _ink);
            Box(c.Root, "EyeR", new Vector2(50f, 556f), new Vector2(18f, 22f), _ink);
        });

        /// <summary>
        /// タイトルの動き。① 文字が1つずつ上から落ちてきて、ぼよんとつぶれて着地する。
        /// ② そのあとは、まん中の「UUU」が少しずつずれて順に跳ねる（ためてつぶれる → 伸びて跳ぶ → つぶれて着地）。
        /// つぶれたぶん横に広げて、ゴムのような手ざわりにする。
        /// </summary>
        void AnimateTitle(float dt)
        {
            if (_titleLetters == null) return;
            _titleAnimT += dt;
            float T = _titleAnimT;
            for (int i = 0; i < _titleLetters.Length; i++)
            {
                float y = 0f, sy = 1f;
                float u = T - i * 0.08f;
                if (u < 0f) y = 1400f;
                else if (u < 0.3f) { float k = u / 0.3f; y = 1400f * (1f - k * k); sy = 1.15f; }
                else { float v = u - 0.3f; sy = 1f - 0.38f * Mathf.Exp(-7f * v) * Mathf.Cos(17f * v); }

                float loop = T - 1.7f;
                if (loop > 0f && i >= 1 && i <= 3)
                {
                    float c = Mathf.Repeat(loop, 2.6f) - (i - 1) * 0.13f;
                    if (c > 0f && c < 0.12f) sy *= 1f - 0.22f * Mathf.Sin(Mathf.PI * c / 0.12f);
                    else if (c >= 0.12f && c < 0.52f)
                    {
                        float p = (c - 0.12f) / 0.4f;
                        y += 380f * p * (1f - p);
                        sy *= 1f + 0.14f * Mathf.Abs(1f - 2f * p);
                    }
                    else if (c >= 0.52f) { float v = c - 0.52f; sy *= 1f - 0.3f * Mathf.Exp(-9f * v) * Mathf.Cos(20f * v); }
                }
                sy = Mathf.Clamp(sy, 0.6f, 1.3f);
                float sx = 1f + (1f - sy) * 0.7f;
                _titleLetters[i].anchoredPosition = new Vector2(_titleX[i], _titleBaseY + y);
                _titleLetters[i].localScale = new Vector3(sx, sy, 1f);
            }
        }

        // ---------------------------------------------------------------- 外から呼ぶ

        public void ShowTitle(int best, int coins)
        {
            _title.gameObject.SetActive(true);
            _titleAlpha = 1f;
            _titleAnimT = 0f;
            _title.alpha = 1f;
            _titleBest.text = (best > 0 ? $"BEST  {best}" : "") + (coins > 0 ? $"      COIN  {coins}" : "");
        }

        /// <summary>タイトルを消して、遊ぶ画面の表示を出す。</summary>
        public void HideTitle(bool instant = false)
        {
            _titleAlpha = 0f;
            if (instant) { _title.alpha = 0f; _title.gameObject.SetActive(false); }
            SetGameplayVisible(true);
        }

        public void SetGameplayVisible(bool visible)
        {
            _score.gameObject.SetActive(visible);
            _coinRow.gameObject.SetActive(visible && _coinCount > 0);
            _dangerLabel.gameObject.SetActive(visible);
            foreach (var d in _danger) d.gameObject.SetActive(visible);
        }

        public void SetScore(int score) => _score.Set(score.ToString());

        RectTransform _coinRow;
        BlockText _coinText;
        int _coinCount;
        float _coinPop;

        /// <summary>このプレイで取ったコインの数。増えたら、ぽんと弾む。</summary>
        public void SetCoins(int n)
        {
            if (n > _coinCount) _coinPop = 1f;
            _coinCount = n;
            _coinText.Set(n.ToString());
            _coinRow.gameObject.SetActive(n > 0 && _score.gameObject.activeSelf);
        }
        public void SetMessage(string text) => _message.text = text;
        public void SetHint(string text) => _hint.text = text;

        /// <summary>はらぺこの近さ（0〜3）。3 = すぐ後ろ。</summary>
        public void SetDanger(int level) => _dangerLevel = Mathf.Clamp(level, 0, 3);

        /// <summary>main = 大きい文字、sub = その下の小さい文字（連続数や点数）。</summary>
        /// <summary>結果画面の RETRY ボタンの上を押したか。</summary>
        public bool RetryContains(Vector2 screen) =>
            _card != null && _card.Root.gameObject.activeInHierarchy &&
            RectTransformUtility.RectangleContainsScreenPoint(_card.Retry, screen, null);

        public void Popup(string main, string sub = "")
        {
            _popMain.Set(main);
            _popSub.Set(sub);
            _popupT = 0f;
        }

        /// <summary>
        /// 結果画面を出す。poopChance = 下にうんちを見せておく（隠し要素）。
        /// そのときはカードを小さめにして上へ寄せ、暗幕も薄くする。
        /// </summary>
        public void ShowResult(End end, int score, int best, bool newBest, string stats, bool poopChance, Color ground, bool poopRun)
        {
            SetGameplayVisible(false);
            _message.text = "";
            _result.gameObject.SetActive(true);
            _hiding = false;
            _card = end == End.Eaten ? _eatenCard : end == End.Stomped ? _poopCard : _fellCard;
            foreach (var cc in new[] { _eatenCard, _fellCard, _poopCard })
                cc.Root.gameObject.SetActive(cc == _card);
            // 終わったときの空の色に合わせて、カードと暗幕の色を決める
            var deep = Color.Lerp(ground, _ink, 0.5f);
            _card.Tint(deep, ground, _ink);
            _card.Face.color = _paper;
            _dimColor = Color.Lerp(ground, _ink, end == End.Eaten ? 0.45f : 0.3f);
            _dimAlpha = poopChance ? 0.3f : 0.6f;
            // うんちで続けた回の結果は「裏の顔」：チョコ色のカードにキャラメル色の文字、まわりも暗くして別のゲームのように見せる
            if (poopRun)
            {
                _card.Tint(PoopCaramel, PoopCocoa, new Color(0.08f, 0.05f, 0.03f));
                _card.Face.color = PoopChoc;
                _dimColor = new Color(0.1f, 0.06f, 0.035f);
                _dimAlpha = 0.82f;
            }
            _cardY = poopChance ? 230f : -20f;
            _card.Root.localScale = Vector3.one * (poopChance ? 0.74f : 1f);
            _finalScore = score;
            _card.Score.Set("0");
            _card.PoopMark.gameObject.SetActive(poopRun);
            _card.NewBest.gameObject.SetActive(newBest);
            _card.Best.gameObject.SetActive(!newBest);
            _card.Best.Set($"BEST {best}");
            var lines = stats.Split('\n');
            _card.Stats.Set(lines[0]);
            _card.Stats2.Set(lines.Length > 1 ? lines[1] : "");
            _resultT = 0f;
            _cardDrop.Value = -1600f; // 下から勢いよく上がってきて、少し行き過ぎて止まる
            _cardDrop.Velocity = 0f;
        }

        /// <summary>結果画面を引っ込めて、遊ぶ画面に戻す（うんちを触ったとき）。</summary>
        public void HideResult()
        {
            _hiding = true;
            SetGameplayVisible(true);
        }

        // ---------------------------------------------------------------- 毎フレーム

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _time += dt;
            if (_coinRow != null && _coinPop > 0f)
            {
                _coinPop = Mathf.Max(0f, _coinPop - dt * 4f);
                _coinRow.localScale = Vector3.one * (1f + 0.35f * _coinPop * _coinPop);
            }

            // ① タイトル：消えるときはふわっと。スタートボタンは、主人公が息をするように少し伸び縮み
            if (_title != null && _title.gameObject.activeSelf)
            {
                _title.alpha = Mathf.MoveTowards(_title.alpha, _titleAlpha, dt * 4f);
                AnimateTitle(dt);
                if (_title.alpha <= 0f) _title.gameObject.SetActive(false);
                // 2.2秒でくり返す：0〜1.3秒は押して溜める、そのあと離してジャンプ
                float c = Mathf.Repeat(_time, 2.2f);
                bool holding = c < 1.3f;
                float charge = holding ? c / 1.3f : 1f - Mathf.Clamp01((c - 1.3f) / 0.25f);
                _gaugeFill.sizeDelta = new Vector2(PadW * charge, 22f);
                _padFace.anchoredPosition = holding ? new Vector2(10f, -10f) : Vector2.zero; // 押されて沈む
                _padLabel.text = holding ? "HOLD" : "JUMP!";
                float bounce = holding ? 1f - 0.04f * charge : 1f + 0.12f * Mathf.Exp(-(c - 1.3f) * 9f);
                _padFace.localScale = new Vector3(2f - bounce, bounce, 1f);
            }

            // ② 「ぴったり」などの表示：ぽんと大きく出て、上に浮かびながら消える
            if (_popup != null && _popupT < 1f)
            {
                _popupT += Time.deltaTime / 1.0f;
                float pop = 1f + 0.25f * Mathf.Exp(-_popupT * 12f);
                _popup.localScale = Vector3.one * pop;
                _popup.anchoredPosition = new Vector2(0f, 50f * (1f - Mathf.Exp(-_popupT * 4f)));
                // ふわっと出て、しばらく浮かんでから、すっと消える
                _popupGroup.alpha = Mathf.Clamp01(_popupT / 0.06f) * (1f - Mathf.Clamp01((_popupT - 0.6f) / 0.4f));
            }

            // はらぺこの近さ：近いマスほど、はらぺこの色。すぐ後ろまで来たら点滅して知らせる
            if (_danger != null)
            {
                bool alarm = _dangerLevel >= 3 && Mathf.Repeat(_time * 4f, 1f) < 0.5f;
                for (int i = 0; i < _danger.Length; i++)
                    _danger[i].color = i < _dangerLevel ? (alarm ? _accent : _hunter.body) : new Color(_paper.r, _paper.g, _paper.b, 0.65f);
            }

            // ③ 結果画面：暗幕 → カードが上がってくる → 点数が数え上がる
            if (_resultT >= 0f && _card != null && _hiding)
            {
                // 引っ込むとき：カードが下へ落ちながら消える
                _result.alpha = Mathf.MoveTowards(_result.alpha, 0f, dt * 4f);
                _card.Root.anchoredPosition += Vector2.down * (2600f * dt);
                if (_result.alpha <= 0f) { _result.gameObject.SetActive(false); _resultT = -1f; _hiding = false; }
            }
            else if (_resultT >= 0f && _card != null)
            {
                _resultT += dt;
                var dc = _dimColor;
                dc.a = Mathf.Clamp01(_resultT / 0.3f) * _dimAlpha;
                _dim.color = dc;
                _result.alpha = Mathf.Clamp01(_resultT / 0.15f);
                _cardDrop.Step(0f, 160f, 15f, dt);
                _card.Root.anchoredPosition = new Vector2(0f, _cardDrop.Value + _cardY);
                float k = Mathf.Clamp01((_resultT - 0.35f) / 0.6f);
                _card.Score.Set(Mathf.RoundToInt(_finalScore * (1f - (1f - k) * (1f - k))).ToString());
                _card.PoopMark.anchoredPosition = new Vector2(_card.Score.Rect.sizeDelta.x * 0.5f + 70f, 45f);
                _card.Retry.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(_time * 5f));
                _card.NewBest.localScale = Vector3.one * (1f + 0.06f * Mathf.Abs(Mathf.Sin(_time * 3f)));
            }
        }

        // ---------------------------------------------------------------- 部品

        CanvasGroup Group(string name)
        {
            var rt = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rt.SetParent(_canvas, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var g = rt.gameObject.AddComponent<CanvasGroup>();
            g.blocksRaycasts = false;
            g.interactable = false;
            return g;
        }

        /// <summary>中心からの位置で四角い板を置く。</summary>
        RectTransform Box(Transform parent, string name, Vector2 pos, Vector2 size, Color color)
        {
            var img = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(parent, false);
            img.raycastTarget = false;
            img.color = color;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            return rt;
        }

        /// <summary>厚みのある板（右下に色違いの板をずらして重ねる）。返すのは全体の入れ物。</summary>
        RectTransform Slab(Transform parent, string name, Vector2 anchor, Vector2 size, Color face, Color side, float depth)
        {
            var root = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);
            root.anchorMin = root.anchorMax = anchor;
            root.sizeDelta = size;
            Box(root, "Side", new Vector2(depth, -depth), size, side);
            Box(root, "Face", Vector2.zero, size, face);
            return root;
        }

        Text MakeText(Transform parent, string name, string text, int size, Color color, Vector2 anchor, Vector2 offset, FontStyle style)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.text = text;
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = color;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = offset;
            rt.sizeDelta = new Vector2(900f, 200f);
            return t;
        }
    }
}
