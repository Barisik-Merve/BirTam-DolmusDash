using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace DolmusDash
{
    /// <summary>
    /// Oyun içi arayüz: üst çubuk (puan, mesafe, kasa, seri, kalpler, mola), geri sayım,
    /// aşama bildirimi, kısa bildirimler (toast), mola ekranı ve sonuç ekranı.
    /// </summary>
    public class HudUI : MonoBehaviour
    {
        public const float TopBarFrac = 0.06f;
        const int HeartSlots = 5;
        static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        GameManager gm;
        GameObject topBar;
        Text scoreText, kmText, cashText, streakLabel;
        Image[] hearts;
        Image[] streakDots;
        RectTransform scoreRT;
        int lastScore;
        float scorePop;

        public RectTransform CashIcon { get; private set; }
        public BrakeButton Brake { get; private set; }
        RectTransform retryRT;

        GameObject pausePanel, overPanel;
        Text overTitle, overSub, overScore, overRecord, overEarned;
        Text statCash, statServed, statKm, statNear;
        Image[] overStars;
        GameObject starsRow, nextButton;
        RectTransform overCard;

        Text countdownText;
        RectTransform countdownRT;
        GameObject banner;
        Image bannerBg;
        Text bannerTitle, bannerSub;
        Coroutine bannerRoutine;

        Image toastBg;
        Text toastText;
        readonly Queue<string> toasts = new Queue<string>();
        bool toastBusy;

        public void Build(GameManager manager, Transform canvas)
        {
            gm = manager;
            BuildTopBar(canvas);
            Brake = BrakeButton.Create(gm, canvas);
            BuildCountdownAndBanner(canvas);
            BuildPause(canvas);
            BuildResult(canvas);
            BuildToast(canvas);
            HideAll();
        }

        // ================= Üst çubuk =================

        void BuildTopBar(Transform canvas)
        {
            // Çubuğun arka planı çentiğin arkasına kadar uzanır, içerik ise güvenli alanda kalır
            float safeTop = UIFactory.SafeTop;
            var barImg = UIFactory.Panel("TopBar", canvas, new Vector2(0f, 1f - TopBarFrac - safeTop), Vector2.one, Palette.Asphalt);
            topBar = barImg.gameObject;
            var bar = UIFactory.Rect("TopBarContent", barImg.transform,
                new Vector2(UIFactory.SafeLeft, 0f), new Vector2(1f - UIFactory.SafeRight, TopBarFrac / (TopBarFrac + safeTop)));

            UIFactory.Icon("StarIcon", bar, new Vector2(0.02f, 0.18f), new Vector2(0.075f, 0.82f), SpriteFactory.Star, Palette.Yellow);
            scoreText = UIFactory.Label("Score", bar, new Vector2(0.085f, 0.38f), new Vector2(0.32f, 1f), "0", 44, Palette.Yellow, TextAnchor.MiddleLeft, FontStyle.Bold);
            scoreRT = scoreText.rectTransform;
            kmText = UIFactory.Label("Km", bar, new Vector2(0.085f, 0.02f), new Vector2(0.32f, 0.42f), "0,0 km", 24, Palette.MutedDark, TextAnchor.MiddleLeft);

            CashIcon = UIFactory.Icon("CashIcon", bar, new Vector2(0.3f, 0.2f), new Vector2(0.35f, 0.8f), SpriteFactory.Coin(1), Color.white).rectTransform;
            UIFactory.Label("CashLabel", bar, new Vector2(0.36f, 0.52f), new Vector2(0.54f, 0.96f), "KASA", 22, Palette.MutedDark, TextAnchor.MiddleLeft, FontStyle.Bold);
            cashText = UIFactory.Label("Cash", bar, new Vector2(0.36f, 0.04f), new Vector2(0.54f, 0.56f), "0 TL", 32, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);

            streakLabel = UIFactory.Label("StreakLabel", bar, new Vector2(0.52f, 0.52f), new Vector2(0.67f, 0.96f), "SERİ", 22, Palette.MutedDark, TextAnchor.MiddleCenter, FontStyle.Bold);
            streakDots = new Image[5];
            for (int i = 0; i < streakDots.Length; i++)
            {
                float x0 = 0.535f + i * 0.026f;
                streakDots[i] = UIFactory.Icon("Dot" + i, bar, new Vector2(x0, 0.14f), new Vector2(x0 + 0.02f, 0.46f), SpriteFactory.Circle, Palette.Gray);
            }

            hearts = new Image[HeartSlots];
            for (int i = 0; i < hearts.Length; i++)
            {
                float x0 = 0.675f + i * 0.043f;
                hearts[i] = UIFactory.Icon("Heart" + i, bar, new Vector2(x0, 0.22f), new Vector2(x0 + 0.04f, 0.78f), SpriteFactory.Heart, Palette.Coral);
            }
            UIFactory.Button("Pause", bar, new Vector2(0.895f, 0.14f), new Vector2(0.98f, 0.86f), Palette.Panel3,
                "II", 34, Palette.Cream, () => gm.TogglePause());
        }

        public void ShowHud(bool show)
        {
            topBar.SetActive(show);
            Brake.SetVisible(show);
        }

        // ================= Geri sayım, bildirim, toast =================

        void BuildCountdownAndBanner(Transform canvas)
        {
            float roadMid = (1f - gm.Layout.TrayFrac) * 0.55f;
            countdownText = UIFactory.Label("Countdown", canvas, new Vector2(0f, roadMid - 0.08f), new Vector2(1f, roadMid + 0.08f), "", 200, Palette.Yellow, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddOutline(countdownText, new Color(0.1f, 0.12f, 0.17f, 0.9f), 5f);
            countdownRT = countdownText.rectTransform;

            bannerBg = UIFactory.Panel("Banner", canvas, new Vector2(0.1f, roadMid - 0.035f), new Vector2(0.9f, roadMid + 0.045f), Palette.Yellow, true);
            UIFactory.AddShadow(bannerBg, 8f, 0.35f);
            bannerBg.raycastTarget = false;
            banner = bannerBg.gameObject;
            bannerTitle = UIFactory.Label("Title", banner.transform, new Vector2(0.04f, 0.45f), new Vector2(0.96f, 0.95f), "", 44, Palette.Asphalt, TextAnchor.MiddleCenter, FontStyle.Bold);
            bannerSub = UIFactory.Label("Sub", banner.transform, new Vector2(0.04f, 0.06f), new Vector2(0.96f, 0.48f), "", 26, Palette.Asphalt, TextAnchor.MiddleCenter);
            banner.SetActive(false);
        }

        void BuildToast(Transform canvas)
        {
            float y = 1f - TopBarFrac - UIFactory.SafeTop;
            toastBg = UIFactory.Panel("Toast", canvas, new Vector2(0.05f, y - 0.06f), new Vector2(0.95f, y - 0.01f), Palette.Asphalt, true);
            UIFactory.AddShadow(toastBg, 6f, 0.4f);
            toastBg.raycastTarget = false;
            UIFactory.Icon("ToastIcon", toastBg.transform, new Vector2(0.02f, 0.15f), new Vector2(0.09f, 0.85f), SpriteFactory.Check, Palette.Hex("7FD1A6"));
            toastText = UIFactory.Label("Text", toastBg.transform, new Vector2(0.11f, 0f), new Vector2(0.98f, 1f), "", 28, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            toastBg.gameObject.SetActive(false);
        }

        /// <summary>Bildirimin menülerin de üstünde görünmesi için en öne alır.</summary>
        public void BringToastToFront()
        {
            toastBg.transform.SetAsLastSibling();
        }

        /// <summary>Ekranın üstünde kısa süreli bildirim (görev tamamlandı gibi).</summary>
        public void Toast(string text)
        {
            toasts.Enqueue(text);
            if (!toastBusy) StartCoroutine(ToastRoutine());
        }

        IEnumerator ToastRoutine()
        {
            toastBusy = true;
            var rt = toastBg.rectTransform;
            while (toasts.Count > 0)
            {
                toastText.text = toasts.Dequeue();
                toastBg.gameObject.SetActive(true);
                float t = 0f;
                const float d = 2.6f;
                while (t < d)
                {
                    t += Time.unscaledDeltaTime;
                    float inK = Mathf.Clamp01(t / 0.25f), outK = Mathf.Clamp01((d - t) / 0.3f);
                    rt.anchoredPosition = new Vector2(0f, (1f - EaseOutBack(inK)) * 120f);
                    SetAlpha(toastBg, 0.95f * outK);
                    SetAlpha(toastText, outK);
                    yield return null;
                }
                toastBg.gameObject.SetActive(false);
            }
            toastBusy = false;
        }

        public void SetCountdown(string text, float pop)
        {
            countdownText.text = text;
            countdownRT.localScale = Vector3.one * (1f + pop * 0.5f);
            var c = countdownText.color;
            c.a = 1f - pop * 0.3f;
            countdownText.color = c;
        }

        public void ShowBanner(string title, string sub, Color color)
        {
            if (bannerRoutine != null) StopCoroutine(bannerRoutine);
            bannerRoutine = StartCoroutine(BannerRoutine(title, sub, color));
        }

        IEnumerator BannerRoutine(string title, string sub, Color color)
        {
            bannerTitle.text = title;
            bannerSub.text = sub;
            bannerBg.color = color;
            banner.SetActive(true);
            var rt = bannerBg.rectTransform;
            float t = 0f;
            const float d = 1.9f;
            while (t < d)
            {
                t += Time.unscaledDeltaTime;
                float inK = Mathf.Clamp01(t / 0.25f);
                float outK = Mathf.Clamp01((d - t) / 0.3f);
                float s = Mathf.Lerp(0.6f, 1f, EaseOutBack(inK));
                rt.localScale = new Vector3(s, s, 1f) * Mathf.Lerp(0.9f, 1f, outK);
                SetAlpha(bannerBg, 0.92f * outK);
                SetAlpha(bannerTitle, outK);
                SetAlpha(bannerSub, outK);
                yield return null;
            }
            banner.SetActive(false);
        }

        // ================= Mola =================

        void BuildPause(Transform canvas)
        {
            pausePanel = Overlay("Pause", canvas, 0.97f);
            var pz = UIFactory.SafeRect(pausePanel.transform);
            UIFactory.Icon("TeaIcon", pz, new Vector2(0.4f, 0.66f), new Vector2(0.6f, 0.78f), SpriteFactory.Tea, Color.white);
            UIFactory.Label("Title", pz, new Vector2(0.05f, 0.56f), new Vector2(0.95f, 0.66f), "Çay molası", 100, Palette.Yellow, TextAnchor.MiddleCenter, FontStyle.Bold);
            var resume = UIFactory.Button("Resume", pz, new Vector2(0.2f, 0.42f), new Vector2(0.8f, 0.52f), Palette.Yellow, "DEVAM", 64, Palette.Asphalt, () => gm.TogglePause());
            UIFactory.AddShadow(resume.targetGraphic, 8f, 0.4f);
            UIFactory.Button("Menu", pz, new Vector2(0.2f, 0.29f), new Vector2(0.8f, 0.38f), Palette.Panel3, "ANA MENÜ", 50, Palette.Cream, () => gm.GoToMenu());
        }

        // ================= Sonuç ekranı =================

        void BuildResult(Transform canvas)
        {
            overPanel = Overlay("Result", canvas, 0.97f);
            var o = UIFactory.SafeRect(overPanel.transform);

            var card = UIFactory.Panel("Card", o, new Vector2(0.06f, 0.24f), new Vector2(0.94f, 0.9f), Palette.Panel2, true);
            UIFactory.AddShadow(card, 10f, 0.45f);
            overCard = card.rectTransform;
            var c = card.transform;

            overTitle = UIFactory.Label("Title", c, new Vector2(0.04f, 0.88f), new Vector2(0.96f, 0.98f), "", 66, Palette.Yellow, TextAnchor.MiddleCenter, FontStyle.Bold);
            overTitle.resizeTextForBestFit = true; // uzun başlık ("Yolcular beklemekten bıktı!") tek satıra sığsın
            overTitle.resizeTextMinSize = 36;
            overTitle.resizeTextMaxSize = 66;
            overTitle.verticalOverflow = VerticalWrapMode.Truncate;
            overSub = UIFactory.Label("Sub", c, new Vector2(0.04f, 0.82f), new Vector2(0.96f, 0.885f), "", 34, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Italic);

            starsRow = UIFactory.Rect("Stars", c, new Vector2(0.2f, 0.69f), new Vector2(0.8f, 0.82f)).gameObject;
            overStars = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                float x0 = i * 0.34f;
                overStars[i] = UIFactory.Icon("Star" + i, starsRow.transform, new Vector2(x0, 0f), new Vector2(x0 + 0.32f, 1f), SpriteFactory.Star, Palette.Panel3);
            }

            UIFactory.Icon("ScoreStar", c, new Vector2(0.2f, 0.585f), new Vector2(0.32f, 0.69f), SpriteFactory.Star, Palette.Yellow);
            overScore = UIFactory.Label("Score", c, new Vector2(0.3f, 0.575f), new Vector2(0.85f, 0.7f), "", 96, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            overRecord = UIFactory.Label("Record", c, new Vector2(0.04f, 0.525f), new Vector2(0.96f, 0.58f), "", 36, Palette.Yellow, TextAnchor.MiddleCenter, FontStyle.Bold);

            statCash = StatBox(c, 0, 0, SpriteFactory.Coin(1), Color.white, "Kasa");
            statServed = StatBox(c, 1, 0, SpriteFactory.Portrait(PassengerKind.Normal), Color.white, "Doğru yolcu");
            statKm = StatBox(c, 0, 1, SpriteFactory.DolmusSkin(Garage.Skins[0]), Color.white, "Mesafe");
            statNear = StatBox(c, 1, 1, SpriteFactory.Swipe, Palette.Yellow, "Kıl payı / simit");

            var earnedBg = UIFactory.Panel("Earned", c, new Vector2(0.12f, 0.025f), new Vector2(0.88f, 0.1f), Palette.Hex("2F4A3C"), true);
            UIFactory.Icon("Coin", earnedBg.transform, new Vector2(0.03f, 0.12f), new Vector2(0.13f, 0.88f), SpriteFactory.Coin(1), Color.white);
            overEarned = UIFactory.Label("Text", earnedBg.transform, new Vector2(0.15f, 0f), new Vector2(0.98f, 1f), "", 34, Palette.Hex("B8F0CF"), TextAnchor.MiddleLeft, FontStyle.Bold);
            // İki satıra sığmazsa yalnız gerektiği kadar küçülür (hat ödülü satırı)
            overEarned.resizeTextForBestFit = true;
            overEarned.resizeTextMinSize = 24;
            overEarned.resizeTextMaxSize = 34;

            var retry = UIFactory.Button("Retry", o, new Vector2(0.06f, 0.125f), new Vector2(0.49f, 0.215f), Palette.Yellow, "TEKRAR", 52, Palette.Asphalt, () => gm.StartGame());
            UIFactory.AddShadow(retry.targetGraphic, 8f, 0.4f);
            retryRT = (RectTransform)retry.transform;
            var next = UIFactory.Button("Next", o, new Vector2(0.51f, 0.125f), new Vector2(0.94f, 0.215f), Palette.Hex("7FD1A6"), "SONRAKİ HAT", 44, Palette.Asphalt, () => gm.NextRoute());
            UIFactory.AddShadow(next.targetGraphic, 8f, 0.4f);
            nextButton = next.gameObject;
            UIFactory.Button("Menu", o, new Vector2(0.25f, 0.035f), new Vector2(0.75f, 0.1f), Palette.Panel3, "ANA MENÜ", 42, Palette.Cream, () => gm.GoToMenu());
        }

        Text StatBox(Transform parent, int col, int row, Sprite icon, Color tint, string label)
        {
            float x0 = 0.05f + col * 0.46f, x1 = x0 + 0.44f;
            float y1 = 0.5f - row * 0.2f, y0 = y1 - 0.18f;
            var box = UIFactory.Panel("Stat" + col + row, parent, new Vector2(x0, y0), new Vector2(x1, y1), new Color(1f, 1f, 1f, 0.06f), true);
            var b = box.transform;
            UIFactory.Icon("Icon", b, new Vector2(0.05f, 0.2f), new Vector2(0.3f, 0.8f), icon, tint);
            UIFactory.Label("Label", b, new Vector2(0.33f, 0.52f), new Vector2(0.98f, 0.92f), label, 26, Palette.MutedDark, TextAnchor.MiddleLeft);
            return UIFactory.Label("Value", b, new Vector2(0.33f, 0.08f), new Vector2(0.98f, 0.56f), "", 40, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        public void ShowResult(RunResult r)
        {
            StartCoroutine(ResultRoutine(r));
        }

        IEnumerator ResultRoutine(RunResult r)
        {
            yield return new WaitForSecondsRealtime(r.Won ? 1.2f : 0.9f);
            if (gm.State != GameState.GameOver) yield break;
            HideAll();
            banner.SetActive(false);
            var s = gm.Score;

            overTitle.text = r.Title;
            overTitle.color = r.Won ? Palette.Hex("7FD1A6") : Palette.Yellow;
            overSub.text = r.IsRoute ? gm.Route.City + " · " + gm.Route.Name : "Serbest sefer · Unvanın: " + s.Rank;
            starsRow.SetActive(r.IsRoute);
            foreach (var st in overStars) { st.color = Palette.Panel3; st.rectTransform.localScale = Vector3.one; }

            statCash.text = s.Revenue + " TL";
            statServed.text = s.Served + (r.IsRoute ? " / " + gm.Route.Goal : "") + (s.Mistakes > 0 ? "  (" + s.Mistakes + " hata)" : "");
            statKm.text = Km() + " km";
            statNear.text = s.NearMisses + " / " + s.Simits;

            if (r.IsRoute)
                overRecord.text = r.Won ? (r.NewStars ? "YENİ YILDIZ REKORU!" : "Yıldızlar: hatasız = 3, 1 hata = 2") : "Hedefe ulaşamadın, tekrar dene!";
            else
                overRecord.text = r.NewBest ? "YENİ REKOR!" : "En iyi: " + s.Best;
            overRecord.color = (r.NewBest || r.NewStars) ? Palette.Yellow : Palette.MutedDark;

            // Hat ödülü varsa iki satır: ödülün toplam kazanca dahil olduğu açıkça okunsun
            overEarned.text = r.RouteReward > 0
                ? "+" + r.Earned + " TL (" + r.RouteReward + " TL hat ödülü dahil)\nCüzdan toplamı: " + Save.Data.wallet + " TL"
                : "Cüzdana +" + r.Earned + " TL   ·   Toplam: " + Save.Data.wallet + " TL";

            bool hasNext = r.IsRoute && r.Won && gm.Route.Index + 1 < Routes.All.Length;
            nextButton.SetActive(hasNext);
            // TEKRAR tek başınaysa ortada, SONRAKİ HAT varsa yan yana eşit
            retryRT.anchorMin = new Vector2(hasNext ? 0.06f : 0.25f, 0.125f);
            retryRT.anchorMax = new Vector2(hasNext ? 0.49f : 0.75f, 0.215f);
            overPanel.SetActive(true);

            float t = 0f;
            while (t < 0.8f)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / 0.8f);
                overScore.text = Mathf.RoundToInt(s.Score * EaseOutCubic(k)).ToString();
                overCard.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, EaseOutBack(Mathf.Clamp01(t / 0.35f)));
                yield return null;
            }
            overScore.text = s.Score.ToString();

            // Yıldızlar tek tek yanar
            if (r.IsRoute && r.Won)
            {
                for (int i = 0; i < r.Stars; i++)
                {
                    overStars[i].color = Palette.Yellow;
                    gm.Feedback.Coin();
                    float st = 0f;
                    while (st < 0.25f)
                    {
                        st += Time.unscaledDeltaTime;
                        overStars[i].rectTransform.localScale = Vector3.one * (1f + Mathf.Sin(Mathf.Clamp01(st / 0.25f) * Mathf.PI) * 0.35f);
                        yield return null;
                    }
                    overStars[i].rectTransform.localScale = Vector3.one;
                }
            }
            gm.CanRestart = true;
        }

        // ================= Göster / gizle =================

        GameObject Overlay(string name, Transform canvas, float alpha)
        {
            var c = Palette.Asphalt;
            c.a = alpha;
            return UIFactory.Panel(name, canvas, Vector2.zero, Vector2.one, c).gameObject;
        }

        public void HideAll()
        {
            pausePanel.SetActive(false);
            overPanel.SetActive(false);
            banner.SetActive(false);
            countdownText.text = "";
        }

        public void ShowPause(bool show)
        {
            pausePanel.SetActive(show);
        }

        string Km()
        {
            return (gm.Score.Meters / 1000f).ToString("0.0", Tr);
        }

        void Update()
        {
            if (gm == null) return;
            var s = gm.Score;

            if (s.Score != lastScore)
            {
                if (s.Score > lastScore + 1) scorePop = 1f;
                lastScore = s.Score;
            }
            scorePop = Mathf.Max(0f, scorePop - Time.unscaledDeltaTime * 4f);
            scoreRT.localScale = Vector3.one * (1f + scorePop * 0.25f);
            scoreText.text = s.Score.ToString();
            kmText.text = gm.Route != null ? s.Served + "/" + gm.Route.Goal + " yolcu" : Km() + " km";
            cashText.text = s.Revenue + " TL";

            bool doubled = s.Multiplier > 1;
            streakLabel.text = doubled ? "SERİ x2!" : "SERİ";
            streakLabel.color = doubled ? Palette.Yellow : Palette.MutedDark;
            int filled = Mathf.Min(s.Streak, streakDots.Length);
            for (int i = 0; i < streakDots.Length; i++)
                streakDots[i].color = i < filled ? (doubled ? Palette.Yellow : Palette.Hex("7FD1A6")) : Palette.Panel3;

            int max = s.MaxHearts;
            for (int i = 0; i < hearts.Length; i++)
            {
                bool slot = i < max;
                if (hearts[i].gameObject.activeSelf != slot) hearts[i].gameObject.SetActive(slot);
                if (!slot) continue;
                hearts[i].color = i < s.Hearts ? Palette.Coral : Palette.Panel3;
                float beat = (i < s.Hearts && s.Hearts == 1) ? 1f + Mathf.Abs(Mathf.Sin(Time.unscaledTime * 6f)) * 0.15f : 1f;
                hearts[i].rectTransform.localScale = Vector3.one * beat;
            }
        }

        // ================= Yardımcılar =================

        public static void SetAlpha(Graphic g, float a)
        {
            var c = g.color;
            c.a = a;
            g.color = c;
        }

        public static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        public static float EaseOutCubic(float x)
        {
            return 1f - Mathf.Pow(1f - x, 3f);
        }
    }
}
