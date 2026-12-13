using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// ジャンプの計算だけを集めたクラス。画面や入力に依存しないので、単体テストで確かめられる。
    /// </summary>
    public static class JumpMath
    {
        /// <summary>溜めた秒数 → 飛距離。上限を超えた分は切り捨てる（溜め放題にしない）。</summary>
        public static float ChargeToDistance(float chargeSeconds, float maxCharge, float minDistance, float perSecond)
        {
            return minDistance + Mathf.Clamp(chargeSeconds, 0f, maxCharge) * perSecond;
        }

        /// <summary>ある飛距離を出すのに必要な溜め秒数（テストやデバッグ用の逆算）。</summary>
        public static float DistanceToCharge(float distance, float minDistance, float perSecond)
        {
            return Mathf.Max(0f, (distance - minDistance) / perSecond);
        }

        /// <summary>
        /// 放物線上の位置。t は 0（踏み切り）〜1（着地）。
        /// 水平方向は等速で進み、高さは 4h·t(1−t) の山なり（t=0.5で最高点 h）。
        /// </summary>
        public static Vector3 ArcPoint(Vector3 from, Vector3 to, float height, float t)
        {
            var p = Vector3.Lerp(from, to, t);
            p.y += 4f * height * t * (1f - t);
            return p;
        }

        /// <summary>点が、足場の天面（中心 center、大きさ size.x × size.y）の上にあるか。高さは見ない。</summary>
        public static bool IsOnTop(Vector3 point, Vector3 center, Vector2 size)
        {
            return Mathf.Abs(point.x - center.x) <= size.x * 0.5f
                && Mathf.Abs(point.z - center.z) <= size.y * 0.5f;
        }

        /// <summary>
        /// 溜めの割合（0〜1）→ 沈み込み・潰れの割合（0〜1）。
        /// 押した瞬間に instantDip だけすぐ沈み、そこから「最初は速く、だんだんゆっくり」沈む（ease-out）。
        /// 一瞬のタップでも指に手ごたえが返り、長く溜めるほど「もう限界」に近づく感じが出る。
        /// </summary>
        public static float PressCurve(float charge01, float instantDip)
        {
            float c = Mathf.Clamp01(charge01);
            float eased = 1f - (1f - c) * (1f - c);
            return Mathf.Lerp(Mathf.Clamp01(instantDip), 1f, eased);
        }

        /// <summary>
        /// 何個目の足場か → 難しさ（0〜1）。最初はゆっくり、途中で一番上がり、最後はなだらかに上限へ（smoothstep）。
        /// 序盤は今の遊びやすさのまま、慣れたころから難しくなる。
        /// </summary>
        public static float Difficulty(int platformIndex, int rampCount)
        {
            if (rampCount <= 0) return 1f;
            float t = Mathf.Clamp01(platformIndex / (float)rampCount);
            return t * t * (3f - 2f * t);
        }

        /// <summary>中心からの水平方向のずれ。</summary>
        public static float CenterError(Vector3 point, Vector3 center)
        {
            var d = point - center;
            d.y = 0f;
            return d.magnitude;
        }

        /// <summary>水平方向だけの向き（長さ1）。</summary>
        public static Vector3 FlatDirection(Vector3 from, Vector3 to)
        {
            var d = to - from;
            d.y = 0f;
            return d.sqrMagnitude < 1e-6f ? Vector3.forward : d.normalized;
        }
    }
}
