using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 斜め上から見下ろすカメラ。「今いる足場」と「次の足場」の真ん中を、なめらかに追いかける。
    /// 画角を狭く・距離を遠くして、模型を覗き込むような、奥行きの歪みが少ない見え方にしている。
    /// 手ごたえの演出として、溜めるほど少しズームし、着地の衝撃で小さく揺れる。
    /// </summary>
    public class CameraRig : MonoBehaviour
    {
        GameConfig _config;
        Camera _cam;
        Vector3 _focus, _focusTarget, _velocity;

        float _zoomTarget;
        Spring _zoom;   // 画角を狭める割合
        Spring _shake;  // 上下の揺れ

        public Camera Camera => _cam;

        public void Init(GameConfig config, Camera cam)
        {
            _config = config;
            _cam = cam;
            _cam.fieldOfView = config.cameraFov;
            _cam.transform.rotation = Quaternion.Euler(config.cameraPitch, config.cameraYaw, 0f);
        }

        public void SetTarget(Vector3 a, Vector3 b, bool snap = false)
        {
            _focusTarget = (a + b) * 0.5f;
            if (snap) { _focus = _focusTarget; _velocity = Vector3.zero; Place(); }
        }

        /// <summary>溜めの割合（0〜1）。溜めるほどわずかに寄って、離すとふわっと戻る。</summary>
        public void SetCharge(float charge01) => _zoomTarget = Mathf.Clamp01(charge01) * _config.cameraChargeZoom;

        /// <summary>着地の衝撃。amount が大きいほど強く揺れる（下へ沈んでから戻る）。</summary>
        public void Kick(float amount) => _shake.Velocity -= amount;

        void LateUpdate()
        {
            if (_config == null) return;
            float dt = Time.deltaTime;
            _focus = Vector3.SmoothDamp(_focus, _focusTarget, ref _velocity, _config.cameraSmoothTime);
            // 寄るときはじわっと、戻るときは少し行き過ぎて「ふわっ」と
            _zoom.Step(_zoomTarget, 160f, _zoomTarget > 0f ? 26f : 12f, dt);
            _shake.Step(0f, 520f, 16f, dt);
            _cam.fieldOfView = _config.cameraFov * (1f - _zoom.Value);
            Place();
        }

        void Place()
        {
            var t = _cam.transform;
            // 縦長画面で、キャラが画面の下寄りに来るよう、注目点を少し奥へずらす
            var lookAt = _focus + new Vector3(t.forward.x, 0f, t.forward.z).normalized * 0.6f;
            t.position = lookAt - t.forward * _config.cameraDistance + Vector3.up * _shake.Value;
        }
    }
}
