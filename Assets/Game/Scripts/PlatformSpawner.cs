using System.Collections.Generic;
using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 足場を1つずつ自動で作る。次の足場は「前（+Z）」か「右（+X）」のどちらかに、
    /// 大きさとすき間をランダムにして置く。古い足場は後ろから順に消す。
    /// </summary>
    public class PlatformSpawner : MonoBehaviour
    {
        GameConfig _config;
        WorldPalette _palette;
        MaterialCache _mats;
        readonly List<Platform> _alive = new List<Platform>();
        int _lastSide = -1;
        int _count;
        int _spawned; // 最初の足場から数えて何個目か（難易度に使う）

        const float TopThickness = 0.28f;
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

        /// <summary>好きな場所に足場を1つ置く（捕食者の寝床など）。</summary>
        /// <summary>
        /// 足場の大きさは段階で解禁する。序盤は距離で難しくし、小さい足場は後半から。
        /// n = やさしい区間のあとに出した数。
        /// </summary>
        /// <summary>true のあいだ、新しいコインをハエにする（うんちのとき）。</summary>
        public bool Flies;

        /// <summary>今ある足場のコインを、まとめてハエにする。</summary>
        public void MakeFlies()
        {
            Flies = true;
            foreach (var p in _alive) if (p != null) p.SetFly(_mats, true);
        }

        float PickSize(int n)
        {
            var c = _config;
            if (n >= c.sizeTinyFrom && Random.value < Mathf.Lerp(0.08f, c.tinyChanceMax, JumpMath.Difficulty(n - c.sizeTinyFrom, 30)))
                return Random.Range(c.platformSizeMinTiny, c.platformSizeMaxTiny);
            if (n >= c.sizeHardFrom && Random.value < Mathf.Lerp(0.2f, 0.6f, JumpMath.Difficulty(n - c.sizeHardFrom, 30)))
                return Random.Range(c.platformSizeMinHard, c.platformSizeMaxHard);
            if (n < c.sizeSmallFrom) return Random.Range(1.2f, 1.7f);
            return Random.Range(c.platformSizeMin, c.platformSizeMax);
        }

        public Platform SpawnAt(Vector3 topCenter, Vector2 size) => Create(topCenter, size);

        /// <summary>from の次の足場を作る。</summary>
        public Platform SpawnNext(Platform from)
        {
            _spawned++;
            var dir = Random.value < 0.5f ? Vector3.forward : Vector3.right;

            // 難しさのカーブ：
            //  ・最初の数個は、大きくて近い足場だけ（遊び始めにすぐ落ちて、やめてしまわないように）
            //  ・そのあとは「小さい足場」「遠い足場」が出る確率を、進むほど上げていく
            //    （確率なので、後半でもときどき簡単な足場が混ざり、毎回ちがう流れになる）
            //  ・一定の間隔で「ひと休み」の大きな足場を挟む（緊張とゆるみの波）
            bool easy = _spawned <= _config.easyStartCount;
            bool breather = !easy && _config.breatherEvery > 0 && _spawned % _config.breatherEvery == 0;
            float d = JumpMath.Difficulty(_spawned - _config.easyStartCount, _config.difficultyRampCount);
            float hardChance = Mathf.Lerp(_config.hardChanceStart, _config.hardChanceEnd, d);
            float size, gap;
            if (easy)
            {
                size = Random.Range(1.5f, 1.9f);
                gap = Random.Range(_config.gapMin, _config.gapMin + 1f);
            }
            else if (breather)
            {
                size = _config.breatherSize;
                gap = Random.Range(_config.gapMin, _config.gapFarMin);
            }
            else
            {
                size = PickSize(_spawned - _config.easyStartCount);
                // 小さい足場は遠くに置かない（小さい＋遠いの重ねがけは理不尽になりやすい）
                bool small = size < _config.platformSizeMin;
                gap = !small && Random.value < hardChance
                    ? Random.Range(_config.gapFarMin, _config.gapMaxHard)
                    : Random.Range(_config.gapMin, _config.gapMax);
            }
            var sz = new Vector2(size, size);
            // 中心どうしの距離 = 前の足場の半分 + すき間 + 新しい足場の半分
            float halfFrom = dir == Vector3.right ? from.Size.x * 0.5f : from.Size.y * 0.5f;
            var pos = from.TopCenter + dir * (halfFrom + gap + size * 0.5f);
            pos.y = _config.topY;
            var p = Create(pos, sz);
            p.PlayAppear();
            // コインは真ん中から少し外して、跳ぶ向きの手前か奥に置く。うんちのときはハエになる
            if (!easy && !breather && Random.value < _config.coinChance)
            {
                float edge = Mathf.Min(p.Size.x, p.Size.y) * 0.5f * _config.coinEdge;
                p.AddCoin(_mats, dir * (Random.value < 0.5f ? edge : -edge));
                if (Flies) p.SetFly(_mats, true);
            }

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

            // 柱の上端は天面の板の中に少し食い込ませておく（押されて板が薄くなっても、すき間が見えないように）
            float columnTop = -TopThickness * 0.4f;
            float columnHeight = columnTop - _config.groundY;
            _mats.Box("Column", visual, new Vector3(0f, columnTop - columnHeight * 0.5f, 0f),
                new Vector3(size.x, columnHeight, size.y), _palette.platformSides[side]);
            var top = _mats.Box("Top", visual, new Vector3(0f, -TopThickness * 0.5f, 0f),
                new Vector3(size.x + TopOverhang, TopThickness, size.y + TopOverhang), _palette.platformTop);

            var p = root.gameObject.AddComponent<Platform>();
            // 判定は見た目の天面（はみ出し込み）に合わせる
            p.Init(size + new Vector2(TopOverhang, TopOverhang), visual, top.transform, _config);
            p.SideColor = _palette.platformSides[side];
            _alive.Add(p);
            return p;
        }
    }
}
