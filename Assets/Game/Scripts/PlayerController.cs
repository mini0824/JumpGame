using System;
using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 操作キャラ。状態は「待機 → 溜め → 空中 → 着地（待機に戻る） / 落下 → 終了」の順に移る。
    /// 当たり判定は物理エンジンを使わず、着地点が足場の天面の内側にあるかを計算で決める
    /// （溜めジャンプは「どこに着地するか」だけが大事なので、計算のほうが正確で軽い）。
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        public enum State { Idle, Charging, Airborne, Falling, Dead }

        public State Current { get; private set; } = State.Idle;
        public float Charge01 => _config == null ? 0f : Mathf.Clamp01(_charge / _config.maxChargeTime);

        /// <summary>着地したとき（足場, 新しい足場か, ぴったりか, 中心からのずれ）。</summary>
        public event Action<Platform, bool, bool, float> Landed;
        public event Action Fell;
        public event Action Jumped;
        public event Action ChargeStarted;

        GameConfig _config;
        ChargeInput _input;
        Platform _on, _next;
        Transform _pivot, _squash;
        Camera _cam;

        float _charge;
        Vector3 _from, _to;
        float _duration, _height, _t;
        Vector3 _fallVel;
        Spring _scaleSpring;
        bool _inputEnabled = true;

        public void Init(GameConfig config, ChargeInput input, WorldPalette palette, MaterialCache mats, Camera cam)
        {
            _config = config;
            _input = input;
            _cam = cam;
            BuildBody(palette, mats);
        }

        public void SetPlatforms(Platform on, Platform next)
        {
            _on = on;
            _next = next;
            FaceToward(next.TopCenter);
        }

        public void SetInputEnabled(bool enabled) => _inputEnabled = enabled;

        /// <summary>テスト用：指定した秒数だけ溜めたことにしてジャンプする。</summary>
        public void ForceJump(float chargeSeconds)
        {
            if (Current != State.Idle && Current != State.Charging) return;
            _charge = chargeSeconds;
            Launch();
        }

        // ---------- 見た目（主人公：マシュマロ） ----------
        static readonly Color MarshmallowColor = new Color(1f, 0.973f, 0.945f);  // #FFF8F1
        static readonly Color CheekColor = new Color(1f, 0.616f, 0.69f);         // #FF9DB0

        void BuildBody(WorldPalette pal, MaterialCache mats)
        {
            _pivot = new GameObject("Pivot").transform;
            _pivot.SetParent(transform, false);
            _pivot.localScale = Vector3.one * _config.playerScale;
            _squash = new GameObject("Squash").transform;
            _squash.SetParent(_pivot, false);

            // 少し縦長の円柱。角を一段ずつ削った箱を3つ重ねて、ブロック調のまま丸く見せる
            // （縦長にすると、潰れたときの変化が大きく見え、足場の中心も隠しにくい）
            const float w = 0.72f, h = 0.9f, b = 0.09f;
            var c = new Vector3(0f, h * 0.5f, 0f);
            mats.Box("Body", _squash, c, new Vector3(w, h - 2 * b, w - 2 * b), MarshmallowColor);
            mats.Box("Body", _squash, c, new Vector3(w - 2 * b, h - 2 * b, w), MarshmallowColor);
            mats.Box("Body", _squash, c, new Vector3(w - 2 * b, h, w - 2 * b), MarshmallowColor);

            float z = w * 0.5f, y = 0.56f, gap = 0.15f;
            mats.Box("EyeL", _squash, new Vector3(-gap, y, z), new Vector3(0.08f, 0.14f, 0.02f), pal.eye, false);
            mats.Box("EyeR", _squash, new Vector3(gap, y, z), new Vector3(0.08f, 0.14f, 0.02f), pal.eye, false);
            mats.Box("CheekL", _squash, new Vector3(-gap - 0.1f, y - 0.12f, z), new Vector3(0.1f, 0.05f, 0.02f), CheekColor, false);
            mats.Box("CheekR", _squash, new Vector3(gap + 0.1f, y - 0.12f, z), new Vector3(0.1f, 0.05f, 0.02f), CheekColor, false);

            // 真下の影：太陽の影は斜めにずれるので、着地点がわかるよう真下にも小さな影を落とす
            _shadow = mats.Box("DropShadow", null, Vector3.zero, new Vector3(0.6f, 0.02f, 0.6f), Color.Lerp(pal.ambientGround, pal.platformTop, 0.45f), false).transform;
            _shadow.localScale = new Vector3(w * _config.playerScale * 0.85f, 0.02f, w * _config.playerScale * 0.85f);
            _shadowBase = _shadow.localScale;
        }

        Transform _shadow;
        Vector3 _shadowBase;

        /// <summary>真下の影を、下にある足場の天面に置く。足場の外なら隠す。高く跳ぶほど小さくなる。</summary>
        void PlaceShadow()
        {
            if (_shadow == null) return;
            var p = transform.position;
            Platform below = null;
            if (_next != null && _next.Contains(p)) below = _next;
            else if (_on != null && _on.Contains(p)) below = _on;
            bool show = below != null && Current != State.Falling && Current != State.Dead;
            _shadow.gameObject.SetActive(show);
            if (!show) return;
            float surface = _config.topY + below.SurfaceOffset;
            float k = Mathf.Clamp01(1f - (p.y - surface) * 0.25f);
            _shadow.position = new Vector3(p.x, surface + 0.012f, p.z);
            _shadow.rotation = _pivot.rotation;
            _shadow.localScale = new Vector3(_shadowBase.x * Mathf.Lerp(0.55f, 1f, k), _shadowBase.y, _shadowBase.z * Mathf.Lerp(0.55f, 1f, k));
        }

        void LateUpdate() => PlaceShadow();

        void OnDestroy()
        {
            if (_shadow != null) Destroy(_shadow.gameObject);
        }

        /// <summary>
        /// 進む方向を向きつつ、顔がカメラから見えるよう少しこちらへ振り向かせる
        /// （真後ろ姿だと表情が見えないため）。
        /// </summary>
        void FaceToward(Vector3 target)
        {
            var dir = JumpMath.FlatDirection(transform.position, target);
            var toCam = -_cam.transform.forward;
            toCam.y = 0f;
            var face = (toCam.normalized * 0.8f + dir * 0.6f);
            _pivot.rotation = Quaternion.LookRotation(face.normalized, Vector3.up);
        }

        // ---------- 毎フレームの処理 ----------
        void Update()
        {
            float dt = Time.deltaTime;
            switch (Current)
            {
                case State.Idle:
                    RideSurface();
                    if (_inputEnabled && _input.PressedThisFrame && _next != null)
                    {
                        Current = State.Charging;
                        _charge = 0f;
                        ChargeStarted?.Invoke();
                    }
                    break;

                case State.Charging:
                    _charge += dt;
                    _on.SetPress(Charge01);
                    RideSurface();
                    if (!_input.IsHeld) Launch();
                    break;

                case State.Airborne:
                    _t += dt / _duration;
                    if (_t >= 1f) { transform.position = _to; Resolve(); break; }
                    transform.position = JumpMath.ArcPoint(_from, _to, _height, _t);
                    break;

                case State.Falling:
                    _fallVel.y -= 8f * _height / (_duration * _duration) * dt; // 弧と同じ重力
                    var p = transform.position + _fallVel * dt;
                    if (p.y <= _config.groundY)
                    {
                        p.y = _config.groundY;
                        Current = State.Dead;
                        _scaleSpring.Velocity -= 10f;
                        Fell?.Invoke();
                    }
                    transform.position = p;
                    _pivot.Rotate(Vector3.Cross(Vector3.up, new Vector3(_fallVel.x, 0f, _fallVel.z)).normalized, 260f * dt, Space.World);
                    break;
            }
            AnimateBody(dt);
        }

        void Launch()
        {
            float dist = JumpMath.ChargeToDistance(_charge, _config.maxChargeTime, _config.minJumpDistance, _config.distancePerSecond);
            var dir = JumpMath.FlatDirection(transform.position, _next.TopCenter);
            _from = transform.position;
            _to = _from + dir * dist;
            _to.y = _config.topY;
            _duration = _config.jumpBaseDuration + _config.jumpDurationPerUnit * dist;
            _height = _config.jumpBaseHeight + _config.jumpHeightPerUnit * dist;
            _t = 0f;
            _on.Release();
            _scaleSpring.Velocity = 9f; // 潰れた状態から、勢いよく縦に伸び上がる
            _charge = 0f;
            Current = State.Airborne;
            Jumped?.Invoke();
        }

        void Resolve()
        {
            var at = transform.position;
            if (_next.Contains(at))
            {
                float err = JumpMath.CenterError(at, _next.TopCenter);
                Land(_next, true, err <= _config.perfectRadius, err);
            }
            else if (_on.Contains(at))
            {
                Land(_on, false, false, JumpMath.CenterError(at, _on.TopCenter));
            }
            else
            {
                StartFall(at);
            }
        }

        /// <summary>乗っている足場が沈んだり弾んだりしたら、キャラも一緒に上下させる（足が浮かないように）。</summary>
        void RideSurface()
        {
            if (_on == null) return;
            var p = transform.position;
            p.y = _config.topY + _on.SurfaceOffset;
            transform.position = p;
        }

        void Land(Platform p, bool isNew, bool perfect, float error)
        {
            Current = State.Idle;
            _on = p;
            _scaleSpring.Velocity -= perfect ? 11f : 8f;
            p.Hit(perfect ? 6f : 4f);
            Landed?.Invoke(p, isNew, perfect, error);
        }

        void StartFall(Vector3 at)
        {
            Current = State.Falling;
            var horizontal = (_to - _from) / _duration;
            horizontal.y = 0f;
            // 縁に少しだけ掛かったときは、足場の外側へ押し出してから落とす（柱にめり込まないように）
            var push = EdgePush(at, _next) + EdgePush(at, _on);
            _fallVel = horizontal * 0.5f + push * 2.5f;
            _fallVel.y = -1.5f;
        }

        Vector3 EdgePush(Vector3 at, Platform p)
        {
            var d = at - p.TopCenter;
            float ox = Mathf.Abs(d.x) - p.Size.x * 0.5f;
            float oz = Mathf.Abs(d.z) - p.Size.y * 0.5f;
            const float margin = 0.45f;
            if (ox > margin || oz > margin) return Vector3.zero;
            return ox > oz ? new Vector3(Mathf.Sign(d.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(d.z));
        }

        void AnimateBody(float dt)
        {
            // 溜めている間は足場と同じカーブで潰れていく。それ以外は元の形へ戻ろうとする（行き過ぎて揺れる）
            if (Current == State.Charging)
                _scaleSpring.Step(-_config.chargeSquash * JumpMath.PressCurve(Charge01, _config.pressInstantDip), 600f, 30f, dt);
            else
                _scaleSpring.Step(0f, 380f, 16f, dt);
            float sy = Mathf.Clamp(1f + _scaleSpring.Value, 0.35f, 1.6f);
            float sxz = 1f + (1f - sy) * 0.5f;
            _squash.localScale = new Vector3(sxz, sy, sxz);

            // 溜めきったら小刻みに震えて「もう限界」を伝える
            if (Current == State.Charging && Charge01 >= 1f)
                _squash.localPosition = new Vector3(UnityEngine.Random.Range(-0.03f, 0.03f), 0f, UnityEngine.Random.Range(-0.03f, 0.03f));
            else
                _squash.localPosition = Vector3.zero;
        }
    }
}
