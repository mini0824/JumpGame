using System.Collections.Generic;
using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 足場を1つずつ自動で作る。次の足場は「前（+Z）」か「右（+X）」のどちらかに、
    /// 大きさとすき間をランダムにして置く。見た目はピクニックの物（PicnicProps）。古い足場は後ろから順に消す。
    /// </summary>
    public class PlatformSpawner : MonoBehaviour
    {
        GameConfig _config;
        WorldPalette _palette;
        MaterialCache _mats;
        readonly List<Platform> _alive = new List<Platform>();
        int _lastSide = -1;
        int _lastKind = -1;

        /// <summary>足場のまわりに草花や木を置く係（なくても動く）。</summary>
        public Meadow Meadow { get; set; }
        int _count;
        int _spawned; // 最初の足場から数えて何個目か（難易度に使う）

        const float TopOverhang = 0.12f;

        public void Init(GameConfig config, WorldPalette palette, MaterialCache mats)
        {
            _config = config;
            _palette = palette;
            _mats = mats;
        }

        public Platform SpawnFirst()
        {
            return Create(new Vector3(0f, _config.topY, 0f), new Vector2(2.2f, 2.2f));
        }

        /// <summary>from の次の足場を作る。</summary>
        public Platform SpawnNext(Platform from)
        {
            _spawned++;
            var dir = Random.value < 0.5f ? Vector3.forward : Vector3.right;

            // 進むほど足場は小さく、すき間は広くなる。ただし一定の間隔で「ひと休み」の大きな足場を挟む
            // （ずっと難しいだけだと疲れるので、緊張とゆるみの波をつくる）
            float d = JumpMath.Difficulty(_spawned, _config.difficultyRampCount);
            bool breather = _config.breatherEvery > 0 && _spawned % _config.breatherEvery == 0;
            float sizeMin = Mathf.Lerp(_config.platformSizeMin, _config.platformSizeMinHard, d);
            float sizeMax = Mathf.Lerp(_config.platformSizeMax, _config.platformSizeMaxHard, d);
            float gapMax = Mathf.Lerp(_config.gapMax, _config.gapMaxHard, d);
            float size = breather ? _config.platformSizeMax : Random.Range(sizeMin, sizeMax);
            var sz = new Vector2(size, size);
            // 中心どうしの距離 = 前の足場の半分 + すき間 + 新しい足場の半分
            float halfFrom = dir == Vector3.right ? from.Size.x * 0.5f : from.Size.y * 0.5f;
            float gap = breather ? _config.gapMin : Random.Range(_config.gapMin, gapMax);
            var pos = from.TopCenter + dir * (halfFrom + gap + size * 0.5f);
            pos.y = _config.topY;
            var p = Create(pos, sz);
            p.PlayAppear();

            while (_alive.Count > _config.keepPlatforms)
            {
                Destroy(_alive[0].gameObject);
                _alive.RemoveAt(0);
            }
            return p;
        }

        Platform Create(Vector3 topCenter, Vector2 size)
        {
            var root = new GameObject($"Platform_{_count++}").transform;
            root.SetParent(transform, false);
            root.position = topCenter;
            var visual = new GameObject("Visual").transform;
            visual.SetParent(root, false);

            // 側面の色は、直前と同じ色にならないように選ぶ
            int side;
            do { side = Random.Range(0, _palette.platformSides.Length); }
            while (_palette.platformSides.Length > 1 && side == _lastSide);
            _lastSide = side;

            // ピクニックの物の種類も、直前と同じにならないように選ぶ
            int kind;
            do { kind = Random.Range(0, PicnicProps.KindCount); }
            while (kind == _lastKind);
            _lastKind = kind;

            float s = size.x + TopOverhang; // 天面の一辺（当たり判定と同じ）
            var built = PicnicProps.Build((PicnicProps.Kind)kind, visual, s, _palette.platformSides[side], _mats);

            var p = root.gameObject.AddComponent<Platform>();
            p.Init(new Vector2(s, s), visual, built.Model, built.Renderer, built.PaintSlot, _config);
            if (Meadow != null) Meadow.Decorate(root, topCenter, s);
            p.PaintColor = _palette.platformSides[(side + 1) % _palette.platformSides.Length];
            _alive.Add(p);
            return p;
        }
    }
}
