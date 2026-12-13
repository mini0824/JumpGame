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
        /// <summary>着地で天面につく色。足場の本体とちがう色にして、塗られても物の形（カップなど）が読めるようにする。</summary>
        public Color PaintColor { get; set; }

        /// <summary>見た目の天面が、本来の高さからどれだけ上下しているか。上に乗っているキャラを一緒に動かすのに使う。</summary>
        public float SurfaceOffset => _visual == null ? 0f : _visual.localPosition.y;

        GameConfig _config;
        Transform _visual, _top;
        MeshRenderer _topRenderer;
        int _paintSlot;        // 着地で色が変わるマテリアルの番号（モデルの「Paint」）
        Vector3 _topBase;

        // 縮み具合（0 = 元の形、1 = いちばん沈んだ形、マイナス = 伸び上がった形）
        Spring _squish;
        float _squishTarget;
        bool _held;            // 押されている間は粘りのある動き、離したら弾む動き
        Spring _appear;        // 出てくるとき、上から落ちてきて弾む
        Spring _pop;           // 「ぴったり」で天面がぽんと膨らむ

        public void Init(Vector2 size, Transform visual, Transform top, MeshRenderer paint, int paintSlot, GameConfig config)
        {
            Size = size;
            _visual = visual;
            _top = top;
            _topBase = top.localScale;
            _topRenderer = paint;
            _paintSlot = paintSlot;
            _config = config;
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
            if (_topRenderer != null && _paintSlot >= 0)
            {
                var mats = _topRenderer.sharedMaterials;
                mats[_paintSlot] = lit;
                _topRenderer.sharedMaterials = mats;
            }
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
                // 押されると物全体が低く・横に広く、伸び上がると細く・高くなる（ゴムのような体積感）
                float wide = 1f + s * _config.platformBulge + _pop.Value;
                float thick = Mathf.Clamp(1f - s * 0.12f, 0.8f, 1.2f);
                // モデルの原点は天面の中心なので、縦に潰しても天面の高さは変わらない（下側が縮む）
                _top.localScale = new Vector3(_topBase.x * wide, _topBase.y * thick, _topBase.z * wide);
            }
        }
    }
}
