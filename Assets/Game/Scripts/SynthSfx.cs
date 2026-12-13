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
            _fall = Make("fall", 0.6f, t => Mathf.Lerp(700f, 110f, t / 0.6f), Wave.Square, t => 0.5f * (1f - t / 0.6f));
            _press = Make("press", 0.09f, t => Mathf.Lerp(150f, 90f, t / 0.09f), Wave.Sine, t => 1f - t / 0.09f);
            _thud = Make("thud", 0.12f, t => Mathf.Lerp(160f, 70f, t / 0.12f), Wave.Sine, t => 1f - t / 0.12f);
            _chomp = Make("chomp", 0.16f, t => Mathf.Lerp(260f, 80f, t / 0.16f), Wave.Square, t => Mathf.Exp(-t * 22f));
            _gulp = Make("gulp", 0.2f, t => Mathf.Lerp(420f, 140f, t / 0.2f), Wave.Sine, t => Mathf.Sin(Mathf.PI * t / 0.2f));
            _rumble = Make("rumble", 0.55f, t => 92f + 18f * Mathf.Sin(t * 2f * Mathf.PI * 9f), Wave.Triangle, t => 0.8f * (1f - t / 0.55f));
            _poop = Make("poop", 0.26f, t => Mathf.Lerp(560f, 230f, t / 0.26f), Wave.Pluck, t => Mathf.Exp(-t * 7f));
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
        public void Fall() => _oneShot.PlayOneShot(_fall, 0.4f);

        // 捕食者まわりの音
        public void Chomp() => _oneShot.PlayOneShot(_chomp, 0.5f);
        public void Gulp() => _oneShot.PlayOneShot(_gulp, 0.4f);
        public void Rumble() => _oneShot.PlayOneShot(_rumble, 0.45f);
        public void Poop() => _oneShot.PlayOneShot(_poop, 0.5f);
        public void Pop() => _oneShot.PlayOneShot(_pop, 0.35f);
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
