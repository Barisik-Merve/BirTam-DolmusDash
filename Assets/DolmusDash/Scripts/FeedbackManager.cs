using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DolmusDash
{
    /// <summary>
    /// Hissiyat (juice): kodla üretilen sesler, titreşim, ekran sarsıntısı ve uçan yazılar.
    /// </summary>
    public class FeedbackManager : MonoBehaviour
    {
        const int SampleRate = 44100;

        GameManager gm;
        AudioSource source;
        RectTransform fxLayer;
        float shake;
        Vector3 camBase;
        System.Random rng = new System.Random(42);

        AudioClip coin, correct, wrong, horn, crash, pothole, tip, click, pickup, swoosh, nearMiss, powerUp, streakUp, stageUp, beep, go, siren, splash, win, buy, brake;
        float punch;
        float baseSize;

        public void Init(GameManager manager, Transform canvas)
        {
            gm = manager;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            camBase = gm.Cam.transform.position;
            baseSize = gm.Cam.orthographicSize;
            fxLayer = UIFactory.Rect("FX", canvas, Vector2.zero, Vector2.one);
            BuildSounds();
        }

        // ---------- Olaylar ----------

        public void Coin() { Play(coin, 0.5f); }
        public void Click() { Play(click, 0.4f); }
        public void Swoosh() { Play(swoosh, 0.25f); }
        public void Pickup() { Play(pickup, 0.6f); }
        public void Tip() { Play(tip, 0.7f); }
        public void Correct() { Play(correct, 0.7f); }
        public void Horn() { Play(horn, 0.55f); }
        public void NearMiss() { Play(nearMiss, 0.6f); }
        public void PowerUp() { Play(powerUp, 0.7f); }
        public void StreakUp() { Play(streakUp, 0.7f); }
        public void StageUp() { Play(stageUp, 0.7f); }
        public void Beep(bool last) { Play(last ? go : beep, 0.6f); }
        public void Siren() { Play(siren, 0.45f); }
        public void Splash() { Play(splash, 0.7f); Vibrate(); }
        public void Win() { Play(win, 0.8f); }
        public void Buy() { Play(buy, 0.7f); }
        public void Brake() { Play(brake, 0.35f); }

        /// <summary>Kamera kısa bir an yakınlaşır (kıl payı, seri gibi anlarda).</summary>
        public void Punch(float amount)
        {
            punch = Mathf.Max(punch, amount);
        }

        public void Wrong()
        {
            Play(wrong, 0.6f);
            Vibrate();
        }

        public void Pothole()
        {
            Play(pothole, 0.8f);
            shake = Mathf.Max(shake, 0.35f);
            Vibrate();
        }

        public void Crash()
        {
            Play(crash, 0.9f);
            shake = 1f;
            Vibrate();
        }

        void Play(AudioClip clip, float volume)
        {
            if (clip != null && Save.Data.sound) source.PlayOneShot(clip, volume);
        }

        void Vibrate()
        {
#if UNITY_ANDROID || UNITY_IOS
            if (!Application.isEditor && Save.Data.vibration) Handheld.Vibrate();
#endif
        }

        void LateUpdate()
        {
            punch = Mathf.Max(0f, punch - Time.unscaledDeltaTime * 1.5f);
            gm.Cam.orthographicSize = baseSize - punch * 0.8f;
            if (shake > 0f)
            {
                shake = Mathf.Max(0f, shake - Time.unscaledDeltaTime * 2.5f);
                Vector2 o = Random.insideUnitCircle * shake * 0.5f;
                gm.Cam.transform.position = camBase + new Vector3(o.x, o.y, 0f);
            }
            else
            {
                gm.Cam.transform.position = camBase;
            }
        }

        // ---------- Uçan yazılar ----------

        /// <summary>Para tepsisinin ortasında yükselen yazı.</summary>
        public void FloatTray(string text, Color color)
        {
            float y = 1f - gm.Layout.TrayFrac * 0.62f;
            var t = MakeFloatText(text, color);
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, y);
            rt.sizeDelta = new Vector2(1000f, 100f);
            StartCoroutine(FloatRoutine(t, Vector2.zero));
        }

        /// <summary>Yoldaki bir noktanın üstünde yükselen yazı.</summary>
        public void FloatWorld(string text, Vector3 worldPos, Color color)
        {
            Vector2 screen = gm.Cam.WorldToScreenPoint(worldPos);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(fxLayer, screen, null, out Vector2 local);
            var t = MakeFloatText(text, color);
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(800f, 100f);
            StartCoroutine(FloatRoutine(t, local));
        }

        Text MakeFloatText(string text, Color color)
        {
            var t = UIFactory.Label("Float", fxLayer, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), text, 56, color,
                TextAnchor.MiddleCenter, FontStyle.Bold);
            var outline = t.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 1f, 1f, 0.9f);
            outline.effectDistance = new Vector2(3f, -3f);
            return t;
        }

        IEnumerator FloatRoutine(Text t, Vector2 start)
        {
            var rt = t.rectTransform;
            Color c0 = t.color;
            const float duration = 1.2f;
            float e = 0f;
            while (e < duration)
            {
                e += Time.unscaledDeltaTime;
                float k = e / duration;
                rt.anchoredPosition = start + new Vector2(0f, 150f * k);
                float a = 1f - Mathf.Clamp01((k - 0.55f) / 0.45f);
                t.color = new Color(c0.r, c0.g, c0.b, a);
                yield return null;
            }
            Destroy(t.gameObject);
        }

        // ---------- Ses sentezi (hazır ses dosyası gerekmez) ----------

        void BuildSounds()
        {
            coin = Make("coin", 0.18f, t =>
                Sine(t < 0.06f ? 1320f : 1760f, t) * Mathf.Exp(-t * 14f) * 0.6f);

            correct = Make("correct", 0.35f, t =>
                (t < 0.1f ? Sine(1046f, t) : Sine(1568f, t)) * Mathf.Exp(-(t < 0.1f ? t : t - 0.1f) * 9f) * 0.6f);

            wrong = Make("wrong", 0.32f, t =>
                Square(150f, t) * (1f - t / 0.32f) * 0.3f);

            horn = Make("horn", 0.4f, t =>
                (Square(370f, t) + Square(466f, t)) * 0.18f * Mathf.Clamp01(t * 40f) * Mathf.Clamp01((0.4f - t) * 20f));

            crash = Make("crash", 0.7f, t =>
                (Noise() * 0.7f + Sine(60f, t) * 0.5f) * Mathf.Exp(-t * 5f));

            pothole = Make("pothole", 0.22f, t =>
                (Sine(85f, t) * 0.8f + Noise() * 0.15f) * Mathf.Exp(-t * 14f));

            tip = Make("tip", 0.3f, t =>
            {
                float f = t < 0.1f ? 784f : t < 0.2f ? 988f : 1175f;
                return Sine(f, t) * Mathf.Exp(-(t % 0.1f) * 12f) * 0.5f;
            });

            click = Make("click", 0.05f, t => Sine(900f, t) * (1f - t / 0.05f) * 0.5f);

            pickup = Make("pickup", 0.22f, t =>
                Sine(t < 0.09f ? 660f : 990f, t) * Mathf.Exp(-(t < 0.09f ? t : t - 0.09f) * 10f) * 0.5f);

            swoosh = Make("swoosh", 0.12f, t =>
                Noise() * Mathf.Sin(Mathf.PI * t / 0.12f) * 0.25f);

            nearMiss = Make("nearMiss", 0.3f, t =>
                (Noise() * 0.3f + Sine(400f + t * 2400f, t) * 0.3f) * Mathf.Sin(Mathf.PI * t / 0.3f));

            powerUp = Make("powerUp", 0.32f, t =>
                Sine(520f + t * 1800f, t) * Mathf.Exp(-t * 4f) * 0.5f);

            streakUp = Make("streakUp", 0.5f, t =>
            {
                float f = t < 0.12f ? 784f : t < 0.24f ? 988f : t < 0.36f ? 1175f : 1568f;
                return Sine(f, t) * 0.45f * Mathf.Exp(-(t % 0.12f) * 6f);
            });

            stageUp = Make("stageUp", 0.6f, t =>
            {
                float f = t < 0.15f ? 523f : t < 0.3f ? 659f : 784f;
                return (Sine(f, t) * 0.4f + Sine(f * 2f, t) * 0.12f) * Mathf.Clamp01((0.6f - t) * 4f);
            });

            beep = Make("beep", 0.15f, t => Sine(660f, t) * Mathf.Clamp01((0.15f - t) * 20f) * 0.45f);
            go = Make("go", 0.35f, t => Sine(1320f, t) * Mathf.Clamp01((0.35f - t) * 8f) * 0.45f);

            siren = Make("siren", 0.9f, t =>
                Square(Mathf.Repeat(t, 0.45f) < 0.225f ? 740f : 590f, t) * 0.14f * Mathf.Clamp01((0.9f - t) * 6f));

            splash = Make("splash", 0.35f, t => Noise() * Mathf.Exp(-t * 9f) * 0.6f);

            win = Make("win", 0.9f, t =>
            {
                float f = t < 0.15f ? 523f : t < 0.3f ? 659f : t < 0.45f ? 784f : 1046f;
                return (Sine(f, t) * 0.4f + Sine(f * 1.5f, t) * 0.12f) * Mathf.Clamp01((0.9f - t) * 3f);
            });

            brake = Make("brake", 0.45f, t =>
                (Noise() * 0.35f + Square(1900f + Mathf.Sin(t * 60f) * 150f, t) * 0.08f) * Mathf.Clamp01(t * 30f) * Mathf.Clamp01((0.45f - t) * 5f));

            buy = Make("buy", 0.3f, t => (Sine(t < 0.1f ? 1568f : 2093f, t)) * Mathf.Exp(-(t % 0.1f) * 10f) * 0.4f);
        }

        static float Sine(float f, float t) => Mathf.Sin(2f * Mathf.PI * f * t);
        static float Square(float f, float t) => Mathf.Repeat(f * t, 1f) < 0.5f ? 1f : -1f;
        float Noise() => (float)(rng.NextDouble() * 2.0 - 1.0);

        static AudioClip Make(string name, float duration, System.Func<float, float> wave)
        {
            int n = Mathf.CeilToInt(SampleRate * duration);
            var data = new float[n];
            for (int i = 0; i < n; i++) data[i] = Mathf.Clamp(wave(i / (float)SampleRate), -1f, 1f);
            var clip = AudioClip.Create(name, n, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
