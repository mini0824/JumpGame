using UnityEngine;

namespace JumpGame
{
    /// <summary>
    /// 仮の効果音を、音声ファイルを使わずにプログラムで合成して鳴らす。
    /// 着地音は音階（ペンタトニック＝どの順で鳴らしても濁らない5音）の上を、
    /// 「ぴったり」が続くほど上がっていく。後で入れる「足場が楽器になる」仕組みの土台。
    /// </summary>
    public class SynthSfx : MonoBehaviour
    {
        const int Rate = 44100;
        // ド・レ・ミ・ソ・ラ（2オクターブ分）
        static readonly float[] Scale = { 523.25f, 587.33f, 659.25f, 783.99f, 880f, 1046.5f, 1174.66f, 1318.51f, 1567.98f, 1760f };

        AudioSource _oneShot, _chargeLoop;
        AudioClip _jump, _fall, _thud, _press;
        AudioClip _chomp, _gulp, _rumble, _poop, _revive, _stomp, _pop;
        AudioClip _coin, _sparkle, _munch, _squish, _growl, _buzz, _click;
        // 復活のときの、上がっていく4音（ド・ミ・ソ・高いド）
        static readonly float[] Arp = { 523.25f, 659.25f, 783.99f, 1046.5f };
        AudioClip[] _notes;

        void Awake()
        {
            _oneShot = gameObject.AddComponent<AudioSource>();
            _oneShot.playOnAwake = false;
            _chargeLoop = gameObject.AddComponent<AudioSource>();
            _chargeLoop.playOnAwake = false;
            _chargeLoop.loop = true;
            _chargeLoop.volume = 0.18f;
            _chargeLoop.clip = Make("charge", 0.5f, t => 196f + 6f * Mathf.Sin(t * 2f * Mathf.PI * 8f), Wave.Triangle, t => 1f);

            _jump = Make("jump", 0.14f, t => Mathf.Lerp(330f, 760f, t / 0.14f), Wave.Triangle, t => 1f - t / 0.14f);
            // 落ちた音：ばねが伸びきって「びよよん…」と力が抜ける。揺れながら下がる
            _fall = Make("fall", 0.9f, t => Mathf.Lerp(520f, 150f, Mathf.Pow(t / 0.9f, 0.7f)) * (1f + 0.12f * Mathf.Sin(t * 2f * Mathf.PI * Mathf.Lerp(16f, 6f, t / 0.9f))),
                         Wave.Triangle, t => 0.7f * Mathf.Min(1f, t / 0.02f) * (1f - t / 0.9f));
            _press = Make("press", 0.09f, t => Mathf.Lerp(150f, 90f, t / 0.09f), Wave.Sine, t => 1f - t / 0.09f);
            _thud = Make("thud", 0.12f, t => Mathf.Lerp(160f, 70f, t / 0.12f), Wave.Sine, t => 1f - t / 0.12f);
            // 食べられる「ばくっ」：低いドンに、細かい「くしゃっ」を重ねる
            _chomp = Mix("chomp",
                Make("chompBody", 0.22f, t => Mathf.Lerp(150f, 45f, t / 0.22f), Wave.Sine, t => Mathf.Exp(-t * 14f)),
                Crackle("chompBite", new[] { 0f }, new[] { 0.14f }, 70, 0.85f, 1.2f));
            // 「くしゃくしゃ」：小さなパチパチをたくさん集めた噛む音を4回（スナック菓子をかむ音の作り方）
            _munch = Crackle("munch", new[] { 0f, 0.15f, 0.29f, 0.45f }, new[] { 0.11f, 0.1f, 0.11f, 0.13f }, 45, 0.8f, 1f);
            // うんちがつぶれる「ぶちゅっ」：低く沈む音に、湿った雑音
            _squish = Mix("squish",
                Make("squishBody", 0.3f, t => Mathf.Lerp(220f, 55f, Mathf.Sqrt(t / 0.3f)), Wave.Sine, t => Mathf.Exp(-t * 9f)),
                Crunch("squishWet", new[] { 0f, 0.04f }, new[] { 0.1f, 0.14f }, 0.12f, 1f));
            // コイン：きらっと上がる3音（ミ・ソ#・シ）。鐘のように少し倍音を混ぜる
            // ぴったり：「カチッ」と短く硬い音（はまった手ごたえ）
            _click = Mix("click",
                Make("clickTone", 0.05f, t => 2600f, Wave.Sine, t => Mathf.Exp(-t * 120f)),
                Crackle("clickTick", new[] { 0f }, new[] { 0.012f }, 12, 1f, 0.8f));
            _coin = Make("coin", 0.32f, t => t < 0.045f ? 1318.5f : t < 0.09f ? 1661.2f : 1975.5f, Wave.Pluck,
                         t => (t < 0.09f ? 0.8f : 1f) * Mathf.Exp(-Mathf.Max(0f, t - 0.09f) * 9f));
            // はらぺこのうなり声：低い音をがたがた揺らしながら少し上げる
            _growl = Make("growl", 0.5f, t => Mathf.Lerp(85f, 120f, t / 0.5f) * (1f + 0.18f * Mathf.Sin(t * 2f * Mathf.PI * 23f)), Wave.Square,
                          t => Mathf.Min(1f, t / 0.05f) * (1f - t / 0.5f) * 0.8f);
            // ハエを取ったとき：「ぶぶっ」と短い羽音
            _buzz = Make("buzz", 0.22f, t => 210f + 30f * Mathf.Sin(t * 2f * Mathf.PI * 9f), Wave.Square,
                         t => (0.6f + 0.4f * Mathf.Sin(t * 2f * Mathf.PI * 60f)) * (1f - t / 0.22f));
            // 結果画面のうんちが光るとき：小さく高い「きらっ」
            _sparkle = Make("sparkle", 0.25f, t => Mathf.Lerp(2637f, 3520f, Mathf.Min(1f, t / 0.05f)), Wave.Sine, t => Mathf.Exp(-t * 16f));
            _gulp = Make("gulp", 0.2f, t => Mathf.Lerp(420f, 140f, t / 0.2f), Wave.Sine, t => Mathf.Sin(Mathf.PI * t / 0.2f));
            _rumble = Make("rumble", 0.55f, t => 92f + 18f * Mathf.Sin(t * 2f * Mathf.PI * 9f), Wave.Triangle, t => 0.8f * (1f - t / 0.55f));
            // うんちになったとき：「ぷるるん」とゼリーのように揺れる音（汚くならないように、かわいく）
            _poop = Mix("poop",
                Make("poopJelly", 0.5f, t => (t < 0.05f ? Mathf.Lerp(240f, 520f, t / 0.05f) : 430f) * (1f + 0.09f * Mathf.Exp(-t * 5f) * Mathf.Sin(t * 2f * Mathf.PI * 15f)),
                     Wave.Sine, t => Mathf.Min(1f, t / 0.01f) * Mathf.Exp(-t * 5.5f)),
                Crackle("poopPop", new[] { 0f }, new[] { 0.03f }, 40, 0.6f, 0.4f));
            _pop = Make("pop", 0.08f, t => Mathf.Lerp(900f, 1500f, t / 0.08f), Wave.Sine, t => 1f - t / 0.08f);
            _stomp = Make("stomp", 0.16f, t => Mathf.Lerp(130f, 60f, t / 0.16f), Wave.Sine, t => 1f - t / 0.16f);
            _revive = Make("revive", 0.5f, t => Arp[Mathf.Min(3, (int)(t / 0.075f))], Wave.Pluck,
                           t => Mathf.Exp(-(t < 0.225f ? t % 0.075f : t - 0.225f) * (t < 0.225f ? 18f : 6f)));
            _notes = new AudioClip[Scale.Length];
            for (int i = 0; i < Scale.Length; i++)
            {
                float f = Scale[i];
                _notes[i] = Make("note" + i, 0.35f, t => f, Wave.Pluck, t => Mathf.Exp(-t * 11f));
            }
        }

