using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 1つの足場。位置（transform.position）が天面の中心。
    /// 足場全体を「1本のばね」として動かす：溜めると沈んで天面がむにっと横に広がり、
    /// 離すと勢いよく戻って、少し上まで行き過ぎて「ボヨン」と揺れる。
    /// 見た目（Visual）だけを動かすので、当たり判定は揺れの影響を受けない。
    /// </summary>
    public class Platform : MonoBehaviour
    {
        public Vector2 Size { get; private set; }
        public Vector3 TopCenter => transform.position;
        /// <summary>柱（側面）の色。「ぴったり」で天面が光るときの色に使う。</summary>
        public Color SideColor { get; set; }

        /// <summary>見た目の天面が、本来の高さからどれだけ上下しているか。上に乗っているキャラを一緒に動かすのに使う。</summary>
        public float SurfaceOffset => _visual == null ? 0f : _visual.localPosition.y;

        GameConfig _config;
        Transform _visual, _top;
        MeshRenderer _topRenderer;
        Vector3 _topBase;

        // 縮み具合（0 = 元の形、1 = いちばん沈んだ形、マイナス = 伸び上がった形）
        Spring _squish;
        float _squishTarget;
        bool _held;            // 押されている間は粘りのある動き、離したら弾む動き
        Spring _appear;        // 出てくるとき、上から落ちてきて弾む
        Spring _pop;           // 「ぴったり」で天面がぽんと膨らむ
        Transform _mark;       // 真ん中の目印（「ぴったり」が続いている間だけ、次の足場に出る）
        float _markSize, _markT;

        public void Init(Vector2 size, Transform visual, Transform top, GameConfig config)
        {
            Size = size;
            _visual = visual;
            _top = top;
            _topBase = top.localScale;
            _topRenderer = top.GetComponent<MeshRenderer>();
            _config = config;
        }

        /// <summary>
        /// 真ん中の目印を出す。「ぴったり」に着地すると、次の足場にだけ出る（ごほうび）。
        /// 外すと次からは出ないので、「続けたい」気持ちになる。目印は柱の色の小さな四角で、ゆっくり脈打つ。
        /// </summary>
        public void ShowCenterMark(MaterialCache mats, Color color, float size)
        {
            if (_mark != null || _visual == null) return;
            _markSize = size;
            _markT = 0f;
            _mark = mats.Box("CenterMark", _visual, new Vector3(0f, 0.012f, 0f), new Vector3(0f, 0.03f, 0f), color, false).transform;
        }

        // ---- コイン（端寄りに浮かんで、くるくる回る）
        Transform _coin;
        Vector3 _coinOffset;
        float _coinT;
        public static readonly Color CoinColor = new Color(1f, 0.78f, 0.27f);
        public static readonly Color CoinLight = new Color(1f, 0.93f, 0.66f);
        public static readonly Color CoinRim = new Color(0.85f, 0.5f, 0.12f);

        public bool HasCoin => _coin != null;
        public bool IsFly { get; private set; }
        Transform _wingL, _wingR;

        /// <summary>コインをハエの姿にする（黒い体・赤い目・白い羽）。取り方はコインと同じ。</summary>
        public void SetFly(MaterialCache mats, bool fly)
        {
            if (_coin == null || IsFly == fly || !fly) return;
            IsFly = true;
            for (int i = _coin.childCount - 1; i >= 0; i--) Destroy(_coin.GetChild(i).gameObject);
            var dark = new Color(0.17f, 0.16f, 0.2f);
            mats.Box("Body", _coin, Vector3.zero, new Vector3(0.2f, 0.17f, 0.26f), dark);
            mats.Box("Head", _coin, new Vector3(0f, 0.01f, 0.16f), new Vector3(0.15f, 0.13f, 0.1f), dark, false);
            for (int s = -1; s <= 1; s += 2)
                mats.Box("Eye", _coin, new Vector3(0.06f * s, 0.03f, 0.2f), new Vector3(0.07f, 0.08f, 0.04f), new Color(0.85f, 0.2f, 0.2f), false);
            _coin.localScale = Vector3.one * 1.6f;
            var wing = new Color(0.62f, 0.78f, 0.92f);
            _wingL = mats.Box("WingL", _coin, new Vector3(-0.13f, 0.1f, -0.02f), new Vector3(0.18f, 0.02f, 0.12f), wing, false).transform;
            _wingR = mats.Box("WingR", _coin, new Vector3(0.13f, 0.1f, -0.02f), new Vector3(0.18f, 0.02f, 0.12f), wing, false).transform;
        }
        public Vector3 CoinPosition => TopCenter + _coinOffset;

        public void AddCoin(MaterialCache mats, Vector3 offset)
        {
            if (_visual == null) return;
            _coinOffset = offset;
            _coinT = Random.value * 3f;
            _coin = new GameObject("Coin").transform;
            _coin.SetParent(_visual, false);
            _coin.localPosition = offset + Vector3.up * 0.5f;
            // 四角い金のコイン：濃い縁の板に、明るい面と縦の刻みを重ねる（ブロックの世界に合わせて丸くしない）。
            // 縁を濃くして、黄色い足場や明るい空の上でも形が読めるようにする。厚みがあるので横向きでも消えない
            mats.Box("Rim", _coin, Vector3.zero, new Vector3(0.46f, 0.46f, 0.14f), CoinRim);
            mats.Box("Face", _coin, Vector3.zero, new Vector3(0.32f, 0.32f, 0.17f), CoinColor, false);
            mats.Box("Mark", _coin, Vector3.zero, new Vector3(0.09f, 0.2f, 0.2f), CoinLight, false);
        }

        /// <summary>コインを target（ワールド座標）のほうへ、横に maxStep だけ近づける（吸い寄せ）。</summary>
        public void PullCoin(Vector3 target, float maxStep)
        {
            if (_coin == null) return;
            var want = target - TopCenter;
            want.y = _coinOffset.y;
            _coinOffset = Vector3.MoveTowards(_coinOffset, want, maxStep);
        }

        /// <summary>コインを取る（取れたら true）。</summary>
        public bool TakeCoin()
        {
            if (_coin == null) return false;
            Destroy(_coin.gameObject);
            _coin = null;
            return true;
        }

        public void HideCenterMark()
        {
            if (_mark != null) Destroy(_mark.gameObject);
            _mark = null;
        }

        /// <summary>新しく出てきた足場を、上から「ストン」と落として見せる。</summary>
        public void PlayAppear(float height = 2.2f) => _appear.Value = height;

        public bool Contains(Vector3 point) => JumpMath.IsOnTop(point, TopCenter, Size);

        /// <summary>溜めている間、毎フレーム呼ぶ。押した瞬間に少し沈み、そこからだんだんゆっくり沈む。</summary>
        public void SetPress(float charge01)
        {
            _held = true;
            _squishTarget = JumpMath.PressCurve(charge01, _config.pressInstantDip);
        }

        /// <summary>踏み切った瞬間：押さえが外れて、ばねが一気に戻る（行き過ぎて少し上まで跳ね上がる）。</summary>
        public void Release()
        {
            _held = false;
            _squishTarget = 0f;
            _squish.Velocity -= _config.releaseKick;
        }

        /// <summary>着地の衝撃で沈む。strength は沈む勢い。</summary>
        public void Hit(float strength) => _squish.Velocity += strength;

        /// <summary>
        /// 着地すると天面に色がつき、ぽんと膨らむ。色はそのまま残る。
        /// 普通の着地は淡い色、「ぴったり」は濃い色で強く膨らむ。
        /// </summary>
        public void LightUp(Material lit, float pop)
        {
            if (_topRenderer != null) _topRenderer.sharedMaterial = lit;
            _pop.Velocity += pop;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (_held) _squish.Step(_squishTarget, 520f, 24f, dt);   // 指に押されている：ぐっと沈んでそこで粘る
            else _squish.Step(0f, 420f, 9f, dt);                   // 離された：勢いよく戻って何度か揺れる
            _appear.Step(0f, 260f, 15f, dt);
            _pop.Step(0f, 380f, 11f, dt);

            float s = _squish.Value;
            if (_visual != null)
                _visual.localPosition = new Vector3(0f, -s * _config.platformPress + _appear.Value, 0f);

            if (_top != null)
            {
                // 押されると天面は薄く・横に広く、伸び上がると細く・厚くなる（ゴムのような体積感）
                float wide = 1f + s * _config.platformBulge + _pop.Value;
                float thick = Mathf.Clamp(1f - s * 0.25f, 0.6f, 1.4f);
                _top.localScale = new Vector3(_topBase.x * wide, _topBase.y * thick, _topBase.z * wide);
                _top.localPosition = new Vector3(0f, -_topBase.y * thick * 0.5f, 0f); // 天面の高さは保つ
            }

            if (_coin != null)
            {
                _coinT += dt;
                // くるくる回すと横向きの瞬間に細い線になって見落とすので、いつもカメラの方を向けて、左右に少し揺らすだけにする
                var cam = Camera.main;
                float face = 0f;
                if (cam != null) { var f = -cam.transform.forward; face = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; }
                if (IsFly)
                {
                    // ハエ：ぶんぶん小さく飛び回り、羽を速くはばたかせる
                    var buzz = new Vector3(Mathf.Sin(_coinT * 7f) * 0.12f, 0.45f + Mathf.Sin(_coinT * 11f) * 0.07f, Mathf.Cos(_coinT * 5f) * 0.12f);
                    _coin.localPosition = _coinOffset + buzz;
                    _coin.rotation = Quaternion.Euler(0f, _coinT * 140f, 0f);
                    float flap = 35f * Mathf.Sin(_coinT * 60f);
                    _wingL.localRotation = Quaternion.Euler(0f, 0f, flap);
                    _wingR.localRotation = Quaternion.Euler(0f, 0f, -flap);
                }
                else
                {
                    _coin.rotation = Quaternion.Euler(0f, face + 28f * Mathf.Sin(_coinT * 2.4f), 0f);
                    _coin.localPosition = _coinOffset + Vector3.up * (0.5f + 0.06f * Mathf.Sin(_coinT * 3f));
                }
            }

            if (_mark != null)
            {
                // 足場が落ちてきてから、ぽんと出て、そのあとはゆっくり脈打つ
                _markT += dt;
                float k = Mathf.Clamp01((_markT - 0.3f) / 0.18f);
                float pop = k < 1f ? k * (1f + 0.4f * Mathf.Sin(k * Mathf.PI)) : 1f + 0.08f * Mathf.Sin((_markT - 0.48f) * 4f);
                _mark.localScale = new Vector3(_markSize * pop, 0.03f, _markSize * pop);
            }
        }
    }
}
