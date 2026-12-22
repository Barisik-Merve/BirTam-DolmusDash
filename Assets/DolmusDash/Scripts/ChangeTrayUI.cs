using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DolmusDash
{
    /// <summary>
    /// Ekranın üst yarısındaki para tepsisi: yolcu portresi ve konuşma balonu, uzatılan banknot,
    /// sabır çubuğu, tarife, seçilen paralar ("50 + 20 = 70 TL"), para butonları, Geri al ve VER.
    /// </summary>
    public class ChangeTrayUI : MonoBehaviour
    {
        static readonly int[] Values = { 1, 5, 10, 20, 50 };

        GameManager gm;
        Transform canvasRoot;
        Text kindText, phraseText, hintText, paidText, tariffText, selectedText, stageText, slowText, queueText, patienceSecText, giveLabel;
        Image giveImg;
        Image portrait, paidNote, patienceFill, selectedPanel, queueBadge;
        RectTransform patienceFillRT, patienceBarRT;
        Button[] coinButtons;
        Button undoButton, giveButton;
        GameObject paidGroup;
        readonly StringBuilder sb = new StringBuilder();
        int lastSelectedCount = -1;
        Passenger lastPassenger;
        bool lastExample;
        float bubblePop;
        RectTransform bubbleRT;

        public void Build(GameManager manager, Transform canvas)
        {
            gm = manager;
            canvasRoot = canvas;
            float top = 1f - HudUI.TopBarFrac - UIFactory.SafeTop; // çentikli ekranda üst çubuk biraz uzar
            float bottom = 1f - gm.Layout.TrayFrac;

            var trayImg = UIFactory.Panel("Tray", canvas, new Vector2(0f, bottom), new Vector2(1f, top), Palette.Cream);
            var tray = trayImg.transform;

            var edge = UIFactory.Panel("RoadEdge", tray, new Vector2(0f, 0f), new Vector2(1f, 0f), Palette.Yellow);
            edge.rectTransform.offsetMax = new Vector2(0f, 12f);
            var edgeShadow = UIFactory.Panel("RoadEdgeShadow", tray, new Vector2(0f, 0f), new Vector2(1f, 0f), new Color(0f, 0f, 0f, 0.25f));
            edgeShadow.rectTransform.offsetMin = new Vector2(0f, -10f);
            edgeShadow.rectTransform.offsetMax = new Vector2(0f, 0f);
            edgeShadow.raycastTarget = false;

            // --- Yolcu portresi ---
            var ring = UIFactory.Icon("PortraitRing", tray, new Vector2(0.02f, 0.675f), new Vector2(0.17f, 0.975f), SpriteFactory.Circle, Color.white);
            UIFactory.AddShadow(ring, 4f, 0.2f);
            portrait = UIFactory.Icon("Portrait", ring.transform, Vector2.zero, Vector2.one, SpriteFactory.Portrait(PassengerKind.Normal), Color.white);
            UIFactory.Inset(portrait.rectTransform, 6f);
            queueBadge = UIFactory.Icon("QueueBadge", ring.transform, new Vector2(0.62f, 0.62f), new Vector2(1.05f, 1.05f), SpriteFactory.Circle, Palette.Coral);
            queueText = UIFactory.Label("QueueText", queueBadge.transform, Vector2.zero, Vector2.one, "+1", 28, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);

            // --- Konuşma balonu ---
            var bubble = UIFactory.Panel("Bubble", tray, new Vector2(0.185f, 0.675f), new Vector2(0.665f, 0.975f), Color.white, true);
            UIFactory.AddShadow(bubble, 5f, 0.15f);
            bubbleRT = bubble.rectTransform;
            kindText = UIFactory.Label("Kind", bubble.transform, new Vector2(0.06f, 0.68f), new Vector2(0.96f, 0.95f), "", 24, Palette.Teal, TextAnchor.MiddleLeft, FontStyle.Bold);
            phraseText = UIFactory.Label("Phrase", bubble.transform, new Vector2(0.06f, 0.06f), new Vector2(0.96f, 0.72f), "", 52, Palette.Asphalt, TextAnchor.MiddleLeft, FontStyle.Bold);
            FitText(phraseText, 28, 56); // "İki tam, bir öğrenci!" gibi uzun sözler taşmasın
            hintText = UIFactory.Label("Hint", bubble.transform, new Vector2(0.06f, 0.04f), new Vector2(0.96f, 0.32f), "", 24, Palette.Body, TextAnchor.MiddleLeft);

            // --- Uzatılan banknot ---
            paidGroup = UIFactory.Rect("Paid", tray, new Vector2(0.68f, 0.675f), new Vector2(0.98f, 0.975f)).gameObject;
            UIFactory.Label("PaidLabel", paidGroup.transform, new Vector2(0f, 0.76f), new Vector2(1f, 1f), "Verdiği", 30, Palette.Body, TextAnchor.MiddleCenter, FontStyle.Bold);
            paidNote = UIFactory.Icon("PaidNote", paidGroup.transform, new Vector2(0f, 0f), new Vector2(1f, 0.78f), SpriteFactory.NoteWhite, Palette.Green);
            paidText = UIFactory.Label("PaidAmount", paidNote.transform, Vector2.zero, Vector2.one, "", 60, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            FitText(paidText, 30, 60);
            UIFactory.AddOutline(paidText, new Color(0f, 0f, 0f, 0.35f));

            // --- Sabır çubuğu ---
            var bar = UIFactory.Panel("PatienceBg", tray, new Vector2(0.025f, 0.612f), new Vector2(0.86f, 0.652f), Palette.Line, true);
            patienceSecText = UIFactory.Label("PatienceSec", tray, new Vector2(0.865f, 0.597f), new Vector2(0.98f, 0.667f), "", 34, Palette.Coral, TextAnchor.MiddleCenter, FontStyle.Bold);
            bar.pixelsPerUnitMultiplier = 3f;
            patienceBarRT = bar.rectTransform;
            patienceFill = UIFactory.Panel("PatienceFill", bar.transform, Vector2.zero, Vector2.one, Palette.Yellow, true);
            patienceFill.pixelsPerUnitMultiplier = 3f;
            patienceFillRT = patienceFill.rectTransform;

            // --- Tarife ve seçilen paralar ---
            var tariff = UIFactory.Panel("TariffBox", tray, new Vector2(0.025f, 0.505f), new Vector2(0.45f, 0.595f), Palette.Sand, true);
            tariffText = UIFactory.Label("Tariff", tariff.transform, new Vector2(0.03f, 0f), new Vector2(0.97f, 1f), "", 34, Palette.Asphalt, TextAnchor.MiddleCenter, FontStyle.Bold);
            FitText(tariffText, 22, 34);
            selectedPanel = UIFactory.Panel("SelectedBox", tray, new Vector2(0.47f, 0.5f), new Vector2(0.975f, 0.6f), Color.white, true);
            UIFactory.AddShadow(selectedPanel, 3f, 0.15f);
            selectedText = UIFactory.Label("Selected", selectedPanel.transform, new Vector2(0.03f, 0f), new Vector2(0.97f, 1f), "", 36, Palette.Asphalt, TextAnchor.MiddleCenter, FontStyle.Bold);
            FitText(selectedText, 22, 36);

            // Hedef / aşama satırı: kısa ve okunur (şehir ve saat, aşama duyurusunda gösterilir)
            stageText = UIFactory.Label("Stage", tray, new Vector2(0.03f, 0.447f), new Vector2(0.55f, 0.5f), "", 32, Palette.Asphalt, TextAnchor.MiddleLeft, FontStyle.Bold);
            slowText = UIFactory.Label("Slow", tray, new Vector2(0.5f, 0.447f), new Vector2(0.97f, 0.5f), "", 26, Palette.Coral, TextAnchor.MiddleRight, FontStyle.Bold);
            FitText(slowText, 18, 26);

            // --- Para butonları ---
            var row = UIFactory.Rect("Coins", tray, new Vector2(0.02f, 0.235f), new Vector2(0.98f, 0.445f));
            coinButtons = new Button[Values.Length];
            for (int i = 0; i < Values.Length; i++)
            {
                int v = Values[i];
                bool isCoin = v < 10;
                float x0 = i * 0.2f + 0.01f, x1 = (i + 1) * 0.2f - 0.01f;
                Sprite sp = isCoin ? SpriteFactory.Coin(i) : SpriteFactory.NoteWhite;
                Color tint = isCoin ? Color.white : v == 10 ? Palette.Brown : v == 20 ? Palette.Blue : Palette.Green;
                Color fg = isCoin ? Palette.Hex("5A4300") : Palette.Cream;
                var b = UIFactory.Button("Coin" + v, row, new Vector2(x0, 0.04f), new Vector2(x1, 0.96f), tint,
                    isCoin ? v + "\nTL" : v + " TL", isCoin ? 40 : 40, fg, null, sp);
                var label = b.GetComponentInChildren<Text>();
                label.lineSpacing = 0.8f;
                if (!isCoin) UIFactory.AddOutline(label, new Color(0f, 0f, 0f, 0.35f));
                var rt = (RectTransform)b.transform;
                b.onClick.AddListener(() =>
                {
                    if (gm.Fares.AddCoin(v)) FlyCoin(rt, sp, tint);
                });
                coinButtons[i] = b;
            }

            // --- Geri al ve VER ---
            // GERİ AL sade: hafif zemin, gölgesiz
            undoButton = UIFactory.Button("Undo", tray, new Vector2(0.025f, 0.035f), new Vector2(0.31f, 0.215f), new Color(0f, 0f, 0f, 0.07f),
                "Geri al", 36, Palette.Body, () => gm.Fares.Undo());
            // VER: aktifken sarı dolgu + koyu yazı, pasifken okunur gri. Renk cevabın doğruluğunu söylemez.
            giveButton = UIFactory.Button("Give", tray, new Vector2(0.33f, 0.035f), new Vector2(0.975f, 0.215f), Palette.Yellow,
                "VER", 66, Palette.Asphalt, () => gm.Fares.Give());
            UIFactory.AddShadow(giveButton.targetGraphic, 6f, 0.3f);
            giveImg = (Image)giveButton.targetGraphic;
            giveLabel = giveButton.GetComponentInChildren<Text>();
            var gc = giveButton.colors;
            gc.disabledColor = Color.white; // gri tonu kendimiz veriyoruz (soluk değil, okunur)
            giveButton.colors = gc;
        }

        static void FitText(Text t, int min, int max)
        {
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = min;
            t.resizeTextMaxSize = max;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
        }

        void FlyCoin(RectTransform from, Sprite sprite, Color tint)
        {
            var img = UIFactory.Icon("FlyingCoin", canvasRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), sprite, tint);
            img.rectTransform.sizeDelta = new Vector2(110f, 110f);
            StartCoroutine(FlyRoutine(img, from.position, selectedPanel.rectTransform.position));
        }

        IEnumerator FlyRoutine(Image img, Vector3 a, Vector3 b)
        {
            float t = 0f;
            const float d = 0.28f;
            while (t < d)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / d);
                Vector3 p = Vector3.Lerp(a, b, k);
                p.y += Mathf.Sin(k * Mathf.PI) * 60f;
                img.rectTransform.position = p;
                img.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 0.5f, k);
                yield return null;
            }
            Destroy(img.gameObject);
            bubblePop = 0f;
            selectedPanel.transform.localScale = Vector3.one * 1.08f;
        }

        /// <summary>Doğru para üstünden sonra kasaya uçan paralar.</summary>
        public void CashBurst(int count)
        {
            var target = gm.Hud.CashIcon;
            for (int i = 0; i < count; i++)
            {
                var img = UIFactory.Icon("BurstCoin", canvasRoot, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), SpriteFactory.Coin(1), Color.white);
                img.rectTransform.sizeDelta = new Vector2(70f, 70f);
                Vector3 start = selectedPanel.rectTransform.position + (Vector3)(Random.insideUnitCircle * 60f);
                StartCoroutine(BurstRoutine(img, start, target, i * 0.05f));
            }
        }

        IEnumerator BurstRoutine(Image img, Vector3 a, RectTransform target, float delay)
        {
            img.rectTransform.position = a;
            img.enabled = false;
            yield return new WaitForSecondsRealtime(delay);
            img.enabled = true;
            Vector3 mid = a + new Vector3(Random.Range(-120f, 120f), Random.Range(80f, 200f), 0f);
            float t = 0f;
            const float d = 0.55f;
            while (t < d)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / d);
                Vector3 b = target.position;
                Vector3 p = Vector3.Lerp(Vector3.Lerp(a, mid, k), Vector3.Lerp(mid, b, k), k);
                img.rectTransform.position = p;
                img.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 0.6f, k);
                yield return null;
            }
            Destroy(img.gameObject);
            target.localScale = Vector3.one * 1.25f;
        }

        void Update()
        {
            if (gm == null) return;
            gm.Hud.CashIcon.localScale = Vector3.Lerp(gm.Hud.CashIcon.localScale, Vector3.one, Time.unscaledDeltaTime * 10f);
            var fares = gm.Fares;
            var p = fares.Active;
            bool playing = gm.State == GameState.Playing;
            bool can = playing && p != null;

            foreach (var b in coinButtons) b.interactable = can;
            undoButton.interactable = can && fares.SelectedCount > 0;
            giveButton.interactable = can; // 0 TL dahil her tutar gönderilebilir
            giveImg.color = can ? Palette.Yellow : Palette.Hex("C4C7CC");
            giveLabel.color = can ? Palette.Asphalt : Palette.Hex("6B7079");

            // yeni yolcu gelince balon "pop" yapar
            bool example = fares.ShowExample;
            if (p != lastPassenger || example != lastExample)
            {
                if (p != lastPassenger) bubblePop = 1f;
                lastPassenger = p;
                lastExample = example;
                lastSelectedCount = -1; // seçili para yazısını yenile
            }
            bubblePop = Mathf.Max(0f, bubblePop - Time.unscaledDeltaTime * 4f);
            bubbleRT.localScale = Vector3.one * (1f + Mathf.Sin(bubblePop * Mathf.PI) * 0.06f);
            selectedPanel.transform.localScale = Vector3.Lerp(selectedPanel.transform.localScale, Vector3.one, Time.unscaledDeltaTime * 12f);

            if (p == null)
            {
                portrait.sprite = SpriteFactory.Portrait(PassengerKind.Normal);
                portrait.color = new Color(1f, 1f, 1f, 0.35f);
                kindText.text = "DURAK";
                kindText.color = Palette.Body;
                bool inRight = gm.Player != null && gm.Player.Lane == 2;
                phraseText.text = inRight || !playing ? "Yolcu bekleniyor" : "Yolcu almak için sağa geç";
                phraseText.color = inRight || !playing ? Palette.Asphalt : Palette.Teal;
                SetPhraseArea(false, true);
                hintText.text = "";
                paidGroup.SetActive(false);
                queueBadge.gameObject.SetActive(false);
                SetPatience(0f);
            }
            else
            {
                portrait.sprite = SpriteFactory.Portrait(p.Kind);
                portrait.color = Color.white;
                kindText.text = p.KindLabel;
                kindText.color = p.Kind == PassengerKind.Aceleci ? Palette.Coral
                               : p.Kind == PassengerKind.Teyze ? Palette.Hex("6B4FA0")
                               : p.Kind == PassengerKind.Ogrenci ? Palette.Blue : Palette.Teal;
                phraseText.text = "“" + p.Phrase + "”";
                phraseText.color = Palette.Asphalt;
                // Doğru para üstü yalnız ilk öğretici ödemede söylenir
                hintText.text = example ? p.Paid + " TL verdi, ücret " + p.Fare + " TL → üstü " + p.Change + " TL" : "";
                hintText.color = Palette.Teal;
                SetPhraseArea(example);
                paidGroup.SetActive(true);
                paidText.text = p.Paid + " TL";
                paidNote.color = p.Paid >= 200 ? Palette.Hex("6B4FA0") : p.Paid >= 100 ? Palette.Teal : Palette.Green;
                queueBadge.gameObject.SetActive(fares.WaitingCount > 0);
                queueText.text = "+" + fares.WaitingCount;
                SetPatience(p.MaxPatience > 0f ? p.Patience / p.MaxPatience : 0f);
            }

            var c = gm.Config;
            if (p != null) tariffText.text = "Ücret " + p.Fare + " TL"; // bu yolcunun gerçek ücreti
            else tariffText.text = gm.Difficulty.Student
                ? "Tam " + c.fullFare + " · Öğrenci " + c.studentFare + " TL"
                : "Tam bilet " + c.fullFare + " TL";

            if (fares.SelectedCount != lastSelectedCount)
            {
                lastSelectedCount = fares.SelectedCount;
                if (fares.SelectedCount == 0 && example)
                {
                    // İlk ödeme: gerçek tutarlardan örnek (sonraki ödemelerde gösterilmez)
                    selectedText.text = FareSystem.Breakdown(p.Change) + " seç → VER";
                    selectedText.color = Palette.Teal;
                }
                else if (fares.SelectedCount == 0)
                {
                    selectedText.text = p != null ? "Seçilen 0 TL" : "Para seç";
                    selectedText.color = Palette.Body;
                }
                else
                {
                    sb.Length = 0;
                    sb.Append("Seçilen ");
                    if (fares.SelectedCount > 1 && fares.SelectedCount <= 4)
                    {
                        for (int i = 0; i < fares.Selected.Count; i++)
                        {
                            if (i > 0) sb.Append("+");
                            sb.Append(fares.Selected[i]);
                        }
                        sb.Append(" = ");
                    }
                    sb.Append(fares.SelectedSum).Append(" TL");
                    selectedText.text = sb.ToString();
                    selectedText.color = Palette.Asphalt;
                }
            }

            bool showStage = playing || gm.State == GameState.Paused || gm.State == GameState.Countdown;
            if (!showStage) stageText.text = "";
            else if (gm.Route != null)
                stageText.text = "Hedef " + gm.Score.Served + "/" + gm.Route.Goal;
            else
                stageText.text = "Aşama " + gm.Difficulty.Stage + " · " + gm.Difficulty.StageName;
            float slow = gm.Difficulty.SlowTimer;
            if (slow > 0f) slowText.text = "ÇAY MOLASI · AĞIR ÇEKİM " + Mathf.CeilToInt(slow) + " sn";
            else if (playing && gm.Difficulty.Braking) slowText.text = "FREN!";
            else if (playing && gm.Difficulty.CalmTraffic) slowText.text = "HESAP MODU · YOL SAKİN";
            else slowText.text = "";
            slowText.color = slow > 0f || gm.Difficulty.Braking ? Palette.Coral : Palette.Green;
        }

        void SetPhraseArea(bool withHint, bool waiting = false)
        {
            var rt = phraseText.rectTransform;
            rt.anchorMin = new Vector2(0.06f, withHint ? 0.3f : 0.06f);
            // Beklerken tek satır kalsın; ödemede yolcunun sözü büyük görünsün
            phraseText.resizeTextMaxSize = waiting ? 32 : 56;
        }

        void SetPatience(float ratio)
        {
            // Son 3 saniyede sayaç
            var ap = gm.Fares.Active;
            if (ap != null && gm.State != GameState.Menu && ap.Patience > 0f && ap.Patience <= 3f)
                patienceSecText.text = Mathf.CeilToInt(ap.Patience) + " sn";
            else patienceSecText.text = "";
            ratio = Mathf.Clamp01(ratio);
            patienceFillRT.anchorMax = new Vector2(Mathf.Max(ratio, 0.001f), 1f);
            patienceFill.enabled = ratio > 0.01f;
            bool danger = ratio < 0.3f && ratio > 0f;
            patienceFill.color = danger ? Palette.Coral : ratio < 0.6f ? Palette.Hex("F29E2E") : Palette.Yellow;
            float shake = danger ? Mathf.Sin(Time.unscaledTime * 40f) * 3f : 0f;
            patienceBarRT.anchoredPosition = new Vector2(shake, 0f);
        }
    }
}
