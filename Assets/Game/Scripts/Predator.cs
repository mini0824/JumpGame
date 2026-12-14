using System;
using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 後ろから足場を1つずつ跳んで追いかけてくる「はらぺこ」（捕食者）。
    /// いつ跳ぶかは GameManager が決め、このクラスは「跳ぶ・口を開ける・噛む・震える」などの動きだけを受け持つ。
    /// 体はキャラと同じくブロックの組み合わせ。上あごが後ろの蝶番（ちょうつがい）を軸に開く。
    /// </summary>
    public class Predator : MonoBehaviour
    {
        public enum State { Sleeping, Idle, Crouch, Hopping, Busy }

        public struct Colors
        {
            public Color body, belly, mouth, tongue, teeth, pupil;

            /// <summary>いつもの配色。画面表示（食べられたときの結果画面）でも同じ色を使う。</summary>
            public static Colors Default(WorldPalette pal) => new Colors
            {
                body = new Color(0.31f, 0.26f, 0.46f),
                belly = new Color(0.50f, 0.44f, 0.70f),
                mouth = new Color(0.60f, 0.16f, 0.28f),
                tongue = pal.accent,
                teeth = new Color(1f, 0.98f, 0.94f),
                pupil = pal.eye,
            };
        }

        public State Current { get; private set; } = State.Sleeping;
        /// <summary>今いる足場が、道の何番目か。</summary>
        public int Index { get; private set; }
        public bool IsMoving => Current == State.Crouch || Current == State.Hopping;
        /// <summary>口の中（キャラを吸い込む先）。</summary>
        public Vector3 MouthPoint => transform.position + _facing * 0.45f + Vector3.up * 0.75f;
        /// <summary>おしりの位置（うんちが出てくる所）。</summary>
        public Vector3 RearPoint => transform.position - _facing * 0.8f + Vector3.up * 0.4f;

        /// <summary>跳んで、次の足場に着いたとき。</summary>
        public event Action Arrived;

        Vector3? _landAt; // null なら足場の真ん中へ。うんちを踏むときは、うんちの真上へ

        GameConfig _config;
        Platform _on, _target;
        int _targetIndex;
        Transform _pivot, _squash, _jaw;
        Transform[] _eyes;

        Vector3 _from, _to, _facing = Vector3.forward;
        Quaternion _faceRot = Quaternion.identity;
        float _t, _duration, _height, _crouchT;

        Spring _scale, _mouth;
        float _mouthTarget, _chewT, _shakeT, _time;

        public void Init(GameConfig config, MaterialCache mats, Colors c)
        {
            _config = config;
            _pivot = new GameObject("Pivot").transform;
            _pivot.SetParent(transform, false);
            _squash = new GameObject("Squash").transform;
            _squash.SetParent(_pivot, false);

            var legColor = Color.Lerp(c.body, Color.black, 0.18f);
            foreach (var sx in new[] { -1f, 1f })
                foreach (var sz in new[] { -1f, 1f })
                    mats.Box("Leg", _squash, new Vector3(0.42f * sx, 0.08f, 0.42f * sz), new Vector3(0.28f, 0.16f, 0.28f), legColor);

            // 下あご（胴体）と口の中
            mats.Box("Body", _squash, new Vector3(0f, 0.41f, 0f), new Vector3(1.3f, 0.5f, 1.3f), c.body);
            mats.Box("Belly", _squash, new Vector3(0f, 0.38f, 0.655f), new Vector3(0.92f, 0.26f, 0.02f), c.belly, false);
            mats.Box("MouthIn", _squash, new Vector3(0f, 0.665f, 0.02f), new Vector3(1.12f, 0.02f, 1.12f), c.mouth, false);
            mats.Box("Tongue", _squash, new Vector3(0f, 0.69f, 0.12f), new Vector3(0.5f, 0.06f, 0.62f), c.tongue, false);
            foreach (var x in new[] { -0.4f, 0f, 0.4f })
                mats.Box("ToothLow", _squash, new Vector3(x, 0.72f, 0.56f), new Vector3(0.14f, 0.12f, 0.08f), c.teeth, false);

            // 上あご（頭）。後ろの縁を軸に開く
            _jaw = new GameObject("Jaw").transform;
            _jaw.SetParent(_squash, false);
            _jaw.localPosition = new Vector3(0f, 0.66f, -0.64f);
            mats.Box("Head", _jaw, new Vector3(0f, 0.28f, 0.64f), new Vector3(1.34f, 0.56f, 1.34f), c.body);
            mats.Box("Palate", _jaw, new Vector3(0f, -0.005f, 0.66f), new Vector3(1.12f, 0.02f, 1.12f), c.mouth, false);
            foreach (var x in new[] { -0.45f, -0.15f, 0.15f, 0.45f })
                mats.Box("ToothUp", _jaw, new Vector3(x, -0.05f, 1.22f), new Vector3(0.14f, 0.14f, 0.08f), c.teeth, false);
            foreach (var x in new[] { -0.56f, 0.56f })
                mats.Box("Ear", _jaw, new Vector3(x, 0.64f, 0.3f), new Vector3(0.18f, 0.2f, 0.18f), c.belly);

            // 頭の上に乗った目（カエルのように飛び出している）
            _eyes = new Transform[2];
            for (int i = 0; i < 2; i++)
            {
                float x = i == 0 ? -0.3f : 0.3f;
                var eye = new GameObject("Eye").transform;
                eye.SetParent(_jaw, false);
                eye.localPosition = new Vector3(x, 0.7f, 0.98f);
                mats.Box("White", eye, Vector3.zero, new Vector3(0.36f, 0.3f, 0.3f), c.teeth);
                mats.Box("Pupil", eye, new Vector3(0f, 0.01f, 0.155f), new Vector3(0.15f, 0.17f, 0.02f), c.pupil, false);
                _eyes[i] = eye;
            }
            // 走り出す前の「!」。頭の上に出す
            _alert = new GameObject("Alert").transform;
            _alert.SetParent(transform, false);
            _alert.localPosition = new Vector3(0f, 2.6f, 0f);
            var red = new Color(1f, 0.33f, 0.33f);
            mats.Box("Bar", _alert, new Vector3(0f, 0.3f, 0f), new Vector3(0.18f, 0.46f, 0.18f), red, false);
            mats.Box("Dot", _alert, new Vector3(0f, -0.08f, 0f), new Vector3(0.18f, 0.16f, 0.18f), red, false);
            _alert.gameObject.SetActive(false);
            SetSleeping(true);
        }

        Transform _alert;
        float _alertT;

        /// <summary>「!」を出す・消す。</summary>
        public void Alert(bool on)
        {
            if (_alert == null || _alert.gameObject.activeSelf == on) return;
            _alert.gameObject.SetActive(on);
            _alertT = 0f;
        }

        public void PlaceAt(Platform p, int index)
        {
            _on = p;
            Index = index;
            transform.position = p.TopCenter;
        }

        /// <summary>道の index 番目の足場 p へ跳ぶ（少しかがんでから跳ぶ）。</summary>
        public void HopTo(Platform p, int index, Vector3? landAt = null)
        {
            _target = p;
            _landAt = landAt;
            _targetIndex = index;
            FaceToward(p.TopCenter);
            Current = State.Crouch;
            _crouchT = 0f;
        }

        public void FaceToward(Vector3 point) => FaceDirection(JumpMath.FlatDirection(transform.position, point));

        public void FaceDirection(Vector3 dir)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-4f) return;
            _facing = dir.normalized;
            _faceRot = Quaternion.LookRotation(_facing, Vector3.up);
        }

        public void SetSleeping(bool sleeping)
        {
            Current = sleeping ? State.Sleeping : State.Idle;
            // 寝ている間は目を細い線にする
            foreach (var e in _eyes) e.localScale = new Vector3(1f, sleeping ? 0.18f : 1f, 1f);
            if (!sleeping) _scale.Velocity += 5f; // 起きた瞬間に「びくっ」と伸びる
        }

        /// <summary>食べる・出すなどの演出中は、追いかけを止めておく。</summary>
        public void SetBusy(bool busy) => Current = busy ? State.Busy : State.Idle;

        public void SetMouth(float open01) => _mouthTarget = open01;
        public void Chew(float seconds) => _chewT = seconds;
        public void Shake(float seconds) => _shakeT = seconds;
        public void Squish(float amount) => _scale.Velocity += amount;

        void Update()
        {
            float dt = Time.deltaTime;
            _time += dt;
            if (_alert != null && _alert.gameObject.activeSelf)
            {
                // ぽんと出て、小刻みに震える
                _alertT += dt;
                float pop = Mathf.Min(1f, _alertT / 0.12f);
                _alert.localScale = Vector3.one * pop * (1f + 0.25f * Mathf.Exp(-_alertT * 8f) + 0.06f * Mathf.Sin(_time * 30f));
            }
            switch (Current)
            {
                case State.Crouch:
                    _crouchT += dt;
                    RideSurface();
                    if (_crouchT >= 0.12f) Launch();
                    break;
                case State.Hopping:
                    _t += dt / _duration;
                    if (_t >= 1f) { transform.position = _to; Land(); break; }
                    transform.position = JumpMath.ArcPoint(_from, _to, _height, _t);
                    break;
                default:
                    RideSurface();
                    break;
            }
            Animate(dt);
        }

        void Launch()
        {
            _from = transform.position;
            _to = _landAt ?? _target.TopCenter;
            _to.y = _config.topY;
            float dist = Vector3.Distance(new Vector3(_from.x, 0f, _from.z), new Vector3(_to.x, 0f, _to.z));
            _duration = 0.34f + 0.03f * dist;
            _height = 0.9f + 0.2f * dist + (_landAt.HasValue ? 1.2f : 0f); // 踏むときは高く跳んで、上から落ちる
            _t = 0f;
            _scale.Velocity = 7f;
            if (_on != null) _on.Hit(-2f); // 蹴った足場が少し跳ね上がる
            _on = null;
            Current = State.Hopping;
        }

        void Land()
        {
            _on = _target;
            Index = _targetIndex;
            Current = State.Idle;
            _scale.Velocity -= 9f;
            if (_on != null) _on.Hit(5.5f); // 重いので、足場が大きく沈む
            Arrived?.Invoke();
        }

        void RideSurface()
        {
            if (_on == null) return;
            var p = transform.position;
            p.y = _config.topY + _on.SurfaceOffset;
            transform.position = p;
        }

        void Animate(float dt)
        {
            _pivot.rotation = Quaternion.Slerp(_pivot.rotation, _faceRot, 1f - Mathf.Exp(-12f * dt));

            // 噛んでいる間は口をぱくぱく
            float mouth = _mouthTarget;
            if (_chewT > 0f)
            {
                _chewT -= dt;
                mouth = 0.28f * Mathf.Abs(Mathf.Sin(_time * 14f));
            }
            _mouth.Step(mouth, 320f, 16f, dt);
            _jaw.localRotation = Quaternion.Euler(-60f * Mathf.Clamp(_mouth.Value, -0.1f, 1.2f), 0f, 0f);

            float crouch = Current == State.Crouch ? -0.3f : 0f;
            _scale.Step(crouch, 380f, 14f, dt);
            float breath = Current == State.Sleeping ? 0.035f * Mathf.Sin(_time * 2.2f) : 0f;
            float sy = Mathf.Clamp(1f + _scale.Value + breath, 0.5f, 1.5f);
            float sxz = 1f + (1f - sy) * 0.5f;
            _squash.localScale = new Vector3(sxz, sy, sxz);

            if (_shakeT > 0f)
            {
                _shakeT -= dt;
                _squash.localPosition = new Vector3(UnityEngine.Random.Range(-0.05f, 0.05f), 0f, UnityEngine.Random.Range(-0.05f, 0.05f));
            }
            else _squash.localPosition = Vector3.zero;
        }
    }
}
