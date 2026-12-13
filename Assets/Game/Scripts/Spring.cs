namespace JumpGame
{
    /// <summary>
    /// ばねの動き（行き過ぎて、揺れながら戻る）を計算する小さな部品。
    /// 着地で足場が「ボヨン」と弾む、キャラが潰れて戻る、などに使う。
    /// 加速度 = −硬さ×(今の値−目標) − 減衰×速度
    /// </summary>
    public struct Spring
    {
        public float Value;
        public float Velocity;

        public void Step(float target, float stiffness, float damping, float dt)
        {
            // フレームが重いときも暴れないよう、細かく分けて計算する
            const float maxStep = 1f / 120f;
            while (dt > 0f)
            {
                float h = dt < maxStep ? dt : maxStep;
                float accel = -stiffness * (Value - target) - damping * Velocity;
                Velocity += accel * h;
                Value += Velocity * h;
                dt -= h;
            }
        }
    }
}
