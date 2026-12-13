using UnityEngine;
using UnityEngine.UI;

namespace JumpGame
{
    /// <summary>
    /// 画面表示。3つの画面を切り替える：
    ///  ① タイトル（ゲーム名・始め方・最高記録）
    ///  ② 遊んでいる間（点数・復活できる回数・捕食者の近さ）
    ///  ③ 結果（何で終わったか・点数・最高記録・記録の内訳・もう一度）
    /// 世界がブロックでできているので、UI も角ばった板と「ブロック文字」でそろえ、
    /// 影は色を変えた板をずらして重ねる（ぼかし影や丸い角は使わない）。
    /// </summary>
    public class Hud : MonoBehaviour
    {
        Color _ink, _paper, _shade, _accent, _body;
        RectTransform _canvas;

        // ① タイトル
        CanvasGroup _title;
        RectTransform _startButton;
        Text _titleBest;
        float _titleAlpha = 1f;

        // ② 遊んでいる間
        CanvasGroup _play;
        BlockText _score;
        Text _message, _popup, _hint, _reviveCount, _dangerLabel;
        CanvasGroup _reviveIcon;
        Image[] _danger;
        int _dangerLevel;
        float _popupT = 1f;

        // ③ 結果
        CanvasGroup _result;
        Image _dim;
        RectTransform _card, _retry, _newBest;
        Text _cause, _best, _stats;
        BlockText _resultScore;
        Spring _cardDrop;
        float _resultT = -1f;
        int _finalScore;

        float _time;

        static readonly Color Brown = new Color(0.56f, 0.36f, 0.22f);