        /// <summary>指を置いた瞬間の「むにっ」という低い音。</summary>
        public void Press() => _oneShot.PlayOneShot(_press, 0.45f);
        public void StartCharge() { _chargeLoop.pitch = 1f; _chargeLoop.Play(); }
        public void UpdateCharge(float amount01) { _chargeLoop.pitch = 1f + amount01 * 1.2f; }
        public void StopCharge() => _chargeLoop.Stop();
        public void Jump() { StopCharge(); _oneShot.PlayOneShot(_jump, 0.35f); }
        public void Fall() => _oneShot.PlayOneShot(_fall, 0.32f);

        // 捕食者まわりの音
        public void Chomp() => _oneShot.PlayOneShot(_chomp, 0.5f);
        public void Gulp() => _oneShot.PlayOneShot(_gulp, 0.4f);
        public void Rumble() => _oneShot.PlayOneShot(_rumble, 0.45f);
        public void Poop() => _oneShot.PlayOneShot(_poop, 0.5f);
        public void Pop() => _oneShot.PlayOneShot(_pop, 0.35f);
        public void Coin() => _oneShot.PlayOneShot(_coin, 0.32f);
        public void Click() => _oneShot.PlayOneShot(_click, 0.5f);
        public void Growl() => _oneShot.PlayOneShot(_growl, 0.4f);
        public void Buzz() => _oneShot.PlayOneShot(_buzz, 0.3f);
        public void Sparkle() => _oneShot.PlayOneShot(_sparkle, 0.14f);
        public void Munch() => _oneShot.PlayOneShot(_munch, 0.5f);
        public void Squish() => _oneShot.PlayOneShot(_squish, 0.6f);
        public void Revive() => _oneShot.PlayOneShot(_revive, 0.4f);
        /// <summary>捕食者の着地音。近いほど大きく鳴らす（見えなくても迫ってくるのがわかる）。</summary>
        public void Stomp(float volume) => _oneShot.PlayOneShot(_stomp, volume);

