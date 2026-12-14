using System.Reflection;
using UnityEngine;
using unityroom.Api;

namespace JumpGame
{
    /// <summary>
    /// unityroom のランキングにスコアを送る（ブラウザ版だけ）。
    /// ボード1 = うんちを使わずに出したスコア、ボード2 = うんちで続けたあとの最終スコア（「うんち復活」ランキング）。
    /// unityroom のランキングには「名前と数字」しか出せないので、うんちの回はボードを分けて区別する。
    /// </summary>
    public static class Ranking
    {
        public const int MainBoard = 1;
        public const int PoopBoard = 2;

        static bool _tried;
        static UnityroomApiClient _client;

        /// <summary>送信役を1つだけ作る。キー（HMAC認証用キー）は Git に載せないファイルから読む。</summary>
        static UnityroomApiClient Client()
        {
            if (_tried) return _client;
            _tried = true;
#if UNITY_WEBGL || UNITY_EDITOR
            var key = Resources.Load<TextAsset>("unityroom_hmac");
            if (key == null || string.IsNullOrWhiteSpace(key.text))
            {
                Debug.Log("[Ranking] キーが入っていないので、スコアは送りません");
                return null;
            }
            // 公式ライブラリは、キーをインスペクターで入れる前提（private の項目）。
            // コードから作るので、Awake が走る前（非アクティブのうち）にキーを入れてから動かす。
            var go = new GameObject("UnityroomApiClient");
            go.SetActive(false);
            _client = go.AddComponent<UnityroomApiClient>();
            typeof(UnityroomApiClient)
                .GetField("HmacKey", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(_client, key.text.Trim());
            go.SetActive(true);
#endif
            return _client;
        }

        /// <summary>ハイスコアのときだけ記録される（ボードの設定と同じ「降順・ハイスコア更新時のみ」）。</summary>
        public static void Send(int board, int score)
        {
            if (score <= 0) return;
            var c = Client();
            if (c == null) return;
            c.SendScore(board, score, ScoreboardWriteMode.HighScoreDesc);
        }
    }
}
