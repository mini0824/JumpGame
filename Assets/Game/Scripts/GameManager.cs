using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace JumpGame
{
    /// <summary>
    /// ゲーム全体の進行役。各係（足場・キャラ・カメラ・音・画面表示）を組み立てて、
    /// キャラから届く「着地した」「落ちた」の知らせに応じて、スコアと次の足場を用意する。
    /// 各係はおたがいを直接知らず、GameManager だけがつなぐ（入れ替え・テストがしやすい）。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public enum Phase { Ready, Playing, Over }

        [SerializeField] GameConfig config;
        [Tooltip("1・2・3キーで切り替えて、動いている状態で配色を比べる")]
        [SerializeField] WorldPalette[] palettes;
        [SerializeField] Material baseMaterial;
        [SerializeField] Light sun;
        [SerializeField] Camera cam;

        // シーンを読み直しても、選んだ配色は覚えておく
        static int s_paletteIndex;
        const string BestKey = "best_score";

        public Phase CurrentPhase { get; private set; } = Phase.Ready;
        public int Score { get; private set; }
        public PlayerController Player => _player;

        WorldPalette _palette;
        MaterialCache _mats;
        PlatformSpawner _spawner;
        PlayerController _player;
        CameraRig _rig;
        SynthSfx _sfx;
        Hud _hud;
        Fx _fx;
        Platform _current, _next;
        int _perfectStreak;
        float _overTime;

        void Start()
        {
            Time.timeScale = 1f; // 一瞬止める演出の途中でやり直しても、止まったままにならないように
            _palette = palettes[Mathf.Clamp(s_paletteIndex, 0, palettes.Length - 1)];
            _mats = new MaterialCache(baseMaterial);
            ApplyEnvironment();

            _rig = cam.gameObject.AddComponent<CameraRig>();
            _rig.Init(config, cam);
            _sfx = gameObject.AddComponent<SynthSfx>();
            _hud = gameObject.AddComponent<Hud>();
            _hud.Init(_palette.eye);
            _hud.SetMessage("HOLD  &  RELEASE");
#if UNITY_EDITOR
            _hud.SetHint(HintText());          // 開発中だけ、配色の切り替えキーを表示
#else
            _hud.SetHint("R : retry     Esc : quit");
#endif
            _fx = new GameObject("Fx").AddComponent<Fx>();
            _fx.Init(_mats);

            _spawner = new GameObject("Platforms").AddComponent<PlatformSpawner>();
            _spawner.Init(config, _palette, _mats);
            _current = _spawner.SpawnFirst();
            _next = _spawner.SpawnNext(_current);

            var input = gameObject.AddComponent<ChargeInput>();
            _player = new GameObject("Player").AddComponent<PlayerController>();
            _player.transform.position = _current.TopCenter;
            _player.Init(config, input, _palette, _mats, cam);
            _player.SetPlatforms(_current, _next);
            _player.ChargeStarted += OnChargeStarted;
            _player.Jumped += OnJumped;
            _player.Landed += OnLanded;
            _player.Fell += OnFell;

            _rig.SetTarget(_current.TopCenter, _next.TopCenter, snap: true);
        }

        void ApplyEnvironment()
        {
            cam.backgroundColor = _palette.background;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = _palette.ambientSky;
            RenderSettings.ambientEquatorColor = _palette.ambientEquator;
            RenderSettings.ambientGroundColor = _palette.ambientGround;
            sun.color = _palette.sun;
            sun.intensity = _palette.sunIntensity;

            // 地面（足場の下に広がる面）
            // 地面＝ピクニックのレジャーシート（ギンガムチェック）
            var ground = _mats.Box("Ground", transform, new Vector3(0f, config.groundY - 0.5f, 0f), new Vector3(2000f, 1f, 2000f), Color.white, false);
            var mat = new Material(baseMaterial) { name = "Mat_Gingham" };
            mat.SetColor("_BaseColor", Color.white);
            mat.SetTexture("_BaseMap", GinghamTexture(_palette.ground, _palette.background));
            mat.SetTextureScale("_BaseMap", new Vector2(1000f, 1000f)); // 1マス＝1（マシュマロより少し大きい）
            ground.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        /// <summary>
        /// ギンガムチェックを4×4ピクセルで作る。縦と横の帯が重なる所が一番濃く、片方だけの所が中間、どちらもない所が淡い。
        /// 点で拡大（Point）するので、ぼやけず、ブロックの世界に合うくっきりした格子になる。
        /// </summary>
        static Texture2D GinghamTexture(Color dark, Color light)
        {
            dark = Color.Lerp(dark, light, 0.3f);           // 地面が主役にならないよう、濃さは控えめに
            var mid = Color.Lerp(dark, light, 0.5f);
            var pale = Color.Lerp(dark, light, 0.85f);
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                name = "Gingham",
            };
            for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
            {
                bool bx = x < 2, by = y < 2;
                tex.SetPixel(x, y, bx && by ? dark : (bx || by ? mid : pale));
            }
            tex.Apply();
            return tex;
        }

        string HintText()
        {
            string s = "";
            for (int i = 0; i < palettes.Length; i++)
                s += (i == s_paletteIndex ? $"[{i + 1} {palettes[i].displayName}]" : $" {i + 1} {palettes[i].displayName} ") + "   ";
            return s + "R: retry";
        }

        void Update()
        {
            if (_player == null) return; // 準備に失敗したとき、毎フレームエラーを出し続けないように
            var kb = Keyboard.current;
            if (kb != null)
            {
                for (int i = 0; i < palettes.Length && i < 9; i++)
                    if (kb[Key.Digit1 + i].wasPressedThisFrame) { s_paletteIndex = i; Restart(); return; }
                if (kb.rKey.wasPressedThisFrame) { Restart(); return; }
                if (kb.escapeKey.wasPressedThisFrame) Application.Quit(); // 書き出したPC版を閉じる
            }

            if (_player.Current == PlayerController.State.Charging)
            {
                _sfx.UpdateCharge(_player.Charge01);
                _rig.SetCharge(_player.Charge01);
            }

            // 終了後、少し待ってからタップでやり直し（落ちた瞬間の連打で即リトライしないように）
            if (CurrentPhase == Phase.Over)
            {
                _overTime += Time.deltaTime;
                bool tapped = (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
                           || (kb != null && kb.spaceKey.wasPressedThisFrame);
                if (_overTime > 0.7f && tapped) Restart();
            }
        }

        void OnChargeStarted()
        {
            BeginPlaying();
            _sfx.Press();
            _sfx.StartCharge();
        }

        void OnJumped()
        {
            BeginPlaying();
            _rig.SetCharge(0f);
            _sfx.Jump();
        }

        void BeginPlaying()
        {
            if (CurrentPhase != Phase.Ready) return;
            CurrentPhase = Phase.Playing;
            _hud.SetMessage("");
        }

        void OnLanded(Platform p, bool isNew, bool perfect, float error)
        {
            var at = _player.transform.position;
            _fx.Dust(at, Color.Lerp(_palette.platformTop, _palette.ground, 0.45f), perfect ? 8 : 6);
            if (!isNew)
            {
                _rig.Kick(0.6f);
                _sfx.Land(0, false);
                return;
            }

            // 普通の着地は1点。「ぴったり」は連続するほど 2, 4, 6… と増える
            // （※この増え方は跳一跳と同じなので、グルーヴを入れるときに独自の形に変える予定）
            if (perfect)
            {
                _perfectStreak++;
                int gain = 2 * _perfectStreak;
                Score += gain;
                _hud.Popup(_perfectStreak > 1 ? $"PERFECT x{_perfectStreak}  +{gain}" : $"PERFECT  +{gain}");
                PlayPerfect(p, at);
            }
            else
            {
                _perfectStreak = 0;
                Score += 1;
                _rig.Kick(0.8f);
                // 普通の着地でも天面に淡く色がつく（乗った足跡が道に残る）
                p.LightUp(_mats.Get(Color.Lerp(p.PaintColor, Color.white, 0.45f)), 1.2f);
            }            _hud.SetScore(Score);
            _sfx.Land(_perfectStreak, perfect);

            _current = p;
            _next = _spawner.SpawnNext(_current);
            _player.SetPlatforms(_current, _next);
            _rig.SetTarget(_current.TopCenter, _next.TopCenter);
        }

        /// <summary>
        /// 「ぴったり」の演出。①一瞬止まる（ヒットストップ）→ ②足場の天面が柱の色に光って膨らむ（色は残る）
        /// → ③ブロックの粒がはじける → ④カメラが沈む。連続するほど、粒・揺れ・止まる時間が大きくなる。
        /// </summary>
        void PlayPerfect(Platform p, Vector3 at)
        {
            int lv = Mathf.Min(_perfectStreak - 1, 4); // 0〜4
            var lit = Color.Lerp(p.PaintColor, Color.white, 0.12f);
            p.LightUp(_mats.Get(lit), 2.6f);
            _fx.Burst(at, new[] { lit, _palette.body, _palette.accent }, 8 + 3 * lv, 1f + 0.12f * lv);            _rig.Kick(1.6f + 0.35f * lv);
            float stop = Mathf.Min(config.hitStop + config.hitStopPerStreak * lv, config.hitStopMax);
            StartCoroutine(HitStop(stop));
        }

        /// <summary>ゲームの時間をほんの一瞬だけ止めて、着地の「重さ」を感じさせる。</summary>
        IEnumerator HitStop(float seconds)
        {
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(seconds);
            Time.timeScale = 1f;
        }

        void OnFell()
        {
            CurrentPhase = Phase.Over;
            _overTime = 0f;
            _sfx.StopCharge();
            _sfx.Fall();
            // 落ちた場所が見えるよう、カメラを「最後の足場」と「落ちた場所」の間へ
            var fallen = _player.transform.position;
            fallen.y = config.topY;
            _rig.SetTarget(_current.TopCenter, fallen);
            // 最高記録はPCの中に保存して、次に遊ぶときも覚えておく
            int best = Mathf.Max(Score, PlayerPrefs.GetInt(BestKey, 0));
            bool isNewBest = Score > 0 && Score >= best && Score > PlayerPrefs.GetInt(BestKey, 0);
            PlayerPrefs.SetInt(BestKey, best);
            PlayerPrefs.Save();
            _hud.SetMessage(isNewBest ? $"SCORE  {Score}\nNEW BEST!\n\nTAP TO RETRY"
                                      : $"SCORE  {Score}\nBEST  {best}\n\nTAP TO RETRY");
        }

        void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        /// <summary>テスト用：次の足場の中心へちょうど届く溜め秒数。</summary>
        public float PerfectChargeSeconds()
        {
            float d = JumpMath.CenterError(_player.transform.position, _next.TopCenter);
            return JumpMath.DistanceToCharge(d, config.minJumpDistance, config.distancePerSecond);
        }
    }
}
