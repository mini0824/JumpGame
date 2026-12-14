using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace JumpGame
{
    /// <summary>
    /// ゲーム全体の進行役。各係（足場・キャラ・捕食者・カメラ・音・画面表示）を組み立てて、
    /// キャラから届く「着地した」「落ちた」、捕食者から届く「着いた」の知らせに応じて進行を決める。
    /// 各係はおたがいを直接知らず、GameManager だけがつなぐ（入れ替え・テストがしやすい）。
    ///
    /// 流れ：タイトル → 遊ぶ（後ろから捕食者が追ってくる）→ 落ちる／食べられる → 結果画面
    /// 隠し要素：食べられると、うんちになって前の足場へ出される。終わったように見えるが、
    /// そのうんちを押すと、うんちのまま遊び続けられる（画面では何も説明しない）。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public enum Phase { Title, Playing, Over }

        [SerializeField] GameConfig config;
        [Tooltip("1・2・3キーで切り替えて、動いている状態で配色を比べる")]
        [SerializeField] WorldPalette[] palettes;
        [SerializeField] Material baseMaterial;
        [SerializeField] Light sun;
        [SerializeField] Camera cam;

        // シーンを読み直しても覚えておくこと（配色と、もう一度遊ぶときはタイトルを飛ばすか）
        static int s_paletteIndex;
        static bool s_skipTitle;
        const string BestKey = "best_score";
        const string CoinKey = "coins_total";
        int _coins, _coinsSaved;
        // 結果画面は1回のプレイで何度か出ることがある（うんちで続けたとき）ので、まだ貯めていない分だけ足す
        int _coinsBanked() { int n = _coins - _coinsSaved; _coinsSaved = _coins; return n; }
        /// <summary>撮影・確認用：ゲーム全体の速さ（ふだんは1）。一瞬止める演出の後は、この速さに戻す。</summary>
        public static float BaseTimeScale = 1f;

        public Phase CurrentPhase { get; private set; } = Phase.Title;
        public int Score { get; private set; }
        public PlayerController Player => _player;
        public Predator Hunter => _predator;
        public int Gap => _pIdx - _predator.Index;

        WorldPalette _palette;
        MaterialCache _mats;
        PlatformSpawner _spawner;
        PlayerController _player;
        Predator _predator;
        CameraRig _rig;
        SynthSfx _sfx;
        Hud _hud;
        Fx _fx;
        Platform _current, _next;

        // 通ってきた足場の並び（道）。キャラも捕食者も「道の何番目にいるか」で位置を数える
        readonly List<Platform> _path = new List<Platform>();
        int _pIdx;

        bool _chasing, _eating, _waking;
        bool _isPoop; // 隠し要素で、うんちのまま遊んでいる
        float _hopTimer;
        float _overTime;
        bool _poopChance;  // 結果画面で、うんちを触れば続きが遊べる間
        float _wobbleT;
        int _bestAtStart;

        // 結果画面に出す記録
        int _perfectStreak, _perfects, _bestStreak;

        static readonly Color PoopColor = new Color(0.56f, 0.36f, 0.22f);

        // ---------------------------------------------------------------- 空の色
        /// <summary>背景・地面・まわりの光の色の組み合わせ。足場とキャラの色はそのままで、空気の色だけが変わる。</summary>
        struct Sky
        {
            public Color bg, ground, ambSky, ambEq, ambGround;
            public Sky(Color bg, Color ground, Color ambSky, Color ambEq, Color ambGround)
            { this.bg = bg; this.ground = ground; this.ambSky = ambSky; this.ambEq = ambEq; this.ambGround = ambGround; }
            public static Sky Lerp(Sky a, Sky b, float t) => new Sky(Color.Lerp(a.bg, b.bg, t), Color.Lerp(a.ground, b.ground, t),
                Color.Lerp(a.ambSky, b.ambSky, t), Color.Lerp(a.ambEq, b.ambEq, t), Color.Lerp(a.ambGround, b.ambGround, t));
        }

        static readonly Sky[] Skies =
        {
            // ラベンダー
            new Sky(new Color(0.914f, 0.882f, 1f), new Color(0.714f, 0.647f, 0.933f), new Color(0.784f, 0.769f, 1f), new Color(0.902f, 0.835f, 0.918f), new Color(0.353f, 0.278f, 0.651f)),
            // ピーチ
            new Sky(new Color(1f, 0.905f, 0.80f), new Color(0.98f, 0.76f, 0.62f), new Color(1f, 0.86f, 0.80f), new Color(1f, 0.88f, 0.82f), new Color(0.66f, 0.36f, 0.40f)),
            // 空色
            new Sky(new Color(0.80f, 0.89f, 1f), new Color(0.55f, 0.70f, 0.96f), new Color(0.80f, 0.88f, 1f), new Color(0.86f, 0.90f, 0.96f), new Color(0.30f, 0.38f, 0.70f)),
        };

        [Tooltip("この数だけ足場を進むごとに、空の色が次の色へ移り変わる")]
        public int skyEvery = 10;
        int _skyStart, _skyIndex;
        Sky _skyNow, _skyFrom;
        float _skyBlend = 1f;
        Material _groundMat;

        void Start()
        {
            Time.timeScale = 1f; // 一瞬止める演出の途中でやり直しても、止まったままにならないように
            _palette = palettes[Mathf.Clamp(s_paletteIndex, 0, palettes.Length - 1)];
            _bestAtStart = PlayerPrefs.GetInt(BestKey, 0);
            _mats = new MaterialCache(baseMaterial);
            ApplyEnvironment();

            _rig = cam.gameObject.AddComponent<CameraRig>();
            _rig.Init(config, cam);
            _sfx = gameObject.AddComponent<SynthSfx>();
            _hud = gameObject.AddComponent<Hud>();
            _hud.Init(_palette, Predator.Colors.Default(_palette), _skyNow.ground);
            _fx = new GameObject("Fx").AddComponent<Fx>();
            _fx.Init(_mats);

            // 足場：捕食者の寝床（ななめ手前）→ 最初の足場 → 次の足場
            _spawner = new GameObject("Platforms").AddComponent<PlatformSpawner>();
            _spawner.Init(config, _palette, _mats);
            var nest = _spawner.SpawnAt(new Vector3(-2.7f, config.topY, -2.7f), new Vector2(1.9f, 1.9f));
            _current = _spawner.SpawnFirst();
            _next = _spawner.SpawnNext(_current);
            _path.Add(nest);
            _path.Add(_current);
            _path.Add(_next);
            _pIdx = 1;

            var input = gameObject.AddComponent<ChargeInput>();
            _player = new GameObject("Player").AddComponent<PlayerController>();
            _player.transform.position = _current.TopCenter;
            _player.Init(config, input, _palette, _mats, cam);
            _player.SetPlatforms(_current, _next);
            _player.ChargeStarted += OnChargeStarted;
            _player.Jumped += OnJumped;
            _player.Landed += OnLanded;
            _player.Fell += OnFell;

            _predator = new GameObject("Predator").AddComponent<Predator>();
            _predator.Init(config, _mats, Predator.Colors.Default(_palette));
            _predator.PlaceAt(nest, 0);
            _predator.FaceToward(_current.TopCenter);
            _predator.Arrived += OnPredatorArrived;

            if (s_skipTitle)
            {
                // もう一度遊ぶときはタイトルを出さず、すぐ遊べるようにする
                _hud.HideTitle(instant: true);
                _hud.SetMessage("push  →  jump");
                _rig.SetTarget(_current.TopCenter, _next.TopCenter, snap: true);
            }
            else
            {
                _hud.ShowTitle(PlayerPrefs.GetInt(BestKey, 0), PlayerPrefs.GetInt(CoinKey, 0));
                // タイトルでは、寝ている捕食者・キャラ・次の足場がみんな見えるように
                _rig.SetTarget(Vector3.Lerp(nest.TopCenter, _current.TopCenter, 0.75f), _next.TopCenter, snap: true);
            }
#if UNITY_EDITOR
            _hud.SetHint(HintText());          // 開発中だけ、配色の切り替えキーを表示
#elif UNITY_WEBGL
            _hud.SetHint("");                  // ブラウザ版は Esc で閉じられないので出さない
#else
            _hud.SetHint("Esc : quit");
#endif
        }

        void ApplyEnvironment()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            sun.color = _palette.sun;
            sun.intensity = _palette.sunIntensity;

            // 地面（足場の下に広がる面）。色が移り変わるので、地面だけは専用のマテリアルにする
            var ground = _mats.Box("Ground", transform, new Vector3(0f, config.groundY - 0.5f, 0f), new Vector3(2000f, 1f, 2000f), _palette.ground, false);
            _groundMat = new Material(baseMaterial) { name = "Mat_Ground" };
            ground.GetComponent<MeshRenderer>().sharedMaterial = _groundMat;

            // 空の色は毎回ランダムな色から始まる
            _skyStart = _skyIndex = Random.Range(0, Skies.Length);
            ApplySky(Skies[_skyIndex]);
        }

        void ApplySky(Sky s)
        {
            _skyNow = s;
            cam.backgroundColor = s.bg;
            RenderSettings.ambientSkyColor = s.ambSky;
            RenderSettings.ambientEquatorColor = s.ambEq;
            RenderSettings.ambientGroundColor = s.ambGround;
            _groundMat.SetColor("_BaseColor", s.ground);
        }

        /// <summary>進むほど、空の色が次の色へ、ゆっくり移り変わる（同じ景色が続いて飽きないように）。</summary>
        void UpdateSky()
        {
            if (skyEvery <= 0) return;
            int target = (_skyStart + Mathf.Max(0, _pIdx - 1) / skyEvery) % Skies.Length;
            if (target != _skyIndex)
            {
                _skyIndex = target;
                _skyFrom = _skyNow;
                _skyBlend = 0f;
            }
            if (_skyBlend < 1f)
            {
                _skyBlend = Mathf.Min(1f, _skyBlend + Time.deltaTime / 3f);
                float e = _skyBlend * _skyBlend * (3f - 2f * _skyBlend);
                var to = Skies[_skyIndex];
                ApplySky(Sky.Lerp(_skyFrom, to, e));
                _skyNow = Sky.Lerp(_skyFrom, to, e);
            }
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

            if (CurrentPhase == Phase.Playing) { UpdateChase(); UpdateCoinMagnet(); }
            UpdateSwarm();
            UpdateSky();

            // 終了後、少し待ってからタップでやり直し（落ちた瞬間の連打で即リトライしないように）
            if (CurrentPhase == Phase.Over)
            {
                _overTime += Time.deltaTime;
                bool pointerTap = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
                bool tapped = pointerTap || (kb != null && kb.spaceKey.wasPressedThisFrame);
                if (_poopChance)
                {
                    // 隠し要素：結果画面の下で、うんちがぴょこっと跳ねて金色に光り、小さく「きらっ」と鳴る（文字では何も言わない）。
                    // うんちを触った人だけが、うんちのまま続きを遊べる。
                    // このときは RETRY ボタンを押したときだけやり直す（ほかの場所を押しても始まらないので、うんちに目が行く）
                    if (_player.PoopBeckon(Time.deltaTime))
                    {
                        _sfx.Sparkle();
                        _fx.Burst(_player.transform.position + Vector3.up * 0.5f,
                            new[] { Color.white, Platform.CoinLight, Platform.CoinColor }, 7, 0.55f);
                    }
                    if (pointerTap && _overTime > 0.4f && TouchesPoop(Pointer.current.position.ReadValue()))
                    {
                        _player.PoopBeckonStop();
                        StartCoroutine(ContinueAsPoop());
                        return;
                    }
                    bool retry = (kb != null && kb.spaceKey.wasPressedThisFrame) ||
                                 (pointerTap && _hud.RetryContains(Pointer.current.position.ReadValue()));
                    if (_overTime > 1.0f && retry) Restart();
                }
                else if (_overTime > 1.0f && tapped) Restart();
            }
        }

        // ---------------------------------------------------------------- 捕食者の追いかけ

        /// <summary>
        /// 捕食者は一定の間隔で、道を1つずつ跳んでくる。キャラが止まって考え込むほど追いつかれる。
        /// 離れすぎたら急いで跳んで、いつも数マス後ろにいる（緊張が切れないように）。
        /// </summary>
        float _standT; // 足場に立っている（溜めている間も含む）時間

        void UpdateChase()
        {
            _standT = PlayerIsCatchable() ? _standT + Time.deltaTime : 0f;
            if (!_chasing || _eating) return;

            // すぐ後ろまで来ているのに、キャラが乗っている足場に戻ってきた → 食べる
            if (!_predator.IsMoving && Gap <= 0 && PlayerIsCatchable()) { Catch(); return; }

            _hud.SetDanger(4 - Gap);
            if (_predator.Current == Predator.State.Sleeping || _predator.Current == Predator.State.Busy) return;
            // 跳んでいる最中も時計は進める（止めると、跳ぶ時間のぶん実際の歩みが遅くなってしまう）
            _hopTimer += Time.deltaTime;
            if (_predator.IsMoving || Gap <= 0) return;

            float d = JumpMath.Difficulty(_pIdx, config.difficultyRampCount);
            float interval = Gap > config.predatorMaxGap
                ? config.predatorCatchUpInterval
                : Mathf.Lerp(config.predatorHopInterval, config.predatorHopIntervalHard, d);
            // 迷っていると走ってくる。ただし1マス後ろまで来たら、いつもの速さに戻る
            if (_standT > RushTime() && Gap > 1)
                interval = Mathf.Min(interval, config.predatorRushInterval);
            if (_hopTimer < interval) return;

            int ti = _predator.Index + 1;
            var target = _path[ti];
            if (target == null) { _predator.PlaceAt(_path[_pIdx - 1], _pIdx - 1); return; } // 古い足場が消えていたら、すぐ後ろへ
            _hopTimer = 0f;
            // うんちの姿のときは、うんちの真上をめがけて跳ぶ（踏みつぶすため）
            _predator.HopTo(target, ti, _isPoop && ti == _pIdx ? _player.transform.position : (Vector3?)null);
        }

        /// <summary>コインを取る：点数・数・光の粒・音。着地で取ったときと、吸い寄せて取ったときの共通部分。</summary>
        void TakeCoin(Platform p)
        {
            var cpos = p.CoinPosition;
            bool fly = p.IsFly;
            p.TakeCoin();
            _coins++;
            Score += config.coinValue;
            _hud.SetCoins(_coins);
            if (fly)
            {
                _fx.Burst(cpos + Vector3.up * 0.45f, new[] { Platform.FlyColor, Color.white }, 8, 0.7f);
                _sfx.Buzz();
                AddSwarmFly(cpos + Vector3.up * 0.45f);
            }
            else
            {
                _fx.Burst(cpos + Vector3.up * 0.45f, new[] { Platform.CoinColor, Platform.CoinLight, Color.white }, 10, 0.9f);
                _sfx.Coin();
            }
        }

        /// <summary>
        /// コインの吸い寄せ：コインのある足場に立っていると、コインが少しずつ寄ってきて、触れたら取れる。
        /// 待てば取れるが、待つほど「迷っている」扱いになって、はらぺこが走ってくる。取るか、先へ跳ぶかを選ばせる。
        /// </summary>
        float _magnetT;
        void UpdateCoinMagnet()
        {
            if (_current == null || !_current.HasCoin || !PlayerIsCatchable()) { _magnetT = 0f; return; }
            _magnetT += Time.deltaTime;
            if (_magnetT < config.coinMagnetDelay) return;
            var at = _player.transform.position;
            float speed = config.coinMagnetSpeed * (1f + (_magnetT - config.coinMagnetDelay) * 1.5f);
            _current.PullCoin(at, speed * Time.deltaTime);
            var c = _current.CoinPosition;
            if (Vector2.Distance(new Vector2(at.x, at.z), new Vector2(c.x, c.z)) < config.coinRadius)
            {
                TakeCoin(_current);
                _hud.Popup(_isPoop ? "FLY" : "COIN", $"+{config.coinValue}");
                if (_hintShown) { _hud.SetMessage(""); _hintShown = false; }
                _hud.SetScore(Score);
            }
        }

        float RushTime() => PerfectChargeSeconds() + config.predatorPatience;


        bool PlayerIsCatchable() =>
            _player.Current == PlayerController.State.Idle || _player.Current == PlayerController.State.Charging;

        void OnPredatorArrived()
        {
            // 近いほど足音が大きい。真後ろに来たらカメラも少し揺れる
            // 足音とうなり声は、画面に見えるすぐ後ろに来たときだけ（見えない音は何の音かわからないので）
            int gap = Gap;
            if (gap <= 1)
            {
                _sfx.Stomp(0.5f);
                _rig.Kick(0.5f);
                if (Time.time - _lastGrowl > 5f) { _sfx.Growl(); _lastGrowl = Time.time; }
            }
            _hud.SetDanger(4 - gap);
            if (CurrentPhase == Phase.Playing && gap <= 0 && PlayerIsCatchable() && !_eating)
                Catch();
        }

        /// <summary>追いつかれた：ふつうは食べられる。うんちの姿のときは（食べずに）踏みつぶされる。</summary>
        float _lastGrowl = -99f;

        // ---------------------------------------------------------------- うんちにたかるハエ

        class SwarmFly { public Transform T, WingL, WingR; public float Angle, Speed, Height; }
        readonly System.Collections.Generic.List<SwarmFly> _swarm = new System.Collections.Generic.List<SwarmFly>();

        /// <summary>取ったハエは、うんちのまわりを回り続ける（取った数が目で見える）。</summary>
        void AddSwarmFly(Vector3 from)
        {
            if (_swarm.Count >= 6) return;
            var f = new SwarmFly { T = new GameObject("SwarmFly").transform, Angle = Random.value * 6.28f,
                                   Speed = Random.Range(2.2f, 3.4f) * (Random.value < 0.5f ? 1f : -1f), Height = Random.Range(0.45f, 0.9f) };
            Platform.BuildFly(_mats, f.T, out f.WingL, out f.WingR);
            f.T.position = from;
            f.T.localScale = Vector3.one * 1.1f;
            _swarm.Add(f);
        }

        void UpdateSwarm()
        {
            if (_swarm.Count == 0 || _player == null) return;
            float dt = Time.deltaTime;
            var c = _player.transform.position;
            foreach (var f in _swarm)
            {
                f.Angle += f.Speed * dt;
                var want = c + new Vector3(Mathf.Cos(f.Angle) * 0.62f, f.Height + 0.06f * Mathf.Sin(f.Angle * 3f), Mathf.Sin(f.Angle) * 0.62f);
                f.T.position = Vector3.Lerp(f.T.position, want, 1f - Mathf.Exp(-dt * 12f));
                f.T.rotation = Quaternion.Euler(0f, -f.Angle * Mathf.Rad2Deg * Mathf.Sign(f.Speed), 0f);
                float flap = 35f * Mathf.Sin(Time.time * 60f + f.Angle);
                f.WingL.localRotation = Quaternion.Euler(0f, 0f, flap);
                f.WingR.localRotation = Quaternion.Euler(0f, 0f, -flap);
            }
        }

        // ---------------------------------------------------------------- ヒント

        const string HintKey = "hint_magnet";
        const string HintMagnet = "WAIT...  THE COIN COMES TO YOU";

        /// <summary>はじめてコインのある足場に立ったとき、1回だけ「待つと寄ってくる」と教える。</summary>
        void MaybeHintMagnet(Platform p)
        {
            if (!p.HasCoin || PlayerPrefs.GetInt(HintKey, 0) == 1) return;
            PlayerPrefs.SetInt(HintKey, 1);
            _hud.SetMessage(HintMagnet);
            _hintShown = true;
        }
        bool _hintShown;

        void Catch() => StartCoroutine(_isPoop ? StompSequence() : EatSequence());

        IEnumerator WakePredator()
        {
            yield return new WaitForSeconds(config.predatorStartDelay * 0.4f);
            _predator.SetSleeping(false);
            _hud.Popup("RUN!");
            yield return new WaitForSeconds(config.predatorStartDelay * 0.6f);
            _chasing = true;
            _hopTimer = 0f;
        }

        /// <summary>
        /// 食べられる → お腹がゴロゴロ → うんちになって「次の足場」へ飛ばされる → 結果画面。
        /// ただし結果画面の下で、うんちはまだ生きている（触ると続きが遊べる隠し要素。ContinueAsPoop）。
        /// </summary>
        IEnumerator EatSequence()
        {
            _eating = true;
            _player.SetInputEnabled(false);
            _player.BeEaten();
            _sfx.StopCharge();
            _rig.SetCharge(0f);
            _predator.SetBusy(true);

            // ① 口を大きく開けて、吸い込む
            _predator.FaceToward(_player.transform.position + (_player.transform.position - _predator.transform.position).normalized * 0.01f);
            _predator.SetMouth(1f);
            yield return new WaitForSeconds(0.22f);
            var start = _player.transform.position;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.18f)
            {
                _player.transform.position = Vector3.Lerp(start, _predator.MouthPoint, t * t);
                _player.SetShrink(1f - 0.8f * t);
                yield return null;
            }
            _player.SetVisible(false);

            // ② ばくっ。もぐもぐ
            _predator.SetMouth(0f);
            _sfx.Chomp();
            _rig.Kick(1.4f);
            _fx.Burst(_predator.MouthPoint, new[] { _palette.body, _palette.accent }, 7, 0.7f);
            yield return new WaitForSeconds(0.15f);
            _predator.Chew(0.75f);
            _sfx.Munch();
            yield return new WaitForSeconds(0.3f);
            _sfx.Gulp();
            yield return new WaitForSeconds(0.5f);

            // ③ お腹がゴロゴロ → 次の足場におしりを向ける
            _predator.Shake(0.5f);
            _sfx.Rumble();
            yield return new WaitForSeconds(0.25f);
            _predator.FaceDirection(_predator.transform.position - _next.TopCenter);
            yield return new WaitForSeconds(0.35f);

            // ④ ぷりっ。うんちになって次の足場へ飛んでいく
            _predator.Squish(-7f);
            _sfx.Poop();
            _player.SetPoop(true);
            _player.SetShrink(1f);
            _player.SetVisible(true);
            var from = _predator.RearPoint;
            var to = _next.TopCenter;
            for (float t = 0f; t < 1f; t += Time.deltaTime / 0.62f)
            {
                _player.transform.position = JumpMath.ArcPoint(from, to, 2.6f, t);
                yield return null;
            }
            _player.transform.position = to;
            _player.Squish(-9f);
            _next.Hit(5f);
            _next.HideCenterMark();
            _fx.Dust(to, PoopColor, 8);
            _sfx.Fall(); // 「終わった」と思わせる音
            _perfectStreak = 0;
            AdvanceTo(_next);
            _player.PlaceOn(_current, _next);
            _predator.SetSleeping(true); // 満腹でひと休み
            _predator.SetMouth(0f);
            _eating = false;

            // ⑤ いったん「GAME OVER」を出す。でも、うんちは画面の下でまだ生きている
            yield return new WaitForSeconds(0.45f);
            GameOver(Hud.End.Eaten, poopChance: true);
        }

        /// <summary>
        /// 隠し要素：結果画面でうんちを触った → 結果画面が引っ込んで、うんちのまま続きが遊べる。
        /// 気づいた人へのごほうびは、音と粒だけ（文字では何も出さない）。
        /// </summary>
        IEnumerator ContinueAsPoop()
        {
            _poopChance = false;
            _isPoop = true;
            _spawner.MakeFlies();
            CurrentPhase = Phase.Playing;
            _hud.HideResult();
            _sfx.Revive();
            _player.Squish(-8f);
            _fx.Burst(_player.transform.position, new[] { PoopColor, _palette.body, _palette.accent }, 10, 0.8f);
            _rig.SetTarget(_current.TopCenter, _next.TopCenter);
            yield return new WaitForSeconds(0.25f);
            _player.SetInputEnabled(true);
            yield return new WaitForSeconds(config.predatorNap);
            if (CurrentPhase == Phase.Playing && !_eating)
            {
                _predator.SetSleeping(false);
                _chasing = true;
                _hopTimer = 0f;
            }
        }

        /// <summary>うんちの姿で追いつかれた：はらぺこが上から落ちてきて、ぺしゃんこ。今度こそおしまい。</summary>
        IEnumerator StompSequence()
        {
            _eating = true;
            _player.SetInputEnabled(false);
            _player.BeEaten(); // 動けなくする
            _sfx.StopCharge();
            _rig.SetCharge(0f);
            var at = _player.transform.position;

            // まだ真上にいなければ、うんちの真上へ高く跳ぶ
            var d = _predator.transform.position - at;
            d.y = 0f;
            if (d.magnitude > 0.25f)
            {
                _predator.HopTo(_current, _pIdx, at);
                yield return null;
                while (_predator.IsMoving) yield return null;
            }

            // ぺしゃっ
            _predator.SetBusy(true);
            _player.Flatten();
            _sfx.Stomp(0.9f);
            _sfx.Squish();
            _rig.Kick(2.2f);
            _fx.Burst(at, new[] { PoopColor, Color.Lerp(PoopColor, Color.black, 0.3f) }, 12, 1f);
            _predator.Squish(-6f);
            yield return new WaitForSeconds(0.5f);
            // ひょいっと1歩戻って、ぺしゃんこのうんちを見せる
            var back = _path[_pIdx - 1];
            if (back != null)
            {
                _predator.HopTo(back, _pIdx - 1);
                yield return null;
                while (_predator.IsMoving) yield return null;
                _predator.SetBusy(true);
                _predator.FaceToward(at);
            }
            yield return new WaitForSeconds(0.6f);
            GameOver(Hud.End.Stomped);
        }

        // ---------------------------------------------------------------- キャラから届く知らせ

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
            if (CurrentPhase != Phase.Title) return;
            CurrentPhase = Phase.Playing;
            _hud.HideTitle();
            _hud.SetMessage("");
            _rig.SetTarget(_current.TopCenter, _next.TopCenter);
        }

        void OnLanded(Platform p, bool isNew, bool perfect, float error)
        {
            var at = _player.transform.position;
            _fx.Dust(at, Color.Lerp(_palette.platformTop, _skyNow.ground, 0.45f), perfect ? 8 : 6);
            if (!isNew)
            {
                _rig.Kick(0.6f);
                _sfx.Land(0, false);
                return;
            }

            string popMain = null, popSub = "";
            var cpos = p.CoinPosition;
            // コインの上に着地できたら取れる。コインを取った着地は「よろけ」にしない（取ったのに罰が来ないように）
            bool coinHit = p.HasCoin && Vector2.Distance(new Vector2(at.x, at.z), new Vector2(cpos.x, cpos.z)) < config.coinRadius;
            // 普通の着地は1点。ぴったりは2点で、続けるほど1点ずつ増える（2, 3, 4…）
            if (perfect)
            {
                _perfectStreak++;
                _perfects++;
                _bestStreak = Mathf.Max(_bestStreak, _perfectStreak);
                int gain = 1 + _perfectStreak;
                Score += gain;
                popMain = "PERFECT";
                popSub = _perfectStreak > 1 ? $"X{_perfectStreak}  +{gain}" : $"+{gain}";
                PlayPerfect(p, at);
                if (_chasing) _hopTimer -= config.perfectPushBack; // ぴったりは、はらぺこを少し引き離せる
            }
            else
            {
                _perfectStreak = 0;
                Score += 1;
                _rig.Kick(0.8f);
                // 端ぎりぎりの着地は、よろけるだけ（はらぺこは近づかない。近づく理由は「立ち止まる」だけにする）
                float half = Mathf.Min(p.Size.x, p.Size.y) * 0.5f;
                if (!coinHit && error > half * config.stumbleEdge)
                {
                    _player.Stumble();
                    _rig.Kick(1.4f);
                }
                // 普通の着地でも天面に淡く色がつく（乗った足跡が道に残る）
                p.LightUp(_mats.Get(Color.Lerp(p.SideColor, Color.white, 0.55f)), 1.2f);
            }
            // 端寄りのコイン：着地した点が近ければ取れる（取りに行くほど端に寄るので、よろけやすい）
            if (coinHit)
            {
                TakeCoin(p);
                string item = _isPoop ? "FLY" : "COIN";
                if (popMain == null) { popMain = item; popSub = $"+{config.coinValue}"; }
                else popSub += $"  {item} +{config.coinValue}";
            }
            if (popMain != null) _hud.Popup(popMain, popSub);
            if (_hintShown) { _hud.SetMessage(""); _hintShown = false; }
            MaybeHintMagnet(p);
            _hud.SetScore(Score);
            _sfx.Land(_perfectStreak, perfect);
            p.HideCenterMark();
            AdvanceTo(p);
            _player.SetPlatforms(_current, _next);
            // 「ぴったり」が続いている間だけ、次の足場に真ん中の目印が出る（外すと消える）
            if (perfect)
                _next.ShowCenterMark(_mats, Color.Lerp(_next.SideColor, Color.white, 0.25f), config.perfectRadius * 2f);

            // 最初の足場から1歩進めたら、はらぺこが目を覚ます
            // （その場で小さく跳んだだけでは起こさない。始まってすぐ食べられないように）
            if (!_chasing && !_waking)
            {
                _waking = true;
                StartCoroutine(WakePredator());
            }
        }

        /// <summary>キャラが新しい足場 p に進んだ：次の足場を作り、道とカメラを更新する。</summary>
        void AdvanceTo(Platform p)
        {
            _current = p;
            _pIdx++;
            _next = _spawner.SpawnNext(_current);
            _path.Add(_next);
            _rig.SetTarget(_current.TopCenter, _next.TopCenter);
        }

        /// <summary>
        /// 「ぴったり」の演出。①一瞬止まる（ヒットストップ）→ ②足場の天面が柱の色に光って膨らむ（色は残る）
        /// → ③ブロックの粒がはじける → ④カメラが沈む。連続するほど、粒・揺れ・止まる時間が大きくなる。
        /// </summary>
        void PlayPerfect(Platform p, Vector3 at)
        {
            int lv = Mathf.Min(_perfectStreak - 1, 4); // 0〜4
            _sfx.Click();
            var lit = Color.Lerp(p.SideColor, Color.white, 0.12f);
            p.LightUp(_mats.Get(lit), 2.6f);
            _fx.Burst(at, new[] { lit, _palette.body, _palette.accent }, 8 + 3 * lv, 1f + 0.12f * lv);
            // 足場の縁から四角い波紋が広がる。連続するほど輪が増えて、遠くまで届く
            _fx.Ripple(p.TopCenter, p.Size.x * 0.5f, Color.Lerp(lit, Color.white, 0.55f), 1 + Mathf.Min(lv, 2), 0.55f + 0.35f * lv);
            _rig.Kick(1.6f + 0.35f * lv);
            float stop = Mathf.Min(config.hitStop + config.hitStopPerStreak * lv, config.hitStopMax);
            StartCoroutine(HitStop(stop));
        }

        /// <summary>ゲームの時間をほんの一瞬だけ止めて、着地の「重さ」を感じさせる。</summary>
        IEnumerator HitStop(float seconds)
        {
            Time.timeScale = 0f;
            yield return new WaitForSecondsRealtime(seconds);
            Time.timeScale = BaseTimeScale;
        }

        void OnFell()
        {
            _sfx.StopCharge();
            _sfx.Fall();
            // 落ちた場所が見えるよう、カメラを「最後の足場」と「落ちた場所」の間へ
            var fallen = _player.transform.position;
            fallen.y = config.topY;
            _rig.SetTarget(_current.TopCenter, fallen);
            GameOver(Hud.End.Fell);
        }

        void GameOver(Hud.End end, bool poopChance = false)
        {
            CurrentPhase = Phase.Over;
            _chasing = false;
            _overTime = 0f;
            _poopChance = poopChance;
            _wobbleT = 0.6f;
            // 最高記録はPCの中に保存して、次に遊ぶときも覚えておく
            int prev = PlayerPrefs.GetInt(BestKey, 0);
            bool isNewBest = Score > _bestAtStart; // うんちで続けたあとも「始めたときの記録」と比べる
            int best = Mathf.Max(Score, prev);
            PlayerPrefs.SetInt(BestKey, best);
            PlayerPrefs.Save();
            // うんちのまま遊んだ人にだけ、こっそり1行増える
            string line2 = (_coins > 0 ? $"COIN {_coins}" : "") + (_coins > 0 && _isPoop ? "   " : "") + (_isPoop ? "POOP JUMP!" : "");
            string stats = $"PERFECT {_perfects}   COMBO X{_bestStreak}" + (line2.Length > 0 ? "\n" + line2 : "");
            // 集めたコインは貯めておく（あとでキャラクターを増やすときに使う予定）
            PlayerPrefs.SetInt(CoinKey, PlayerPrefs.GetInt(CoinKey, 0) + _coinsBanked());
            PlayerPrefs.Save();
            _hud.ShowResult(end, Score, best, isNewBest, stats, poopChance, _skyNow.ground, _isPoop);
            // unityroom のランキング（ブラウザ版だけ）。うんちを使う前のスコアはボード1、うんちで続けた最終スコアはボード2へ
            Ranking.Send(_isPoop ? Ranking.PoopBoard : Ranking.MainBoard, Score);
            if (poopChance)
            {
                // うんちが結果画面の下に見えるよう、カメラの注目点を奥へずらす（うんちが画面の下寄りに来る）
                var f = cam.transform.forward;
                f.y = 0f;
                var look = _player.transform.position + f.normalized * PoopLookAhead;
                _rig.SetTarget(look, look);
            }
        }

        public static float PoopLookAhead = 3.4f;

        /// <summary>画面上の点 screen が、うんちに触れているか。</summary>
        bool TouchesPoop(Vector2 screen)
        {
            var sp = cam.WorldToScreenPoint(_player.transform.position + Vector3.up * 0.3f);
            return sp.z > 0f && Vector2.Distance(new Vector2(sp.x, sp.y), screen) < Screen.height * 0.12f;
        }

        void Restart()
        {
            s_skipTitle = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>テスト用：次の足場の中心へちょうど届く溜め秒数。</summary>
        public float PerfectChargeSeconds()
        {
            float d = JumpMath.CenterError(_player.transform.position, _next.TopCenter);
            return JumpMath.DistanceToCharge(d, config.minJumpDistance, config.distancePerSecond);
        }
    }
}
