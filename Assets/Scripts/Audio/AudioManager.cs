using UnityEngine;

namespace LatteArt
{
    /// <summary>Owner: Nurzhanuly Arman. All audio is generated procedurally (no asset files needed).
    /// To use real audio: assign your own AudioClips to the fields below via code or inspector.</summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager I;
        AudioSource music, pour, sfx;
        AudioClip clickClip, winClip, failClip;
        bool pouring;

        public static AudioManager Create(GameObject host)
        {
            I = host.AddComponent<AudioManager>();
            try { I.Setup(); }
            catch (System.Exception e) { Debug.LogError("[Audio] setup failed: " + e); }
            return I;
        }

        void Setup()
        {
            music = gameObject.AddComponent<AudioSource>();
            pour = gameObject.AddComponent<AudioSource>();
            sfx = gameObject.AddComponent<AudioSource>();
            music.clip = MakeMusic(); music.loop = true; music.Play();
            pour.clip = MakePour(); pour.loop = true; pour.volume = 0f; pour.Play();
            clickClip = MakeClick(); winClip = MakeWin(); failClip = MakeFail();
            ApplyVolumes();
        }

        public static void ApplyVolumes()
        {
            if (I == null || I.music == null) return;
            I.music.volume = SaveSystem.Data.music * 0.5f;
        }

        public static void Click() { if (I && I.sfx) I.sfx.PlayOneShot(I.clickClip, SaveSystem.Data.sfx); }
        public static void Win() { if (I && I.sfx) I.sfx.PlayOneShot(I.winClip, SaveSystem.Data.sfx); }
        public static void Fail() { if (I && I.sfx) I.sfx.PlayOneShot(I.failClip, SaveSystem.Data.sfx); }
        public static void SetPouring(bool on) { if (I) I.pouring = on; }

        void Update()
        {
            if (pour == null || SaveSystem.Data == null) return;
            float target = pouring ? SaveSystem.Data.sfx * 0.55f : 0f;
            pour.volume = Mathf.MoveTowards(pour.volume, target, Time.unscaledDeltaTime * 4f);
        }

        // ---------------- procedural clips ----------------
        static AudioClip Make(string n, float[] d, int rate)
        {
            var c = AudioClip.Create(n, d.Length, 1, rate, false);
            c.SetData(d, 0);
            return c;
        }

        static float Midi(int m) { return 440f * Mathf.Pow(2f, (m - 69) / 12f); }

        static void Note(float[] d, int start, float f, float dur, float amp, int rate, float decay)
        {
            int len = (int)(dur * rate);
            for (int k = 0; k < len; k++)
            {
                float t = k / (float)rate;
                float env = Mathf.Exp(-t * decay) * Mathf.Min(1f, k / 200f);
                float s = Mathf.Sin(2f * Mathf.PI * f * t) * 0.8f + Mathf.Sin(4f * Mathf.PI * f * t) * 0.15f;
                d[(start + k) % d.Length] += s * env * amp;
            }
        }

        static AudioClip MakeMusic()
        {
            const int rate = 22050;
            float step = 0.34f; int steps = 32; int spn = (int)(step * rate);
            var d = new float[spn * steps];
            int[][] chords = { new[] { 60, 64, 67, 71 }, new[] { 57, 60, 64, 67 }, new[] { 53, 57, 60, 64 }, new[] { 55, 59, 62, 65 } };
            int[] bass = { 36, 33, 29, 31 };
            int[] pat = { 0, 1, 2, 3, 2, 1, 3, 2 };
            for (int s = 0; s < steps; s++)
            {
                int chord = s / 8;
                Note(d, s * spn, Midi(chords[chord][pat[s % 8]]), 1.0f, 0.16f, rate, 3.2f);
                if (s % 8 == 0) Note(d, s * spn, Midi(bass[chord]), 2.2f, 0.22f, rate, 1.4f);
                if (s % 8 == 4) Note(d, s * spn, Midi(chords[chord][0] + 12), 1.2f, 0.06f, rate, 2.5f);
            }
            return Make("music", d, rate);
        }

        static AudioClip MakePour()
        {
            const int rate = 22050;
            var d = new float[rate];
            float y = 0f;
            for (int i = 0; i < d.Length; i++)
            {
                y = y * 0.90f + (Random.value * 2f - 1f) * 0.10f;
                d[i] = y * 1.6f;
            }
            return Make("pour", d, rate);
        }

        static AudioClip MakeClick()
        {
            const int rate = 22050;
            var d = new float[(int)(0.12f * rate)];
            Note(d, 0, 1200f, 0.1f, 0.5f, rate, 40f);
            return Make("click", d, rate);
        }

        static AudioClip MakeWin()
        {
            const int rate = 22050;
            var d = new float[(int)(1.4f * rate)];
            float[] f = { 523.25f, 659.25f, 783.99f, 1046.5f };
            for (int i = 0; i < f.Length; i++) Note(d, (int)(i * 0.11f * rate), f[i], 0.7f, 0.35f, rate, 4f);
            return Make("win", d, rate);
        }

        static AudioClip MakeFail()
        {
            const int rate = 22050;
            var d = new float[(int)(1.3f * rate)];
            float[] f = { 392f, 329.6f, 261.6f };
            for (int i = 0; i < f.Length; i++) Note(d, (int)(i * 0.18f * rate), f[i], 0.6f, 0.3f, rate, 4f);
            return Make("fail", d, rate);
        }
    }
}