        public void Init(WorldPalette pal)
        {
            _ink = pal.eye;
            _paper = new Color(1f, 0.98f, 0.95f);
            _shade = pal.ground;
            _accent = pal.accent;
            _body = pal.body;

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
            BlockText.Create(t, "TitleA", 38f, _accent, _ink, new Vector2(0.5f, 0.895f), Vector2.zero, 0.5f).Set("HOLD");
            MakeText(t, "Amp", "&", 84, _ink, new Vector2(0.5f, 0.83f), Vector2.zero, FontStyle.Bold);
            BlockText.Create(t, "TitleB", 38f, _body, _ink, new Vector2(0.5f, 0.765f), Vector2.zero, 0.5f).Set("HOP!");
            MakeText(t, "Tag", "hold to charge  /  let go to jump\nsomething hungry is right behind you...", 38, _ink, new Vector2(0.5f, 0.69f), Vector2.zero, FontStyle.Normal);

            _startButton = Slab(t, "Start", new Vector2(0.5f, 0.13f), new Vector2(640f, 132f), _ink, _accent, 14f);
            MakeText(_startButton, "Label", "PRESS & HOLD", 56, _paper, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            _titleBest = MakeText(t, "Best", "", 42, _ink, new Vector2(0.5f, 0.07f), Vector2.zero, FontStyle.Bold);
        }

        void BuildPlay()
        {
            _play = Group("Play");
            var t = _play.transform;
            _score = BlockText.Create(t, "Score", 24f, _ink, _paper, new Vector2(0f, 1f), new Vector2(64f, -120f), 0f);
            _message = MakeText(t, "Message", "", 60, _ink, new Vector2(0.5f, 0.74f), Vector2.zero, FontStyle.Bold);
            _popup = MakeText(t, "Popup", "", 72, _ink, new Vector2(0.5f, 0.8f), Vector2.zero, FontStyle.Bold);
            _hint = MakeText(t, "Hint", "", 32, _ink, new Vector2(0.5f, 0f), new Vector2(0f, 48f), FontStyle.Normal);
            _hint.alignment = TextAnchor.LowerCenter;

            // 右上：うんちで復活できる回数
            var icon = new GameObject("Revive", typeof(RectTransform)).GetComponent<RectTransform>();
            icon.SetParent(t, false);
            icon.anchorMin = icon.anchorMax = new Vector2(1f, 1f);
            icon.anchoredPosition = new Vector2(-190f, -96f);
            _reviveIcon = icon.gameObject.AddComponent<CanvasGroup>();
            Box(icon, "T1", new Vector2(0f, -24f), new Vector2(84f, 28f), Brown);
            Box(icon, "T2", new Vector2(0f, 2f), new Vector2(62f, 26f), Color.Lerp(Brown, Color.white, 0.18f));
            Box(icon, "T3", new Vector2(2f, 24f), new Vector2(40f, 22f), Brown);
            Box(icon, "EyeL", new Vector2(-12f, 2f), new Vector2(8f, 12f), _ink);
            Box(icon, "EyeR", new Vector2(12f, 2f), new Vector2(8f, 12f), _ink);
            _reviveCount = MakeText(icon, "Count", "x1", 52, _ink, new Vector2(0.5f, 0.5f), new Vector2(92f, -4f), FontStyle.Bold);

            // 右上の下：捕食者の近さ（3マス。近いほど埋まる）
            _dangerLabel = MakeText(t, "DangerLabel", "CHOMP", 30, _ink, new Vector2(1f, 1f), new Vector2(-168f, -178f), FontStyle.Bold);
            _danger = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var rt = new GameObject("Danger" + i, typeof(RectTransform)).GetComponent<RectTransform>();
                rt.SetParent(t, false);
                rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
                rt.sizeDelta = new Vector2(46f, 46f);
                rt.anchoredPosition = new Vector2(-226f + i * 58f, -226f);
                _danger[i] = rt.gameObject.AddComponent<Image>();
                _danger[i].raycastTarget = false;
            }
            SetScore(0);
            SetRevives(1);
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

            _card = Slab(t, "Card", new Vector2(0.5f, 0.53f), new Vector2(860f, 1040f), _paper, _shade, 22f);
            var band = Box(_card, "Band", new Vector2(0f, 430f), new Vector2(860f, 180f), _accent);
            _cause = MakeText(band, "Cause", "", 76, _paper, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            MakeText(_card, "ScoreLabel", "SCORE", 40, Color.Lerp(_ink, _paper, 0.4f), new Vector2(0.5f, 0.5f), new Vector2(0f, 262f), FontStyle.Bold);
            _resultScore = BlockText.Create(_card, "Score", 34f, _body, _ink, new Vector2(0.5f, 0.5f), new Vector2(0f, 120f), 0.5f);

            _newBest = Slab(_card, "NewBest", new Vector2(0.5f, 0.5f), new Vector2(400f, 84f), _ink, _accent, 8f);
            _newBest.anchoredPosition = new Vector2(0f, -36f);
            _newBest.localRotation = Quaternion.Euler(0f, 0f, 4f);
            MakeText(_newBest, "Label", "NEW BEST!", 48, _body, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);
            _best = MakeText(_card, "Best", "", 44, _ink, new Vector2(0.5f, 0.5f), new Vector2(0f, -36f), FontStyle.Bold);

            _stats = MakeText(_card, "Stats", "", 38, _ink, new Vector2(0.5f, 0.5f), new Vector2(0f, -190f), FontStyle.Normal);
            _stats.lineSpacing = 1.25f;

            _retry = Slab(_card, "Retry", new Vector2(0.5f, 0.5f), new Vector2(600f, 124f), _ink, _accent, 12f);
            _retry.anchoredPosition = new Vector2(0f, -400f);
            MakeText(_retry, "Label", "TAP TO RETRY", 54, _paper, new Vector2(0.5f, 0.5f), Vector2.zero, FontStyle.Bold);

            _result.alpha = 0f;
            _result.gameObject.SetActive(false);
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
            _reviveIcon.gameObject.SetActive(visible);
            _dangerLabel.gameObject.SetActive(visible);
            foreach (var d in _danger) d.gameObject.SetActive(visible);
        }

        public void SetScore(int score) => _score.Set(score.ToString());
        public void SetMessage(string text) => _message.text = text;
        public void SetHint(string text) => _hint.text = text;

        public void SetRevives(int count)
        {
            _reviveCount.text = "x" + count;
            _reviveIcon.alpha = count > 0 ? 1f : 0.3f;
        }

        /// <summary>捕食者の近さ（0〜3）。3 = すぐ後ろ。</summary>
        public void SetDanger(int level) => _dangerLevel = Mathf.Clamp(level, 0, 3);

        public void Popup(string text)
        {
            _popup.text = text;
            _popupT = 0f;
        }

        /// <summary>結果画面を出す。cause は終わった理由（画面上の帯に出す）。</summary>
        public void ShowResult(string cause, int score, int best, bool newBest, string stats)
        {
            SetGameplayVisible(false);
            _message.text = "";
            _result.gameObject.SetActive(true);
            _cause.text = cause;
            _finalScore = score;
            _resultScore.Set("0");
            _newBest.gameObject.SetActive(newBest);
            _best.gameObject.SetActive(!newBest);
            _best.text = $"BEST  {best}";
            _stats.text = stats;
            _resultT = 0f;
            _cardDrop.Value = -1500f; // 下から勢いよく上がってきて、少し行き過ぎて止まる
            _cardDrop.Velocity = 0f;
        }

        // ---------------------------------------------------------------- 毎フレーム

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _time += dt;

            // ① タイトル：消えるときはふわっと
            if (_title != null && _title.gameObject.activeSelf)
            {
                _title.alpha = Mathf.MoveTowards(_title.alpha, _titleAlpha, dt * 4f);
                if (_title.alpha <= 0f) _title.gameObject.SetActive(false);
                _startButton.localScale = Vector3.one * (1f + 0.035f * Mathf.Sin(_time * 5f));
            }

            // ② 「ぴったり」などの表示：ぽんと大きく出て、上に浮かびながら消える
            if (_popup != null && _popupT < 1f)
            {
                _popupT += Time.deltaTime / 0.9f;
                float pop = 1f + 0.35f * Mathf.Exp(-_popupT * 14f);
                _popup.rectTransform.localScale = Vector3.one * pop;
                _popup.rectTransform.anchoredPosition = new Vector2(0f, _popupT * 60f);
                var c = _ink;
                c.a = 1f - Mathf.Clamp01((_popupT - 0.55f) / 0.45f);
                _popup.color = c;
            }

            // 捕食者の近さ：近いマスほど濃い色。すぐ後ろまで来たら点滅して知らせる
            if (_danger != null)
            {
                bool alarm = _dangerLevel >= 3 && Mathf.Repeat(_time * 4f, 1f) < 0.5f;
                for (int i = 0; i < _danger.Length; i++)
                    _danger[i].color = i < _dangerLevel ? (alarm ? _paper : _accent) : new Color(_paper.r, _paper.g, _paper.b, 0.65f);
            }

            // ③ 結果画面：暗幕 → カードが上がってくる → 点数が数え上がる
            if (_resultT >= 0f)
            {
                _resultT += dt;
                var dc = Color.Lerp(_shade, _ink, 0.3f);
                dc.a = Mathf.Clamp01(_resultT / 0.3f) * 0.55f;
                _dim.color = dc;
                _result.alpha = Mathf.Clamp01(_resultT / 0.15f);
                _cardDrop.Step(0f, 160f, 15f, dt);
                _card.anchoredPosition = new Vector2(0f, _cardDrop.Value);
                float k = Mathf.Clamp01((_resultT - 0.35f) / 0.6f);
                _resultScore.Set(Mathf.RoundToInt(_finalScore * (1f - (1f - k) * (1f - k))).ToString());
                _retry.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(_time * 5f));
                _newBest.localScale = Vector3.one * (1f + 0.06f * Mathf.Abs(Mathf.Sin(_time * 3f)));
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

        /// <summary>厚みのある板（右下に色違いの板をずらして重ねる）。返すのは上の板。</summary>
        RectTransform Slab(Transform parent, string name, Vector2 anchor, Vector2 size, Color face, Color side, float depth)
        {
            var root = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            root.SetParent(parent, false);
            root.anchorMin = root.anchorMax = anchor;
            root.sizeDelta = size;
            var under = Box(root, "Side", new Vector2(depth, -depth), size, side);
            under.anchorMin = under.anchorMax = new Vector2(0.5f, 0.5f);
            var faceImg = Box(root, "Face", Vector2.zero, size, face);
            faceImg.anchorMin = faceImg.anchorMax = new Vector2(0.5f, 0.5f);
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
