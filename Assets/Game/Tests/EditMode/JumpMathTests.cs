using NUnit.Framework;
using UnityEngine;

namespace JumpGame.Tests
{
    /// <summary>ジャンプの計算（溜め→飛距離、放物線、着地判定）が仕様どおりかを確かめる。</summary>
    public class JumpMathTests
    {
        [Test]
        public void 溜めが長いほど遠くへ飛ぶ()
        {
            float a = JumpMath.ChargeToDistance(0.5f, 1.6f, 0.6f, 3.2f);
            float b = JumpMath.ChargeToDistance(1.0f, 1.6f, 0.6f, 3.2f);
            Assert.That(b, Is.GreaterThan(a));
            Assert.That(a, Is.EqualTo(0.6f + 0.5f * 3.2f).Within(1e-5f));
        }

        [Test]
        public void 上限を超えて溜めても飛距離は伸びない()
        {
            float max = JumpMath.ChargeToDistance(1.6f, 1.6f, 0.6f, 3.2f);
            Assert.That(JumpMath.ChargeToDistance(5f, 1.6f, 0.6f, 3.2f), Is.EqualTo(max));
        }

        [Test]
        public void 一瞬のタップでも最低距離は飛ぶ()
        {
            Assert.That(JumpMath.ChargeToDistance(0f, 1.6f, 0.6f, 3.2f), Is.EqualTo(0.6f));
        }

        [Test]
        public void 飛距離から溜め秒数を逆算できる()
        {
            float charge = JumpMath.DistanceToCharge(3.0f, 0.6f, 3.2f);
            Assert.That(JumpMath.ChargeToDistance(charge, 1.6f, 0.6f, 3.2f), Is.EqualTo(3.0f).Within(1e-5f));
        }

        [Test]
        public void 放物線は始点と終点を通り_真ん中で最も高い()
        {
            var from = new Vector3(0, 0, 0);
            var to = new Vector3(4, 0, 0);
            Assert.That(JumpMath.ArcPoint(from, to, 2f, 0f), Is.EqualTo(from));
            Assert.That(JumpMath.ArcPoint(from, to, 2f, 1f), Is.EqualTo(to));
            var mid = JumpMath.ArcPoint(from, to, 2f, 0.5f);
            Assert.That(mid.y, Is.EqualTo(2f).Within(1e-5f));
            Assert.That(mid.x, Is.EqualTo(2f).Within(1e-5f));
        }

        [Test]
        public void 天面の内側なら乗っている_外側なら落ちる()
        {
            var center = new Vector3(3, 0, 0);
            var size = new Vector2(2, 2);
            Assert.That(JumpMath.IsOnTop(new Vector3(3.9f, 0, 0.9f), center, size), Is.True);
            Assert.That(JumpMath.IsOnTop(new Vector3(4.1f, 0, 0), center, size), Is.False);
            Assert.That(JumpMath.IsOnTop(new Vector3(3, 0, -1.1f), center, size), Is.False);
        }

        [Test]
        public void 中心からのずれは高さを無視する()
        {
            Assert.That(JumpMath.CenterError(new Vector3(1, 5, 0), Vector3.zero), Is.EqualTo(1f).Within(1e-5f));
        }

        [Test]
        public void 難しさは序盤ゆっくり上がり_上限で止まる()
        {
            Assert.That(JumpMath.Difficulty(0, 60), Is.EqualTo(0f));
            Assert.That(JumpMath.Difficulty(6, 60), Is.LessThan(0.05f));   // 序盤はほぼ今のまま
            Assert.That(JumpMath.Difficulty(30, 60), Is.EqualTo(0.5f).Within(1e-5f));
            Assert.That(JumpMath.Difficulty(60, 60), Is.EqualTo(1f));
            Assert.That(JumpMath.Difficulty(500, 60), Is.EqualTo(1f));     // 上限を超えない
        }

        [Test]
        public void 押した瞬間に少し沈み_溜めきると最大まで沈む()
        {
            Assert.That(JumpMath.PressCurve(0f, 0.2f), Is.EqualTo(0.2f).Within(1e-5f));
            Assert.That(JumpMath.PressCurve(1f, 0.2f), Is.EqualTo(1f).Within(1e-5f));
            Assert.That(JumpMath.PressCurve(2f, 0.2f), Is.EqualTo(1f).Within(1e-5f)); // 溜めすぎても1を超えない
            // 前半のほうが速く沈む（ease-out）：半分溜めた時点で、沈み幅の半分より多く沈んでいる
            Assert.That(JumpMath.PressCurve(0.5f, 0f), Is.GreaterThan(0.5f));
        }
    }
}
