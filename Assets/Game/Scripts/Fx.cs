using System.Collections.Generic;
using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 小さなブロックの粒を飛ばす演出（着地の土ぼこり、「ぴったり」のはじけ）。
    /// 世界がブロックでできているので、粒もブロックにして見た目のタッチをそろえる。
    /// 粒は使い終わったら捨てずにしまっておき、次に使い回す（スマホでの無駄なメモリ確保を防ぐ）。
    /// </summary>
    public class Fx : MonoBehaviour
    {
        struct Bit
        {
            public Transform T;
            public Vector3 Vel, Spin;
            public float Age, Life, Size, Gravity, Drag;
        }

        class Ring
        {
            public Transform[] Sides;
            public Vector3 Center;
            public float Half, Reach, Age, Delay, Life;
        }

        readonly List<Bit> _live = new List<Bit>();
        readonly List<Ring> _rings = new List<Ring>();
        readonly Stack<Transform> _pool = new Stack<Transform>();
        MaterialCache _mats;

        public void Init(MaterialCache mats) => _mats = mats;

        /// <summary>「ぴったり」のはじけ。power（1〜）が大きいほど、粒が多く高く飛ぶ。</summary>
        public void Burst(Vector3 at, Color[] colors, int count, float power)
        {
            for (int i = 0; i < count; i++)
            {
                // 全方向に均等に散らしつつ、少しだけばらつかせる
                float a = (i + Random.value * 0.7f) / count * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var vel = dir * Random.Range(2.0f, 3.8f) * power + Vector3.up * Random.Range(4.5f, 7f) * Mathf.Sqrt(power);
                Spawn(at + Vector3.up * 0.15f, vel, colors[i % colors.Length],
                      Random.Range(0.16f, 0.27f), Random.Range(0.6f, 0.85f), 20f, 0.4f, true);
            }
        }

        /// <summary>
        /// 「ぴったり」の波紋。足場の縁から、四角い輪が外へ広がりながら細くなって消える（世界がブロックなので、輪も四角）。
        /// count 本を少しずつ遅らせて出すと、水面に石を落としたような「波」に見える。
        /// </summary>
        public void Ripple(Vector3 center, float half, Color color, int count, float reach)
        {
            for (int i = 0; i < count; i++)
            {
                var r = new Ring { Sides = new Transform[4], Center = center, Half = half, Reach = reach * (1f + 0.25f * i),
                                   Delay = i * 0.11f, Life = 0.6f + 0.08f * i };
                for (int s = 0; s < 4; s++)
                {
                    var t = Take(color, false);
                    t.rotation = Quaternion.identity;
                    t.localScale = Vector3.zero;
                    r.Sides[s] = t;
                }
                _rings.Add(r);
            }
        }

        /// <summary>普通の着地の土ぼこり。低く横に広がって、すぐ消える。</summary>
        public void Dust(Vector3 at, Color color, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (i + Random.value * 0.5f) / count * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                var vel = dir * Random.Range(1.8f, 2.8f) + Vector3.up * Random.Range(0.6f, 1.3f);
                Spawn(at + dir * 0.25f + Vector3.up * 0.06f, vel, color,
                      Random.Range(0.1f, 0.16f), Random.Range(0.32f, 0.45f), 2f, 5f, false);
            }
        }

        Transform Take(Color color, bool shadow)
        {
            var t = _pool.Count > 0 ? _pool.Pop() : _mats.Box("Bit", transform, Vector3.zero, Vector3.one, color).transform;
            t.gameObject.SetActive(true);
            var r = t.GetComponent<MeshRenderer>();
            r.sharedMaterial = _mats.Get(color);
            r.shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            return t;
        }

        void Spawn(Vector3 pos, Vector3 vel, Color color, float size, float life, float gravity, float drag, bool shadow)
        {
            var t = Take(color, shadow);
            t.position = pos;
            t.rotation = Random.rotation;
            t.localScale = Vector3.one * size;
            _live.Add(new Bit
            {
                T = t, Vel = vel, Spin = Random.onUnitSphere * Random.Range(240f, 520f),
                Life = life, Size = size, Gravity = gravity, Drag = drag,
            });
        }

        void Update()
        {
            float dt = Time.deltaTime;
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                var b = _live[i];
                b.Age += dt;
                if (b.Age >= b.Life)
                {
                    b.T.gameObject.SetActive(false);
                    _pool.Push(b.T);
                    _live.RemoveAt(i);
                    continue;
                }
                b.Vel.y -= b.Gravity * dt;
                b.Vel /= 1f + b.Drag * dt; // 空気抵抗
                b.T.position += b.Vel * dt;
                b.T.Rotate(b.Spin * dt, Space.World);
                // 最後の3割で縮んで消える（パッと消えると安っぽく見えるため）
                float k = b.Age / b.Life;
                float shrink = k < 0.7f ? 1f : 1f - (k - 0.7f) / 0.3f;
                b.T.localScale = Vector3.one * (b.Size * shrink);
                _live[i] = b;
            }

            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                var r = _rings[i];
                r.Age += dt;
                float k = (r.Age - r.Delay) / r.Life;
                if (k >= 1f)
                {
                    foreach (var t in r.Sides) { t.gameObject.SetActive(false); _pool.Push(t); }
                    _rings.RemoveAt(i);
                    continue;
                }
                if (k < 0f) continue;
                // 最初に速く広がって、だんだんゆっくり（ease out）。広がるほど細く・低くなって消える
                float e = 1f - (1f - k) * (1f - k) * (1f - k);
                float h = r.Half + e * r.Reach;
                float w = Mathf.Lerp(0.2f, 0.01f, k);
                float y = r.Center.y + 0.02f;
                float tall = Mathf.Lerp(0.07f, 0.01f, k);
                var c = new Vector3(r.Center.x, y, r.Center.z);
                r.Sides[0].position = c + new Vector3(0f, 0f, h);  r.Sides[0].localScale = new Vector3(2f * h + w, tall, w);
                r.Sides[1].position = c + new Vector3(0f, 0f, -h); r.Sides[1].localScale = new Vector3(2f * h + w, tall, w);
                r.Sides[2].position = c + new Vector3(h, 0f, 0f);  r.Sides[2].localScale = new Vector3(w, tall, 2f * h + w);
                r.Sides[3].position = c + new Vector3(-h, 0f, 0f); r.Sides[3].localScale = new Vector3(w, tall, 2f * h + w);
            }
        }
    }
}
