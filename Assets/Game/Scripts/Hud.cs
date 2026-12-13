using UnityEngine;
using UnityEngine.UI;

namespace JumpGame
{
    /// <summary>
    /// 試作用の最小限の画面表示（スコア・案内・「ぴったり」の表示）。
    /// 文字のデザインは仮。本番のUIはM5で作り直す。
    /// </summary>
    public class Hud : MonoBehaviour
    {
        Text _score, _message, _popup, _hint;
        float _popupT = 1f;
        Color _ink;

        public void Init(Color ink)
        {
            _ink = ink;
            var canvasGo = new GameObject("HUD");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f); // まずはPC向けの横長。スマホの縦長はあとで対応
            scaler.matchWidthOrHeight = 0.5f;

            _score = MakeText(canvasGo.transform, "Score", 150, TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(64f, -56f), FontStyle.Bold);
            _message = MakeText(canvasGo.transform, "Message", 64, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.72f), Vector2.zero, FontStyle.Bold);
            _popup = MakeText(canvasGo.transform, "Popup", 72, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.8f), Vector2.zero, FontStyle.Bold);
            _hint = MakeText(canvasGo.transform, "Hint", 34, TextAnchor.LowerCenter, new Vector2(0.5f, 0f), new Vector2(0f, 48f), FontStyle.Normal);
            SetScore(0);
            _popup.text = "";
        }

        Text MakeText(Transform parent, string name, int size, TextAnchor anchor, Vector2 anchorPos, Vector2 offset, FontStyle style)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = size;
            t.fontStyle = style;
            t.alignment = anchor;
            t.color = _ink;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = anchorPos;
            rt.pivot = anchorPos;
            rt.anchoredPosition = offset;
            rt.sizeDelta = new Vector2(900f, 200f);
            return t;
        }

        public void SetScore(int score) => _score.text = score.ToString();
        public void SetMessage(string text) => _message.text = text;
        public void SetHint(string text) => _hint.text = text;

        public void Popup(string text)
        {
            _popup.text = text;
            _popupT = 0f;
        }

        void Update()
        {
            if (_popup == null || _popupT >= 1f) return;
            _popupT += Time.deltaTime / 0.8f;
            // ぽんと大きく出て、上に浮かびながら消える
            float pop = 1f + 0.35f * Mathf.Exp(-_popupT * 14f);
            _popup.rectTransform.localScale = Vector3.one * pop;
            _popup.rectTransform.anchoredPosition = new Vector2(0f, _popupT * 60f);
            var c = _ink;
            c.a = 1f - Mathf.Clamp01((_popupT - 0.5f) / 0.5f);
            _popup.color = c;
        }
    }
}
