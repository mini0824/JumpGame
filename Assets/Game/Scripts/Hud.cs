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

        Color _ink, _paper, _shade, _deep, _accent, _body;
        Predator.Colors _hunter;
        RectTransform _canvas;

        // ① タイトル
        CanvasGroup _title;
        RectTransform _pad, _padFace, _gaugeFill;
        Text _padLabel;
        Text _titleBest;
        float _titleAlpha = 1f;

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
            public RectTransform Root, Retry, NewBest;
            public Text Best, Stats;
            public BlockText Score;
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
            BlockText.Create(t, "Title", 26f, _paper, _deep, new Vector2(0.5f, 0.85f), Vector2.zero, 0.5f).UseTall().Set("JUUUMP!");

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

        /// <summary>食べられたとき：はらぺこの口の中から結果を見る。上あごに目と歯、下あごに歯。</summary>
        Card BuildEatenCard(Transform parent)
        {
            var c = new Card();
            var size = new Vector2(860f, 1120f);
            var dark = Color.Lerp(_hunter.body, Color.black, 0.35f);
            c.Root = Slab(parent, "EatenCard", new Vector2(0.5f, 0.5f), size, _hunter.mouth, dark, 22f);
            var r = c.Root;
            Box(r, "Tongue", new Vector2(0f, -250f), new Vector2(520f, 70f), _hunter.tongue);
            Box(r, "UpperJaw", new Vector2(0f, 430f), new Vector2(860f, 260f), _hunter.body);
            Box(r, "LowerJaw", new Vector2(0f, -440f), new Vector2(860f, 240f), _hunter.body);
            for (int i = 0; i < 6; i++)
            {
                float x = -325f + i * 130f;
                Box(r, "ToothUp", new Vector2(x, 265f), new Vector2(76f, 70f), _hunter.teeth);
                Box(r, "ToothLow", new Vector2(x, -285f), new Vector2(76f, 60f), _hunter.teeth);
            }
            foreach (var sx in new[] { -1f, 1f })
            {
                Box(r, "Eye", new Vector2(220f * sx, 575f), new Vector2(140f, 120f), _hunter.teeth);
                Box(r, "Pupil", new Vector2(220f * sx, 565f), new Vector2(52f, 64f), _hunter.pupil);
            }
            MakeText(r, "Title", "GAME OVER", 84, _paper, new Vector2(0.5f, 0.5f), new Vector2(0f, 445f), FontStyle.Bold);
            MakeText(r, "Why", "you were eaten...", 40, new Color(1f, 1f, 1f, 0.75f), new Vector2(0.5f, 0.5f), new Vector2(0f, 362f), FontStyle.Bold);
            FillCommon(c, _paper, _paper, _ink, _hunter.mouth);
            c.Retry = Slab(r, "Retry", new Vector2(0.5f, 0.5f), new Vector2(520f, 130f), _hunter.teeth, dark, 12f);
            c.Retry.anchoredPosition = new Vector2(0f, -450f);
            MakeText(c.Retry, "Label", "RETRY", 64, _hunter.body, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            c.Root.gameObject.SetActive(false);
            return c;
        }

        /// <summary>落ちたとき：主人公の顔。黄色い体・ピンクの帽子・点数の両脇に目・下に足。</summary>
        Card BuildFellCard(Transform parent)
        {
            var c = new Card();
            var size = new Vector2(860f, 1120f);
            c.Root = Slab(parent, "FellCard", new Vector2(0.5f, 0.5f), size, _body, _ink, 22f);
            var r = c.Root;
            // 足は体の後ろから少しだけ見せる
            var feetL = Box(r, "FootL", new Vector2(-210f, -590f), new Vector2(220f, 70f), _accent);
            var feetR = Box(r, "FootR", new Vector2(210f, -590f), new Vector2(220f, 70f), _accent);
            feetL.SetAsFirstSibling();
            feetR.SetAsFirstSibling();
            Box(r, "Cap", new Vector2(0f, 430f), new Vector2(860f, 260f), _accent);
            Box(r, "CapRim", new Vector2(0f, 290f), new Vector2(860f, 20f), Color.Lerp(_accent, _ink, 0.25f));
            foreach (var sx in new[] { -1f, 1f })
                Box(r, "Eye", new Vector2(320f * sx, 80f), new Vector2(48f, 86f), _ink);
            MakeText(r, "Title", "GAME OVER", 84, _paper, new Vector2(0.5f, 0.5f), new Vector2(0f, 445f), FontStyle.Bold);
            MakeText(r, "Why", "you fell...", 40, new Color(1f, 1f, 1f, 0.85f), new Vector2(0.5f, 0.5f), new Vector2(0f, 362f), FontStyle.Bold);
            FillCommon(c, _ink, _ink, _accent, _body);
            c.Retry = Slab(r, "Retry", new Vector2(0.5f, 0.5f), new Vector2(520f, 130f), _ink, _accent, 12f);
            c.Retry.anchoredPosition = new Vector2(0f, -430f);
            MakeText(c.Retry, "Label", "RETRY", 64, _paper, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            c.Root.gameObject.SetActive(false);
            return c;
        }

        /// <summary>うんちの姿で踏まれたとき：うんちの形（下ほど広い3段重ね＋てっぺんのくるん）。</summary>
        Card BuildPoopCard(Transform parent)
        {
            var c = new Card();
            var dark = Color.Lerp(Poop, _ink, 0.45f);
            c.Root = new GameObject("PoopCard", typeof(RectTransform)).GetComponent<RectTransform>();
            c.Root.SetParent(parent, false);
            c.Root.anchorMin = c.Root.anchorMax = new Vector2(0.5f, 0.5f);
            c.Root.sizeDelta = new Vector2(860f, 1120f);
            var r = c.Root;
            Slab(r, "Tier1", new Vector2(0.5f, 0.5f), new Vector2(860f, 470f), Poop, dark, 22f).anchoredPosition = new Vector2(0f, -325f);
            Slab(r, "Tier2", new Vector2(0.5f, 0.5f), new Vector2(720f, 380f), Poop, dark, 18f).anchoredPosition = new Vector2(0f, 90f);
            Slab(r, "Tier3", new Vector2(0.5f, 0.5f), new Vector2(580f, 290f), Poop, dark, 16f).anchoredPosition = new Vector2(0f, 420f);
            Slab(r, "Tip", new Vector2(0.5f, 0.5f), new Vector2(190f, 80f), Poop, dark, 12f).anchoredPosition = new Vector2(50f, 605f);
            foreach (var sx in new[] { -1f, 1f })
                Box(r, "Eye", new Vector2(280f * sx, 80f), new Vector2(44f, 80f), _ink);
            MakeText(r, "Title", "GAME OVER", 76, _paper, new Vector2(0.5f, 0.5f), new Vector2(0f, 450f), FontStyle.Bold);
            MakeText(r, "Why", "you got stepped on...", 38, new Color(1f, 1f, 1f, 0.8f), new Vector2(0.5f, 0.5f), new Vector2(0f, 368f), FontStyle.Bold);
            FillCommon(c, _paper, _paper, dark, Poop);
            c.Retry = Slab(r, "Retry", new Vector2(0.5f, 0.5f), new Vector2(520f, 130f), _paper, dark, 12f);
            c.Retry.anchoredPosition = new Vector2(0f, -430f);
            MakeText(c.Retry, "Label", "RETRY", 64, Poop, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            c.Root.gameObject.SetActive(false);
            return c;
        }

        /// <summary>どのカードにも入る中身：SCORE・点数・記録・内訳。</summary>
        void FillCommon(Card c, Color text, Color digits, Color digitShadow, Color behind)
        {
            var r = c.Root;
            var label = text;
            label.a = 0.65f;
            MakeText(r, "ScoreLabel", "SCORE", 40, label, new Vector2(0.5f, 0.5f), new Vector2(0f, 190f), FontStyle.Bold);
            c.Score = BlockText.Create(r, "Score", 34f, digits, digitShadow, new Vector2(0.5f, 0.5f), new Vector2(0f, 80f), 0.5f);
            c.NewBest = Slab(r, "NewBest", new Vector2(0.5f, 0.5f), new Vector2(440f, 84f), _ink, _accent, 8f);
            c.NewBest.anchoredPosition = new Vector2(0f, -62f);
            c.NewBest.localRotation = Quaternion.Euler(0f, 0f, 4f);
            MakeText(c.NewBest, "Label", "NEW RECORD!", 46, _body, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            c.Best = MakeText(r, "Best", "", 44, text, new Vector2(0.5f, 0.5f), new Vector2(0f, -62f), FontStyle.Bold);
            c.Stats = MakeText(r, "Stats", "", 38, text, new Vector2(0.5f, 0.5f), new Vector2(0f, -160f), FontStyle.Bold);
            c.Stats.lineSpacing = 1.2f;
        }

        // ---------------------------------------------------------------- 外から呼ぶ

        public void ShowTitle(int best)
        {
            _title.gameObject.SetActive(true);
            _titleAlpha = 1f;
            _title.alpha = 1f;
            _titleBest.text = best > 0 ? $"BEST  {best}" : "";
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
            _dangerLabel.gameObject.SetActive(visible);
            foreach (var d in _danger) d.gameObject.SetActive(visible);
        }

        public void SetScore(int score) => _score.Set(score.ToString());
        public void SetMessage(string text) => _message.text = text;
        public void SetHint(string text) => _hint.text = text;

        /// <summary>はらぺこの近さ（0〜3）。3 = すぐ後ろ。</summary>
        public void SetDanger(int level) => _dangerLevel = Mathf.Clamp(level, 0, 3);

        /// <summary>main = 大きい文字、sub = その下の小さい文字（連続数や点数）。</summary>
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
        public void ShowResult(End end, int score, int best, bool newBest, string stats, bool poopChance = false)
        {
            SetGameplayVisible(false);
            _message.text = "";
            _result.gameObject.SetActive(true);
            _hiding = false;
            _card = end == End.Eaten ? _eatenCard : end == End.Stomped ? _poopCard : _fellCard;
            foreach (var cc in new[] { _eatenCard, _fellCard, _poopCard })
                cc.Root.gameObject.SetActive(cc == _card);
            _dimColor = end == End.Eaten ? Color.Lerp(_hunter.body, Color.black, 0.2f) : Color.Lerp(_shade, _ink, 0.3f);
            _dimAlpha = poopChance ? 0.3f : 0.6f;
            _cardY = poopChance ? 230f : -20f;
            _card.Root.localScale = Vector3.one * (poopChance ? 0.74f : 1f);
            _finalScore = score;
            _card.Score.Set("0");
            _card.NewBest.gameObject.SetActive(newBest);
            _card.Best.gameObject.SetActive(!newBest);
            _card.Best.text = $"BEST  {best}";
            _card.Stats.text = stats;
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

            // ① タイトル：消えるときはふわっと。スタートボタンは、主人公が息をするように少し伸び縮み
            if (_title != null && _title.gameObject.activeSelf)
            {
                _title.alpha = Mathf.MoveTowards(_title.alpha, _titleAlpha, dt * 4f);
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
