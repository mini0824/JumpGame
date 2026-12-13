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
            _hud.Init(_palette, Predator.Colors.Default(_palette));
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
                _hud.ShowTitle(PlayerPrefs.GetInt(BestKey, 0));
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
            cam.backgroundColor = _palette.background;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = _palette.ambientSky;
            RenderSettings.ambientEquatorColor = _palette.ambientEquator;
            RenderSettings.ambientGroundColor = _palette.ambientGround;
            sun.color = _palette.sun;
            sun.intensity = _palette.sunIntensity;

            // 地面（足場の下に広がる面）
            _mats.Box("Ground", transform, new Vector3(0f, config.groundY - 0.5f, 0f), new Vector3(2000f, 1f, 2000f), _palette.ground, false);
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

            if (CurrentPhase == Phase.Playing) UpdateChase();

            // 終了後、少し待ってからタップでやり直し（落ちた瞬間の連打で即リトライしないように）
            if (CurrentPhase == Phase.Over)
            {
                _overTime += Time.deltaTime;
                bool pointerTap = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
                bool tapped = pointerTap || (kb != null && kb.spaceKey.wasPressedThisFrame);
                if (_poopChance)
                {
                    // 隠し要素：結果画面の下で、うんちがときどき、ぷるっと震える（文字では何も言わない）。
                    // うんちを触った人だけが、うんちのまま続きを遊べる
                    _wobbleT -= Time.deltaTime;
                    if (_wobbleT <= 0f) { _player.Squish(3.5f); _wobbleT = 0.9f; }
                    if (pointerTap && _overTime > 0.4f && TouchesPoop(Pointer.current.position.ReadValue()))
                    {
                        StartCoroutine(ContinueAsPoop());
                        return;
                    }
                }
                if (_overTime > 1.0f && tapped) Restart();
            }
        }

        // ---------------------------------------------------------------- 捕食者の追いかけ

        /// <summary>
        /// 捕食者は一定の間隔で、道を1つずつ跳んでくる。キャラが止まって考え込むほど追いつかれる。
        /// 離れすぎたら急いで跳んで、いつも数マス後ろにいる（緊張が切れないように）。
        /// </summary>
        void UpdateChase()
        {
            if (!_chasing || _eating) return;

            // すぐ後ろまで来ているのに、キャラが乗っている足場に戻ってきた → 食べる
            if (!_predator.IsMoving && Gap <= 0 && PlayerIsCatchable()) { Catch(); return; }

            _hud.SetDanger(4 - Gap);
            if (_predator.IsMoving || _predator.Current == Predator.State.Sleeping || _predator.Current == Predator.State.Busy) return;
            if (Gap <= 0) return;

            _hopTimer += Time.deltaTime;
            float d = JumpMath.Difficulty(_pIdx, config.difficultyRampCount);
            float interval = Gap > config.predatorMaxGap
                ? config.predatorCatchUpInterval
                : Mathf.Lerp(config.predatorHopInterval, config.predatorHopIntervalHard, d);
            if (_hopTimer < interval) return;

            int ti = _predator.Index + 1;
            var target = _path[ti];
            if (target == null) { _predator.PlaceAt(_path[_pIdx - 1], _pIdx - 1); return; } // 古い足場が消えていたら、すぐ後ろへ
            _hopTimer = 0f;
            // うんちの姿のときは、うんちの真上をめがけて跳ぶ（踏みつぶすため）
            _predator.HopTo(target, ti, _isPoop && ti == _pIdx ? _player.transform.position : (Vector3?)null);
        }

        bool PlayerIsCatchable() =>
            _player.Current == PlayerController.State.Idle || _player.Current == PlayerController.State.Charging;

        void OnPredatorArrived()
        {
            // 近いほど足音が大きい。真後ろに来たらカメラも少し揺れる
            int gap = Gap;
            _sfx.Stomp(gap <= 1 ? 0.55f : gap == 2 ? 0.32f : 0.16f);
            if (gap <= 1) _rig.Kick(0.5f);
            _hud.SetDanger(4 - gap);
            if (CurrentPhase == Phase.Playing && gap <= 0 && PlayerIsCatchable() && !_eating)
                Catch();
        }

        /// <summary>追いつかれた：ふつうは食べられる。うんちの姿のときは（食べずに）踏みつぶされる。</summary>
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
            _sfx.Pop();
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
                _perfects++;
                _bestStreak = Mathf.Max(_bestStreak, _perfectStreak);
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
                p.LightUp(_mats.Get(Color.Lerp(p.SideColor, Color.white, 0.55f)), 1.2f);
            }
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
            var lit = Color.Lerp(p.SideColor, Color.white, 0.12f);
            p.LightUp(_mats.Get(lit), 2.6f);
            _fx.Burst(at, new[] { lit, _palette.body, _palette.accent }, 8 + 3 * lv, 1f + 0.12f * lv);
            // 足場の縁から四角い波紋が広がる。連続するほど輪が増えて、遠くまで届く
            _fx.Ripple(p.TopCenter, p.Size.x * 0.5f, Color.Lerp(lit, Color.white, 0.55f), 2 + Mathf.Min(lv, 2), 1.6f + 0.25f * lv);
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
            string stats = $"PERFECT  {_perfects}      COMBO  x{_bestStreak}" + (_isPoop ? "\nPOOP JUMP!" : "");
            _hud.ShowResult(end, Score, best, isNewBest, stats, poopChance);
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
            return sp.z > 0f && Vector2.Distance(new Vector2(sp.x, sp.y), screen) < Screen.height * 0.08f;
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
