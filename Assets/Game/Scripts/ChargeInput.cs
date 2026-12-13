using UnityEngine;
using UnityEngine.InputSystem;

namespace JumpGame
{
    /// <summary>
    /// 「押している／押した瞬間／離した瞬間」だけを返す入力係。
    /// スマホのタッチ・マウス・スペースキーをまとめて扱う（Pointer はタッチとマウスの両方を含む）。
    /// ほかのスクリプトより先に更新して、同じフレームの値をみんなが同じように読めるようにする。
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class ChargeInput : MonoBehaviour
    {
        public bool IsHeld { get; private set; }
        public bool PressedThisFrame { get; private set; }
        public bool ReleasedThisFrame { get; private set; }

        /// <summary>自動テスト用：true の間は「押しっぱなし」として扱う。</summary>
        public bool SimulatedHold { get; set; }

        void Update()
        {
            bool held = SimulatedHold
                     || (Pointer.current != null && Pointer.current.press.isPressed)
                     || (Keyboard.current != null && Keyboard.current.spaceKey.isPressed);
            PressedThisFrame = held && !IsHeld;
            ReleasedThisFrame = !held && IsHeld;
            IsHeld = held;
        }
    }
}
