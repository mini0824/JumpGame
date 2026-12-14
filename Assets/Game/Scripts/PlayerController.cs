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
        public enum State { Idle, Charging, Airborne, Falling, Dead, Eaten }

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
        Transform _pivot, _squash, _bodyRoot, _poopRoot;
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

        // ---------- 食べられる → うんちで出てくる → 復活 ----------

        /// <summary>捕食者に食べられた。操作を止め、位置は GameManager が動かす。</summary>
        public void BeEaten()
        {
            if (Current == State.Charging) _on.Release();
            _charge = 0f;
            Current = State.Eaten;
        }

        public void SetVisible(bool visible) => _pivot.gameObject.SetActive(visible);
        /// <summary>大きさ（0〜1）。吸い込まれるときに小さくする。</summary>
        public void SetShrink(float scale01) => _pivot.localScale = Vector3.one * (_config.playerScale * scale01);

        /// <summary>true の間は、うんちの姿になる（目だけはキャラのまま）。</summary>
        public void SetPoop(bool poop)
        {
            _bodyRoot.gameObject.SetActive(!poop);
            _poopRoot.gameObject.SetActive(poop);
        }

        public void Squish(float amount) => _scaleSpring.Velocity += amount;

        /// <summary>踏みつぶされた形（平たく広がる）。</summary>
        float _stumbleT = 1f;

        /// <summary>端ぎりぎりに着地したときの「よろけ」。</summary>
        public void Stumble() => _stumbleT = 0f;

        public void Flatten() => _pivot.localScale = new Vector3(1.8f, 0.22f, 1.8f) * _config.playerScale;

        /// <summary>足場 on の上に置き直して、また遊べる状態にする（うんちの姿はそのまま）。</summary>
        public void PlaceOn(Platform on, Platform next)
        {
            SetShrink(1f);
            SetVisible(true);
            transform.position = on.TopCenter;
            Current = State.Idle;
            SetPlatforms(on, next);
        }

        // ---------- 見た目（仮キャラ：ブロックの小さな生き物） ----------
        void BuildBody(WorldPalette pal, MaterialCache mats)
        {
            _pivot = new GameObject("Pivot").transform;
            _pivot.SetParent(transform, false);
            _pivot.localScale = Vector3.one * _config.playerScale;
            _squash = new GameObject("Squash").transform;
            _squash.SetParent(_pivot, false);
            _bodyRoot = new GameObject("Body").transform;
            _bodyRoot.SetParent(_squash, false);
            _poopRoot = new GameObject("Poop").transform;
            _poopRoot.SetParent(_squash, false);
            BuildPoop(pal, mats);
            _poopRoot.gameObject.SetActive(false);

            var root = _bodyRoot;
            mats.Box("FootL", root, new Vector3(-0.2f, 0.06f, 0.04f), new Vector3(0.22f, 0.12f, 0.3f), pal.accent);
            mats.Box("FootR", root, new Vector3(0.2f, 0.06f, 0.04f), new Vector3(0.22f, 0.12f, 0.3f), pal.accent);
            mats.Box("Body", root, new Vector3(0f, 0.52f, 0f), new Vector3(0.74f, 0.8f, 0.68f), pal.body);
            mats.Box("Cap", root, new Vector3(0f, 1.0f, -0.02f), new Vector3(0.62f, 0.16f, 0.62f), pal.accent);
            mats.Box("EyeL", root, new Vector3(-0.17f, 0.66f, 0.345f), new Vector3(0.1f, 0.16f, 0.02f), pal.eye, false);
            mats.Box("EyeR", root, new Vector3(0.17f, 0.66f, 0.345f), new Vector3(0.1f, 0.16f, 0.02f), pal.eye, false);
        }

        /// <summary>うんちの姿：3段に重ねたブロック。目はキャラと同じ色で、中身が自分だとわかるようにする。</summary>
        void BuildPoop(WorldPalette pal, MaterialCache mats)
        {
            var brown = new Color(0.56f, 0.36f, 0.22f);
            var light = new Color(0.68f, 0.47f, 0.30f);
            var r = _poopRoot;
            mats.Box("Tier1", r, new Vector3(0f, 0.15f, 0f), new Vector3(0.86f, 0.3f, 0.82f), brown);
            var t2 = mats.Box("Tier2", r, new Vector3(0f, 0.42f, 0f), new Vector3(0.64f, 0.26f, 0.62f), light).transform;
            t2.localRotation = Quaternion.Euler(0f, 14f, 0f);
            var t3 = mats.Box("Tier3", r, new Vector3(0.02f, 0.65f, 0f), new Vector3(0.42f, 0.22f, 0.42f), brown).transform;
            t3.localRotation = Quaternion.Euler(0f, 32f, 0f);
            mats.Box("Tip", r, new Vector3(0.06f, 0.82f, 0.02f), new Vector3(0.18f, 0.14f, 0.18f), light);
            mats.Box("EyeL", r, new Vector3(-0.14f, 0.44f, 0.315f), new Vector3(0.09f, 0.13f, 0.02f), pal.eye, false);
            mats.Box("EyeR", r, new Vector3(0.14f, 0.44f, 0.315f), new Vector3(0.09f, 0.13f, 0.02f), pal.eye, false);
            // 結果画面で「ピカッ」と光らせるために、目以外の部品と元の色を覚えておく。
            // 光る色は白ではなく明るい金色（足場の天面が白いので、白だと天面に溶けて消えて見える）
            var list = new System.Collections.Generic.List<MeshRenderer>();
            foreach (var mr in r.GetComponentsInChildren<MeshRenderer>(true))
                if (!mr.name.StartsWith("Eye")) list.Add(mr);
            _poopParts = list.ToArray();
            _poopMats = new Material[_poopParts.Length];
            for (int i = 0; i < _poopParts.Length; i++) _poopMats[i] = _poopParts[i].sharedMaterial;
            _flashMat = mats.Get(new Color(1f, 0.8f, 0.36f));
        }

        MeshRenderer[] _poopParts;
        Material[] _poopMats;
        Material _flashMat;
        float _beckonT;

        /// <summary>
        /// 結果画面の下のうんちが「触って」と誘う動き：ぴょこっと跳ねて、金色にピカッと2回光る。
        /// 文字では何も言わないので、動きだけで目を引く。結果画面の間、毎フレーム呼ぶ。
        /// 跳びはじめたフレームで true を返す（呼ぶ側がキラキラの粒を出す）。
        /// </summary>
        public bool PoopBeckon(float dt)
        {
            const float cycle = 1.25f, hop = 0.42f;
            float prev = _beckonT % cycle;
            _beckonT += dt;
            float t = _beckonT % cycle;
            bool launched = t < prev;
            if (launched) Squish(3f);                      // 跳ぶ前に、ぐっと縮む
            if (prev < hop && t >= hop) Squish(5f);         // 着地で、ぷるん
            float h = t < hop ? Mathf.Sin(t / hop * Mathf.PI) * 0.8f : 0f;
            _poopRoot.localPosition = new Vector3(0f, h, 0f);
            bool flash = (t > 0.05f && t < 0.13f) || (t > 0.2f && t < 0.28f);
            for (int i = 0; i < _poopParts.Length; i++) _poopParts[i].sharedMaterial = flash ? _flashMat : _poopMats[i];
            return launched;
        }

        public void PoopBeckonStop()
        {
            _beckonT = 0f;
            _poopRoot.localPosition = Vector3.zero;
            for (int i = 0; i < _poopParts.Length; i++) _poopParts[i].sharedMaterial = _poopMats[i];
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
            _pivot.localPosition = Vector3.zero; // 落ちるときに回した軸のずれを戻す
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
                    // 落ちている間も、柱（足場の下の箱）の中へは入らない。ぶつかったら壁の外へ出して、少し跳ね返す
                    KeepOutside(ref p, _next);
                    KeepOutside(ref p, _on);
                    if (p.y <= _config.groundY)
                    {
                        p.y = _config.groundY;
                        Current = State.Dead;
                        _scaleSpring.Velocity -= 10f;
                        Fell?.Invoke();
                    }
                    transform.position = p;
                    // 足もとではなく体の真ん中を軸に回す（足もとを軸にすると、頭が大きく振れて柱に入り込む）
                    var spin = Vector3.Cross(Vector3.up, new Vector3(_fallVel.x, 0f, _fallVel.z));
                    if (spin.sqrMagnitude > 1e-6f)
                        _pivot.RotateAround(transform.position + Vector3.up * (0.5f * _config.playerScale), spin.normalized, 220f * dt);
                    break;
            }
            AnimateBody(dt);
        }

        void Launch()
        {
            float dist = JumpMath.ChargeToDistance(_charge, _config.maxChargeTime, _config.minJumpDistance, _config.distancePerSecond);
            if (_charge < _config.tapHopTime) dist = 0f; // ちょんと触っただけなら、その場でぴょん（進まない）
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
            if (_snapT < 1f)
            {
                // ぴったりのとき、真ん中へ「カチッ」と吸いつく
                _snapT = Mathf.Min(1f, _snapT + Time.deltaTime / 0.08f);
                float e = 1f - (1f - _snapT) * (1f - _snapT);
                p.x = Mathf.Lerp(_snapFrom.x, _snapTo.x, e);
                p.z = Mathf.Lerp(_snapFrom.z, _snapTo.z, e);
            }
            transform.position = p;
        }

        float _snapT = 1f;
        Vector3 _snapFrom, _snapTo;

        void Land(Platform p, bool isNew, bool perfect, float error)
        {
            Current = State.Idle;
            _on = p;
            if (perfect) { _snapFrom = transform.position; _snapTo = p.TopCenter; _snapT = 0f; }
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

        /// <summary>キャラの体の半分の幅。柱との重なりを調べるときに使う。</summary>
        float BodyRadius => 0.5f * _config.playerScale; // 回っている体の角まで含めた幅

        void KeepOutside(ref Vector3 pos, Platform p)
        {
            if (p == null || pos.y > p.TopCenter.y + 0.3f) return; // 天面より上なら、まだ柱には触れていない
            var d = pos - p.TopCenter;
            float hx = p.Size.x * 0.5f + BodyRadius, hz = p.Size.y * 0.5f + BodyRadius;
            float ox = hx - Mathf.Abs(d.x), oz = hz - Mathf.Abs(d.z); // どれだけ食い込んでいるか
            if (ox <= 0f || oz <= 0f) return;
            // 食い込みが浅い方の壁から外へ押し出す。その向きの速さは、少しだけ外向きに跳ね返す
            if (ox < oz)
            {
                pos.x += Mathf.Sign(d.x) * ox;
                _fallVel.x = Mathf.Sign(d.x) * Mathf.Abs(_fallVel.x) * 0.3f;
            }
            else
            {
                pos.z += Mathf.Sign(d.z) * oz;
                _fallVel.z = Mathf.Sign(d.z) * Mathf.Abs(_fallVel.z) * 0.3f;
            }
        }

        Vector3 EdgePush(Vector3 at, Platform p)
        {
            var d = at - p.TopCenter;
            float ox = Mathf.Abs(d.x) - p.Size.x * 0.5f;
            float oz = Mathf.Abs(d.z) - p.Size.y * 0.5f;
            float margin = 0.45f + BodyRadius;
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

            // よろける：端ぎりぎりに乗ったとき、ぐらぐらっと揺れてから落ち着く
            if (_stumbleT < 0.7f)
            {
                _stumbleT += dt;
                float a = 20f * Mathf.Exp(-_stumbleT * 5f) * Mathf.Sin(_stumbleT * 26f);
                _squash.localRotation = Quaternion.Euler(a, 0f, a * 0.6f);
            }
            else _squash.localRotation = Quaternion.identity;
        }
    }
}
