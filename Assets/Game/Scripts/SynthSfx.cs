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
        AudioClip _coin, _sparkle, _munch, _squish, _growl, _buzz;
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
            // 食べられる「ばくっ」：低いドンに、カリッとした雑音を重ねる
            _chomp = Mix("chomp",
                Make("chompBody", 0.22f, t => Mathf.Lerp(150f, 45f, t / 0.22f), Wave.Sine, t => Mathf.Exp(-t * 14f)),
                Crunch("chompBite", new[] { 0f, 0.05f }, new[] { 0.06f, 0.08f }, 0.55f, 1.3f));
            // 「もぐもぐ」：こもった雑音のかたまりを3つ
            // 「もぐもぐ」：カリッとした噛む音を4回、少しずつ間をずらして
            _munch = Crunch("munch", new[] { 0f, 0.11f, 0.2f, 0.32f }, new[] { 0.07f, 0.06f, 0.07f, 0.08f }, 0.3f, 1.1f);
            // うんちがつぶれる「ぶちゅっ」：低く沈む音に、湿った雑音
            _squish = Mix("squish",
                Make("squishBody", 0.3f, t => Mathf.Lerp(220f, 55f, Mathf.Sqrt(t / 0.3f)), Wave.Sine, t => Mathf.Exp(-t * 9f)),
                Crunch("squishWet", new[] { 0f, 0.04f }, new[] { 0.1f, 0.14f }, 0.12f, 1f));
            // コイン：きらっと上がる3音（ミ・ソ#・シ）。鐘のように少し倍音を混ぜる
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
            _poop = MakeBuriburi();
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

        /// <summary>
        /// 落ちたときの「あらら…」：半音ずつ下がる4音。最後の音は長くのばして、ゆらゆら揺らす。
        /// 音色は三角波に少しだけ矩形波を混ぜ、口をすぼめたような「わ」の丸い響きにする。
        /// </summary>
        static AudioClip MakeAwww()
        {
            float[] notes = { 392f, 370f, 349.23f, 329.63f };
            float[] starts = { 0f, 0.24f, 0.48f, 0.72f };
            float[] lens = { 0.22f, 0.22f, 0.22f, 0.95f };
            float total = 1.7f;
            int n = Mathf.CeilToInt(total * Rate);
            var data = new float[n];
            for (int k = 0; k < notes.Length; k++)
            {
                double phase = 0;
                int s0 = (int)(starts[k] * Rate), len = (int)(lens[k] * Rate);
                bool last = k == notes.Length - 1;
                for (int s = 0; s < len && s0 + s < n; s++)
                {
                    float t = s / (float)Rate;
                    // 最後の音だけ、だんだん大きく揺れながら少し下がっていく
                    float vib = last ? (0.5f + t * 9f) * Mathf.Sin(t * 2f * Mathf.PI * 5.5f) : 0f;
                    float f = notes[k] * (last ? Mathf.Lerp(1f, 0.94f, t / lens[k]) : 1f) + vib;
                    phase += f / Rate;
                    float x = (float)(phase - System.Math.Floor(phase));
                    float v = (4f * Mathf.Abs(x - 0.5f) - 1f) * 0.8f + (x < 0.5f ? 0.2f : -0.2f);
                    // 「わ」：音の頭で少し膨らんでから、すっと消える
                    float a = Mathf.Min(1f, t / 0.03f) * (last ? Mathf.Pow(1f - t / lens[k], 1.4f) : Mathf.Lerp(1f, 0.55f, t / lens[k]));
                    float fade = Mathf.Min(1f, (len - s) / (Rate * 0.01f));
                    data[s0 + s] += v * a * fade * 0.6f;
                }
            }
            var clip = AudioClip.Create("fall", n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>
        /// うんちになったときの「ブリッ、ブリブリッ」：低いのこぎり波を細かく震わせ、雑音を混ぜた短いかたまりを4つ。
        /// 一極のローパス（前の値に少しずつ近づける）で角を丸め、ぶるぶるした湿った音にする。
        /// </summary>
        static AudioClip MakeBuriburi()
        {
            float[] starts = { 0f, 0.17f, 0.29f, 0.42f };
            float[] lens = { 0.13f, 0.09f, 0.1f, 0.26f };
            float[] pitch = { 105f, 92f, 98f, 78f };
            float total = 0.72f;
            int n = Mathf.CeilToInt(total * Rate);
            var data = new float[n];
            var rng = new System.Random(7);
            for (int k = 0; k < starts.Length; k++)
            {
                double phase = 0;
                float lp = 0f;
                int s0 = (int)(starts[k] * Rate), len = (int)(lens[k] * Rate);
                for (int s = 0; s < len && s0 + s < n; s++)
                {
                    float t = s / (float)Rate;
                    float f = pitch[k] * (1f + 0.25f * Mathf.Sin(t * 2f * Mathf.PI * 17f)) * Mathf.Lerp(1.1f, 0.85f, t / lens[k]);
                    phase += f / Rate;
                    float x = (float)(phase - System.Math.Floor(phase));
                    float saw = 2f * x - 1f;
                    float noise = (float)rng.NextDouble() * 2f - 1f;
                    // ぶるぶる：32Hzで開いたり閉じたりする
                    float flap = 0.55f + 0.45f * Mathf.Sign(Mathf.Sin(t * 2f * Mathf.PI * 32f));
                    float raw = (saw * 0.75f + noise * 0.35f) * flap;
                    lp += (raw - lp) * 0.18f;
                    float a = Mathf.Min(1f, t / 0.006f) * Mathf.Pow(1f - t / lens[k], 0.7f);
                    data[s0 + s] += lp * a * 1.15f;
                }
            }
            var clip = AudioClip.Create("poop", n, 1, Rate, false);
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
