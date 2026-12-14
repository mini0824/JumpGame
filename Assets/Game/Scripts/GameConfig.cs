using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 遊び心地を決める数値をまとめた設定ファイル。
    /// コードを書き換えずに、Inspectorで数値を変えて調整できる（Play中に変えるとすぐ反映される）。
    /// </summary>
    [CreateAssetMenu(menuName = "JumpGame/Game Config", fileName = "GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("溜め → 飛距離")]
        [Tooltip("これ以上は溜めても飛距離が伸びない（秒）")]
        public float maxChargeTime = 1.6f;
        [Tooltip("一瞬タップしたときの飛距離")]
        public float minJumpDistance = 0.6f;
        [Tooltip("これより短く押して離したら、前へ進まずその場でぴょんと跳ねる（秒）。スタートのつもりのクリックで落ちないように")]
        public float tapHopTime = 0.14f;
        [Tooltip("1秒溜めるごとに伸びる飛距離")]
        public float distancePerSecond = 4.0f;

        [Header("ジャンプの弧")]
        public float jumpBaseDuration = 0.32f;
        public float jumpDurationPerUnit = 0.04f;
        public float jumpBaseHeight = 0.8f;
        public float jumpHeightPerUnit = 0.18f;

        [Header("足場の生成")]
        public float platformSizeMin = 1.0f;
        public float platformSizeMax = 1.6f;
        [Tooltip("足場どうしの縁と縁のすき間")]
        public float gapMin = 1.6f;
        public float gapMax = 4.0f;
        [Tooltip("中心からこの距離以内に着地したら「ぴったり」")]
        public float perfectRadius = 0.25f;
        public float topY = 0f;
        public float groundY = -6f;
        [Tooltip("後ろに残しておく足場の数")]
        public int keepPlatforms = 8;

        [Header("難易度（進むほど難しく）")]
        [Tooltip("この個数だけ進むと、いちばん難しい設定になる")]
        public int difficultyRampCount = 30;
        [Tooltip("いちばん難しいときの足場の大きさ（最小・最大）")]
        public float platformSizeMinHard = 0.7f;
        public float platformSizeMaxHard = 0.95f;
        [Tooltip("大きさの解禁：この数（やさしい区間のあと）から普通サイズ、小さい足場、極小の足場が出始める")]
        public int sizeSmallFrom = 12;
        public int sizeHardFrom = 30;
        public int sizeTinyFrom = 55;
        [Tooltip("極小の足場の大きさと、出る確率の上限")]
        public float platformSizeMinTiny = 0.55f;
        public float platformSizeMaxTiny = 0.68f;
        public float tinyChanceMax = 0.25f;
        [Tooltip("遠い足場のすき間（最小・最大）")]
        public float gapFarMin = 3.8f;
        public float gapMaxHard = 5.4f;
        [Tooltip("最初のこの個数は、大きくて近い足場だけ（遊び始めにすぐ落ちないように）")]
        public int easyStartCount = 5;
        [Tooltip("「小さい足場」「遠い足場」がそれぞれ出る確率：はじめ → いちばん難しいとき")]
        public float hardChanceStart = 0.25f;
        public float hardChanceEnd = 0.8f;
        [Tooltip("この個数ごとに、大きな「ひと休み」の足場を出す（0で出さない）")]
        public int breatherEvery = 8;
        [Tooltip("ひと休みの足場の大きさ。遠くても大きいので、ほっとできる")]
        public float breatherSize = 2.1f;

        [Header("コイン（端寄りに置いて、欲張るほど危なくする）")]
        [Tooltip("足場にコインが出る確率")]
        public float coinChance = 0.33f;
        public int coinValue = 2;
        [Tooltip("足場の中心から、半分の大きさのこの割合だけ端へ寄せる（よろける境目と同じくらい）")]
        public float coinEdge = 0.6f;
        [Tooltip("着地した点とコインがこの距離より近ければ取れる")]
        public float coinRadius = 0.3f;
        [Tooltip("着地してからコインが寄ってき始めるまでの秒数と、寄ってくる最初の速さ（だんだん速くなる）")]
        public float coinMagnetDelay = 0.25f;
        public float coinMagnetSpeed = 0.35f;

        [Header("見た目の手ごたえ")]
        [Tooltip("溜めたときにキャラが潰れる量（0〜1）")]
        public float chargeSquash = 0.42f;
        [Tooltip("溜めきったときに足場が沈む深さ")]
        public float platformPress = 0.6f;
        [Tooltip("押した瞬間にすぐ沈む割合（0〜1）。指を置いただけで手ごたえが返る")]
        public float pressInstantDip = 0.2f;
        [Tooltip("溜めたときに天面が横にふくらむ割合")]
        public float platformBulge = 0.08f;
        [Tooltip("離した瞬間に足場が跳ね上がる勢い（大きいほど「ボヨン」が強い）")]
        public float releaseKick = 3f;
        [Tooltip("キャラの大きさ（1 = 元の大きさ）")]
        public float playerScale = 0.88f;

        [Header("着地の演出")]
        [Tooltip("「ぴったり」で一瞬止まる時間（秒）。連続するほど少し長くなる")]
        public float hitStop = 0.05f;
        public float hitStopPerStreak = 0.012f;
        public float hitStopMax = 0.1f;

        [Header("捕食者（はらぺこ）")]
        [Tooltip("最初のジャンプから、追いかけ始めるまでの秒数")]
        public float predatorStartDelay = 1.4f;
        [Tooltip("1歩跳び出してから次に跳び出すまでの間隔（秒）。最初と、いちばん難しいとき")]
        public float predatorHopInterval = 2.1f;
        public float predatorHopIntervalHard = 1.65f;
        [Tooltip("着地してから「溜めに必要な時間＋この秒数」たっても跳ばないと、はらぺこが走ってくる")]
        public float predatorPatience = 1.0f;
        [Tooltip("走り出すこの秒数前に、うなって「!」を出す")]
        public float predatorWarn = 0.6f;
        [Tooltip("走ってくるときの1歩の間隔（秒）")]
        public float predatorRushInterval = 0.6f;
        [Tooltip("足場の端ぎりぎりに着地したとき（中心からの距離が半分の幅のこの割合を超えたら）、はらぺこが1歩詰めてくる")]
        public float stumbleEdge = 0.7f;
        [Tooltip("「ぴったり」に乗ると、はらぺこの次の1歩がこの秒数だけ遅れる")]
        public float perfectPushBack = 0.5f;
        [Tooltip("これより離れたら、急いで跳んで追いつく（足場の数）")]
        public int predatorMaxGap = 3;
        public float predatorCatchUpInterval = 0.35f;
        [Tooltip("うんちを触って続けたあと、はらぺこがひと休みする秒数")]
        public float predatorNap = 2.4f;

        [Header("カメラ")]
        public float cameraPitch = 50f;
        public float cameraYaw = 45f;
        public float cameraDistance = 40f;
        public float cameraFov = 22f;
        public float cameraSmoothTime = 0.35f;
        [Tooltip("溜めきったときに画角が狭まる割合（溜めるほど少しズームして緊張感を出す）")]
        public float cameraChargeZoom = 0.05f;
    }
}