        /// <summary>着地音。step = 何段目の音を鳴らすか。ぴったりなら和音を重ねる。</summary>
        public void Land(int step, bool perfect)
        {
            _oneShot.PlayOneShot(_thud, 0.5f);
            int i = Mathf.Clamp(step, 0, Scale.Length - 1);
            _oneShot.PlayOneShot(_notes[i], perfect ? 0.45f : 0.3f);
            if (perfect) _oneShot.PlayOneShot(_notes[Mathf.Min(i + 2, Scale.Length - 1)], 0.25f);
        }

        enum Wave { Sine, Triangle, Square, Pluck }

        /// <summary>雑音の短いかたまり。lp が小さいほどこもった音（口の中）、大きいほど「カリッ」と硬い音。</summary>
        static AudioClip Crunch(string name, float[] starts, float[] lens, float lp, float gain)
        {
            float total = starts[starts.Length - 1] + lens[lens.Length - 1] + 0.02f;
            int n = Mathf.CeilToInt(total * Rate);
            var data = new float[n];
            var rng = new System.Random(name.Length * 31);
            for (int k = 0; k < starts.Length; k++)
            {
                float y = 0f;
                int s0 = (int)(starts[k] * Rate), len = (int)(lens[k] * Rate);
                for (int s = 0; s < len && s0 + s < n; s++)
                {
                    float t = s / (float)Rate;
                    y += (((float)rng.NextDouble() * 2f - 1f) - y) * lp;
                    float a = Mathf.Min(1f, t / 0.004f) * Mathf.Exp(-t * 40f);
                    data[s0 + s] += y * a * gain * (lp < 0.2f ? 3f : 1f);
                }
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// 「くしゃくしゃ」：かたまりごとに、ごく短いパチッ（1〜3ミリ秒）を count 個ばらまく。
        /// 前の値との差をとって高い音だけ残し、乾いた音にする。bright が大きいほど硬い。
        /// </summary>
        static AudioClip Crackle(string name, float[] starts, float[] lens, int count, float bright, float gain)
        {
            float total = starts[starts.Length - 1] + lens[lens.Length - 1] + 0.02f;
            int n = Mathf.CeilToInt(total * Rate);
            var data = new float[n];
            var rng = new System.Random(name.Length * 97 + count);
            for (int k = 0; k < starts.Length; k++)
            {
                int s0 = (int)(starts[k] * Rate), len = (int)(lens[k] * Rate);
                for (int c = 0; c < count; c++)
                {
                    // かたまりの前半ほどパチッが多く、大きい
                    float u = (float)System.Math.Pow(rng.NextDouble(), 1.6);
                    int at = s0 + (int)(u * len);
                    float amp = (0.3f + 0.7f * (float)rng.NextDouble()) * (1f - u * 0.6f);
                    int clen = (int)(Rate * (0.001f + 0.002f * (float)rng.NextDouble()));
                    float prev = 0f;
                    for (int s = 0; s < clen && at + s < n; s++)
                    {
                        float x = (float)rng.NextDouble() * 2f - 1f;
                        float hp = x - prev * (1f - bright);
                        prev = x;
                        data[at + s] += hp * amp * Mathf.Exp(-s / (clen * 0.35f)) * gain * 0.5f;
                    }
                }
            }
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(data[i], -1f, 1f);
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>2つの音を重ねて1つにする。</summary>
        static AudioClip Mix(string name, AudioClip a, AudioClip b)
        {
            int n = Mathf.Max(a.samples, b.samples);
            var da = new float[a.samples]; a.GetData(da, 0);
            var db = new float[b.samples]; b.GetData(db, 0);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = (i < da.Length ? da[i] : 0f) * 0.8f + (i < db.Length ? db[i] : 0f) * 0.5f;
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip Make(string name, float seconds, System.Func<float, float> freq, Wave wave, System.Func<float, float> env)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            double phase = 0;
            for (int s = 0; s < n; s++)
            {
                float t = s / (float)Rate;
                phase += freq(t) / Rate;
                float x = (float)(phase - System.Math.Floor(phase)); // 0〜1
                float v;
                switch (wave)
                {
                    case Wave.Triangle: v = 4f * Mathf.Abs(x - 0.5f) - 1f; break;
                    case Wave.Square: v = x < 0.5f ? 0.6f : -0.6f; break;
                    case Wave.Pluck: v = Mathf.Sin(x * 2f * Mathf.PI) * 0.8f + Mathf.Sin(x * 4f * Mathf.PI) * 0.2f; break;
                    default: v = Mathf.Sin(x * 2f * Mathf.PI); break;
                }
                // 始まりと終わりを数ミリ秒だけなめらかにして「プチッ」というノイズを防ぐ
                float fade = Mathf.Min(1f, s / (Rate * 0.004f)) * Mathf.Min(1f, (n - s) / (Rate * 0.004f));
                data[s] = v * env(t) * fade;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
