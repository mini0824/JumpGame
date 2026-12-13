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
            _fall = Make("fall", 0.6f, t => Mathf.Lerp(700f, 110f, t / 0.6f), Wave.Square, t => 0.5f * (1f - t / 0.6f));
            // マシュマロらしい音：やわらかい空気のかたまりを押しつぶすような「むにゅ」「ぽふっ」
            // （キャラごとに音を変えられるよう、ここだけ差し替えれば済む作りにする）
            _press = MakePuff("squeeze", 0.16f, 210f, 120f, 0.35f, 0.08f, 0.05f);
            _thud = MakePuff("puff", 0.13f, 150f, 80f, 0.75f, 0.18f, 0.004f);
            _notes = new AudioClip[Scale.Length];
            for (int i = 0; i < Scale.Length; i++)
            {
                float f = Scale[i];
                _notes[i] = Make("note" + i, 0.35f, t => f, Wave.Pluck, t => Mathf.Exp(-t * 11f));
            }
        }

        /// <summary>指を置いた瞬間の「むにゅ」という、マシュマロを押しつぶす音。</summary>
        public void Press() => _oneShot.PlayOneShot(_press, 0.45f);
        public void StartCharge() { _chargeLoop.pitch = 1f; _chargeLoop.Play(); }
        public void UpdateCharge(float amount01) { _chargeLoop.pitch = 1f + amount01 * 1.2f; }
        public void StopCharge() => _chargeLoop.Stop();
        public void Jump() { StopCharge(); _oneShot.PlayOneShot(_jump, 0.35f); }
        public void Fall() => _oneShot.PlayOneShot(_fall, 0.4f);

        /// <summary>着地音。step = 何段目の音を鳴らすか。ぴったりなら和音を重ねる。</summary>
        public void Land(int step, bool perfect)
        {
            _oneShot.PlayOneShot(_thud, 0.5f);
            int i = Mathf.Clamp(step, 0, Scale.Length - 1);
            _oneShot.PlayOneShot(_notes[i], perfect ? 0.45f : 0.3f);
            if (perfect) _oneShot.PlayOneShot(_notes[Mathf.Min(i + 2, Scale.Length - 1)], 0.25f);
        }

        /// <summary>
        /// 「ぽふっ」系の音：低くて丸い音（周波数 f0→f1 に下がる）に、こもった息のような雑音を混ぜる。
        /// 雑音は「ひとつ前の値に少しずつ近づける」だけの簡単なフィルター（ローパス）で高い音を削り、やわらかくする。
        /// wobble = ぷるぷる揺れる量（音程の揺れ）、attack = 立ち上がりの秒数。
        /// </summary>
        static AudioClip MakePuff(string name, float seconds, float f0, float f1, float noise, float wobble, float attack)
        {
            int n = Mathf.CeilToInt(seconds * Rate);
            var data = new float[n];
            var rng = new System.Random(name.GetHashCode());
            double phase = 0;
            float lp = 0f;
            for (int s = 0; s < n; s++)
            {
                float t = s / (float)Rate, k = t / seconds;
                float f = Mathf.Lerp(f0, f1, Mathf.Sqrt(k)) * (1f + wobble * Mathf.Sin(t * 2f * Mathf.PI * 22f));
                phase += f / Rate;
                float tone = Mathf.Sin((float)(phase * 2.0 * System.Math.PI));
                lp += ((float)rng.NextDouble() * 2f - 1f - lp) * 0.08f;   // こもった雑音
                float env = Mathf.Min(1f, t / Mathf.Max(attack, 0.001f)) * (1f - k) * (1f - k);
                float fade = Mathf.Min(1f, (n - s) / (Rate * 0.004f));
                data[s] = (tone * (1f - noise) + lp * 3f * noise) * env * fade;
            }
            var clip = AudioClip.Create(name, n, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        enum Wave { Sine, Triangle, Square, Pluck }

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
