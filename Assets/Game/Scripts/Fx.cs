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

        struct FrameFx
        {
            public Transform Root;
            public float Age, Delay;
        }

        readonly List<FrameFx> _frames = new List<FrameFx>();
        readonly List<Bit> _live = new List<Bit>();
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

        /// <summary>
        /// 天面の縁と同じ大きさの四角い枠を作り、delay 秒後から、広がりながら上へ昇って細くなり消える。
        /// 何枚も時間差で出すと、足場から光の枠が次々に立ち昇って見える。
        /// </summary>
        public void Frame(Transform platform, Vector2 size, Color color, float delay)
        {
            var root = new GameObject("Frame").transform;
            root.SetParent(platform, false);
            root.gameObject.SetActive(false);
            float w = size.x, d = size.y, t = 0.09f, h = 1f;
            _mats.Box("N", root, new Vector3(0f, 0f, d * 0.5f), new Vector3(w + t, h, t), color, false);
            _mats.Box("S", root, new Vector3(0f, 0f, -d * 0.5f), new Vector3(w + t, h, t), color, false);
            _mats.Box("E", root, new Vector3(w * 0.5f, 0f, 0f), new Vector3(t, h, d + t), color, false);
            _mats.Box("W", root, new Vector3(-w * 0.5f, 0f, 0f), new Vector3(t, h, d + t), color, false);
            _frames.Add(new FrameFx { Root = root, Delay = delay });
        }

        void UpdateFrames(float dt)
        {
            const float life = 0.55f;
            for (int i = _frames.Count - 1; i >= 0; i--)
            {
                var f = _frames[i];
                if (f.Root == null) { _frames.RemoveAt(i); continue; } // 足場ごと消えた
                f.Age += dt;
                float k = (f.Age - f.Delay) / life;
                if (k >= 1f) { Destroy(f.Root.gameObject); _frames.RemoveAt(i); continue; }
                if (k >= 0f)
                {
                    f.Root.gameObject.SetActive(true);
                    float e = 1f - (1f - k) * (1f - k);                   // 最初に勢いよく、だんだんゆっくり
                    float spread = Mathf.Lerp(1f, 1.3f, e);
                    float thick = Mathf.Lerp(0.14f, 0f, k);                // 昇りながら薄くなって消える
                    f.Root.localPosition = new Vector3(0f, Mathf.Lerp(0.05f, 1.7f, e), 0f);
                    f.Root.localScale = new Vector3(spread, Mathf.Max(0.001f, thick), spread);
                }
                _frames[i] = f;
            }
        }

        void Spawn(Vector3 pos, Vector3 vel, Color color, float size, float life, float gravity, float drag, bool shadow)
        {
            var t = _pool.Count > 0 ? _pool.Pop() : _mats.Box("Bit", transform, Vector3.zero, Vector3.one, color).transform;
            t.gameObject.SetActive(true);
            t.position = pos;
            t.rotation = Random.rotation;
            t.localScale = Vector3.one * size;
            var r = t.GetComponent<MeshRenderer>();
            r.sharedMaterial = _mats.Get(color);
            r.shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            _live.Add(new Bit
            {
                T = t, Vel = vel, Spin = Random.onUnitSphere * Random.Range(240f, 520f),
                Life = life, Size = size, Gravity = gravity, Drag = drag,
            });
        }

        void Update()
        {
            float dt = Time.deltaTime;
            UpdateFrames(dt);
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
        }
    }
}
