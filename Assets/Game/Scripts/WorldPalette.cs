using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 1つの世界の配色。描き方のルール（影の色・光の向きなど）は共通で、色だけを世界ごとに差し替える。
    /// </summary>
    [CreateAssetMenu(menuName = "JumpGame/World Palette", fileName = "Palette")]
    public class WorldPalette : ScriptableObject
    {
        public string displayName = "Palette";

        [Header("地面と足場")]
        public Color background = Color.white;
        public Color ground = Color.gray;
        public Color platformTop = Color.white;
        [Tooltip("足場の側面の色。隣り合う足場は違う色になるよう順に使う")]
        public Color[] platformSides = { Color.red, Color.yellow, Color.blue };

        [Header("キャラクター")]
        public Color body = Color.yellow;
        public Color accent = Color.red;
        public Color eye = new Color(0.11f, 0.10f, 0.15f);

        [Header("光（影の色は環境光の『地面側』で決まる）")]
        public Color sun = new Color(1f, 0.95f, 0.85f);
        public float sunIntensity = 1.15f;
        public Color ambientSky = Color.white;
        public Color ambientEquator = Color.gray;
        public Color ambientGround = Color.gray;
    }
}
