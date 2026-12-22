using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DolmusDash
{
    /// <summary>
    /// Menü sistemi: Ana menü, Hatlar, Garaj, Günlük görevler, Ayarlar.
    /// Ekranlar arası yumuşak geçiş (solma + kayma) yapılır.
    /// </summary>
    public class MenuUI : MonoBehaviour
    {
        GameManager gm;
        readonly List<CanvasGroup> screens = new List<CanvasGroup>();
        CanvasGroup main, routes, garage, missions, settings;
        Coroutine fade;
        readonly List<Text> walletTexts = new List<Text>();

        // Ana menü
        RectTransform logo, playButton;
        Text routesSub, endlessSub, missionBadgeText;
        GameObject missionBadge, howToCard, testBadge;

        // Hatlar
        readonly List<RouteCard> routeCards = new List<RouteCard>();
        class RouteCard
        {
            public RouteDef Def;
            public Button Button;
            public Image[] Stars;
            public GameObject Lock;
        }

        // Garaj
        Image garagePreview;
        Text garageSkinName;
        readonly List<SkinCard> skinCards = new List<SkinCard>();
        class SkinCard
        {
            public SkinDef Def;
            public Image Bg;
            public Text Price;
        }
        readonly List<UpgradeRow> upgradeRows = new List<UpgradeRow>();
        class UpgradeRow
        {
            public int Id;
            public Image[] Pips;
            public Button Buy;
            public Text BuyText;
        }

        // Görevler
        readonly List<MissionCard> missionCards = new List<MissionCard>();
        class MissionCard
        {
            public Image Bg, Fill, Check;
            public Text Title, Progress, Reward;
        }

        // Ayarlar
        Text soundText, vibText, resetText;
        bool resetArmed;

        public void Build(GameManager manager, Transform canvas)
        {
            gm = manager;
            main = BuildMain(canvas);
            routes = BuildRoutes(canvas);
            garage = BuildGarage(canvas);
            missions = BuildMissions(canvas);
            settings = BuildSettings(canvas);
            HideAll();
        }

        // =====================================================================
        //  Ortak parçalar
        // =====================================================================

        CanvasGroup MakeScreen(string name, Transform canvas)
        {
            var img = UIFactory.Panel(name, canvas, Vector2.zero, Vector2.one, Palette.Asphalt);
            var cg = img.gameObject.AddComponent<CanvasGroup>();
            screens.Add(cg);
            return cg;
        }

        void Header(Transform parent, string title, bool back)
        {
            if (back)
            {
                var b = UIFactory.Button("Back", parent, new Vector2(0.03f, 0.925f), new Vector2(0.15f, 0.98f), Palette.Panel3, "", 30, Palette.Cream, () => ShowMain());
                UIFactory.Icon("Arrow", b.transform, new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), SpriteFactory.Back, Palette.Cream);
            }
            UIFactory.Label("Title", parent, new Vector2(0.17f, 0.92f), new Vector2(0.62f, 0.985f), title, 52, Palette.Yellow, TextAnchor.MiddleLeft, FontStyle.Bold);
            Wallet(parent);
        }

        void Wallet(Transform parent)
        {
            var pill = UIFactory.Panel("Wallet", parent, new Vector2(0.63f, 0.93f), new Vector2(0.97f, 0.975f), Palette.Panel2, true);
            UIFactory.Icon("Coin", pill.transform, new Vector2(0.04f, 0.1f), new Vector2(0.2f, 0.9f), SpriteFactory.Coin(1), Color.white);
            var t = UIFactory.Label("Amount", pill.transform, new Vector2(0.22f, 0f), new Vector2(0.95f, 1f), "0 TL", 34, Palette.Cream, TextAnchor.MiddleRight, FontStyle.Bold);
            walletTexts.Add(t);
        }

        Text Sub(Transform button, string text)
        {
            var label = button.GetComponentInChildren<Text>();
            label.rectTransform.anchorMin = new Vector2(0f, 0.38f);
            var s = UIFactory.Label("Sub", button, new Vector2(0f, 0.06f), new Vector2(1f, 0.44f), text, 30, Palette.Asphalt, TextAnchor.MiddleCenter, FontStyle.Bold);
            return s;
        }

        // =====================================================================
        //  Ana menü
        // =====================================================================

        CanvasGroup BuildMain(Transform canvas)
        {
            var cg = MakeScreen("MainMenu", canvas);
            var m = UIFactory.SafeRect(cg.transform);
            Wallet(m);

            var glow = UIFactory.Icon("LogoGlow", m, new Vector2(0.25f, 0.7f), new Vector2(0.75f, 0.96f), SpriteFactory.Glow, new Color(1f, 0.75f, 0.2f, 0.4f));
            glow.preserveAspect = true;
            var lg = UIFactory.Icon("Logo", m, new Vector2(0.4f, 0.75f), new Vector2(0.6f, 0.92f), SpriteFactory.Dolmus, Color.white);
            logo = lg.rectTransform;

            // Oyuncuya görünen ad "Bir Tam!"; dersin atadığı proje adı (Dolmuş Dash · #42) hemen altında
            var title = UIFactory.Label("Title", m, new Vector2(0.02f, 0.665f), new Vector2(0.98f, 0.755f), "Bir Tam!", 140, Palette.Yellow, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddOutline(title, new Color(0.35f, 0.2f, 0f, 0.9f), 5f);
            UIFactory.AddShadow(title, 10f, 0.5f);
            UIFactory.Label("ProjectName", m, new Vector2(0.05f, 0.635f), new Vector2(0.95f, 0.665f), "Dolmuş Dash · Proje #42", 34, Palette.Hex("F4CF72"), TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.Label("Subtitle", m, new Vector2(0.05f, 0.588f), new Vector2(0.95f, 0.632f), "Gözün yolda, aklın para üstünde!", 42, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Italic);

            var play = UIFactory.Button("Routes", m, new Vector2(0.1f, 0.44f), new Vector2(0.9f, 0.56f), Palette.Yellow, "HATLAR", 70, Palette.Asphalt, () => Show(routes, RefreshRoutes));
            UIFactory.AddShadow(play.targetGraphic, 10f, 0.45f);
            routesSub = Sub(play.transform, "");
            playButton = (RectTransform)play.transform;
            Destroy(play.GetComponent<UIPunch>());

            var endless = UIFactory.Button("Endless", m, new Vector2(0.1f, 0.31f), new Vector2(0.9f, 0.415f), Palette.Hex("7FD1A6"), "SERBEST SEFER", 56, Palette.Asphalt, () => gm.StartGame(null));
            UIFactory.AddShadow(endless.targetGraphic, 8f, 0.4f);
            endlessSub = Sub(endless.transform, "");

            var g = UIFactory.Button("Garage", m, new Vector2(0.1f, 0.17f), new Vector2(0.36f, 0.28f), Palette.Panel3, "GARAJ", 40, Palette.Cream, () => Show(garage, RefreshGarage));
            UIFactory.AddShadow(g.targetGraphic, 6f, 0.4f);
            var ms = UIFactory.Button("Missions", m, new Vector2(0.37f, 0.17f), new Vector2(0.63f, 0.28f), Palette.Panel3, "GÖREVLER", 36, Palette.Cream, () => Show(missions, RefreshMissions));
            UIFactory.AddShadow(ms.targetGraphic, 6f, 0.4f);
            // Rozet düğmenin içinde, sağ üst köşede
            missionBadge = UIFactory.Icon("Badge", ms.transform, new Vector2(0.76f, 0.6f), new Vector2(0.95f, 0.93f), SpriteFactory.Circle, Palette.Coral).gameObject;
            missionBadgeText = UIFactory.Label("N", missionBadge.transform, Vector2.zero, Vector2.one, "3", 26, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            var msLabel = ms.transform.Find("Label");
            if (msLabel != null) ((RectTransform)msLabel).offsetMax = new Vector2(-8f, 0f);
            var st = UIFactory.Button("Settings", m, new Vector2(0.64f, 0.17f), new Vector2(0.9f, 0.28f), Palette.Panel3, "AYARLAR", 38, Palette.Cream, () => Show(settings, RefreshSettings));
            UIFactory.AddShadow(st.targetGraphic, 6f, 0.4f);

            var how = UIFactory.Button("HowTo", m, new Vector2(0.27f, 0.065f), new Vector2(0.73f, 0.13f), Palette.Panel2,
                "Nasıl oynanır?", 36, Palette.Cream, () => ShowHowTo(true));
            UIFactory.AddShadow(how.targetGraphic, 4f, 0.35f);

            testBadge = UIFactory.Label("TestBadge", m, new Vector2(0.03f, 0.93f), new Vector2(0.5f, 0.975f), "TEST KAYDI", 28, Palette.Coral, TextAnchor.MiddleLeft, FontStyle.Bold).gameObject;
            UIFactory.Label("Credit", m, new Vector2(0.04f, 0.015f), new Vector2(0.96f, 0.05f),
                "Merve Barışık · BMU1421 Dijital Oyun Tasarımı · Proje #42", 22, Palette.Gray, TextAnchor.MiddleCenter);
            BuildHowTo(m);
            return cg;
        }

        // ---------- "Nasıl oynanır?" kartı ----------

        void BuildHowTo(Transform parent)
        {
            // Arka plana dokununca da kapanır
            var dim = UIFactory.Button("HowToDim", parent, Vector2.zero, Vector2.one, new Color(0.05f, 0.06f, 0.09f, 0.88f), "", 10, Color.clear, () => ShowHowTo(false));
            Destroy(dim.GetComponent<UIPunch>());
            howToCard = dim.gameObject;

            var card = UIFactory.Panel("Card", dim.transform, new Vector2(0.07f, 0.24f), new Vector2(0.93f, 0.76f), Palette.Panel2, true);
            UIFactory.AddShadow(card, 10f, 0.45f);
            var c = card.transform;
            UIFactory.Label("Title", c, new Vector2(0.06f, 0.85f), new Vector2(0.8f, 0.97f), "Nasıl oynanır?", 54, Palette.Yellow, TextAnchor.MiddleLeft, FontStyle.Bold);
            var x = UIFactory.Button("Close", c, new Vector2(0.84f, 0.86f), new Vector2(0.96f, 0.96f), Palette.Panel3, "X", 40, Palette.Cream, () => ShowHowTo(false));
            UIFactory.AddShadow(x.targetGraphic, 3f, 0.3f);

            string[] lines = { "Kaydırarak şerit değiştir.", "Sağ şeritten yolcu al.", "Para üstünü seç ve VER'e dokun." };
            for (int i = 0; i < lines.Length; i++)
            {
                float y1 = 0.82f - i * 0.15f, y0 = y1 - 0.13f;
                var dot = UIFactory.Icon("N" + i, c, new Vector2(0.06f, y0 + 0.015f), new Vector2(0.15f, y1 - 0.015f), SpriteFactory.Circle, Palette.Yellow);
                UIFactory.Label("T", dot.transform, Vector2.zero, Vector2.one, (i + 1).ToString(), 36, Palette.Asphalt, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIFactory.Label("Line" + i, c, new Vector2(0.19f, y0), new Vector2(0.96f, y1), lines[i], 38, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            }

            // Fren için küçük görsel örnek: FREN düğmesi + enerji çubuğu + açıklama
            var box = UIFactory.Panel("BrakeDemo", c, new Vector2(0.05f, 0.18f), new Vector2(0.95f, 0.36f), new Color(1f, 1f, 1f, 0.06f), true);
            var b = box.transform;
            var mini = UIFactory.Panel("MiniBrake", b, new Vector2(0.04f, 0.14f), new Vector2(0.3f, 0.86f), Palette.Coral, true);
            UIFactory.Label("L", mini.transform, new Vector2(0f, 0.35f), new Vector2(1f, 0.98f), "FREN", 34, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            var bar = UIFactory.Panel("Bar", mini.transform, new Vector2(0.12f, 0.12f), new Vector2(0.88f, 0.3f), new Color(0f, 0f, 0f, 0.35f), true);
            UIFactory.Panel("Fill", bar.transform, Vector2.zero, new Vector2(0.6f, 1f), Palette.Cream, true);
            UIFactory.Label("Text", b, new Vector2(0.34f, 0.5f), new Vector2(0.98f, 0.95f), "Basılı tut: yavaşla", 34, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            UIFactory.Label("Text2", b, new Vector2(0.34f, 0.05f), new Vector2(0.98f, 0.5f), "Bırakınca çubuk yeniden dolar", 28, Palette.MutedDark, TextAnchor.MiddleLeft);

            var ok = UIFactory.Button("Ok", c, new Vector2(0.25f, 0.035f), new Vector2(0.75f, 0.14f), Palette.Yellow, "ANLADIM", 44, Palette.Asphalt, () => ShowHowTo(false));
            UIFactory.AddShadow(ok.targetGraphic, 6f, 0.4f);
            howToCard.SetActive(false);
        }

        void ShowHowTo(bool show)
        {
            gm.Feedback.Click();
            howToCard.SetActive(show);
            if (show) howToCard.transform.SetAsLastSibling();
        }

        void RefreshMain()
        {
            if (howToCard != null) howToCard.SetActive(false);
            testBadge.SetActive(SaveKeys.TestMode);
            routesSub.text = "4 şehir · " + Routes.TotalStars() + "/" + Routes.All.Length * 3 + " yıldız";
            endlessSub.text = gm.Score.Best > 0 ? "Sonsuz mod · En iyi: " + gm.Score.Best : "Sonsuz mod · Ne kadar dayanabilirsin?";
            int open = Missions.OpenCount();
            missionBadge.SetActive(open > 0);
            missionBadgeText.text = open.ToString();
        }

        // =====================================================================
        //  Hatlar
        // =====================================================================

        CanvasGroup BuildRoutes(Transform canvas)
        {
            var cg = MakeScreen("RoutesMenu", canvas);
            var r = UIFactory.SafeRect(cg.transform);
            Header(r, "HATLAR", true);
            UIFactory.Label("Info", r, new Vector2(0.05f, 0.87f), new Vector2(0.95f, 0.915f),
                "Hedef sayıda yolcuya doğru para üstü ver. Hatasız bitirirsen 3 yıldız!", 28, Palette.MutedDark, TextAnchor.MiddleCenter);

            for (int i = 0; i < Routes.All.Length; i++)
            {
                var def = Routes.All[i];
                float y1 = 0.85f - i * 0.2f, y0 = y1 - 0.185f;
                var btn = UIFactory.Button("Route" + i, r, new Vector2(0.05f, y0), new Vector2(0.95f, y1), Palette.Panel2, "", 30, Palette.Cream, () =>
                {
                    if (Routes.IsUnlocked(def.Index)) gm.StartGame(def);
                    else gm.Feedback.Wrong();
                });
                UIFactory.AddShadow(btn.targetGraphic, 6f, 0.4f);
                var t = btn.transform;
                var stripe = UIFactory.Panel("Accent", t, new Vector2(0f, 0f), new Vector2(0.025f, 1f), def.Accent);
                stripe.raycastTarget = false;

                UIFactory.Label("City", t, new Vector2(0.05f, 0.72f), new Vector2(0.6f, 0.95f), def.City + (def.Rain ? "  ·  YAĞMURLU" : ""), 24, Palette.Lighten(def.Accent), TextAnchor.MiddleLeft, FontStyle.Bold);
                UIFactory.Label("Name", t, new Vector2(0.05f, 0.42f), new Vector2(0.7f, 0.76f), def.Name, 44, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
                UIFactory.Label("Desc", t, new Vector2(0.05f, 0.06f), new Vector2(0.68f, 0.44f), def.Desc, 25, Palette.MutedDark, TextAnchor.MiddleLeft);

                var card = new RouteCard { Def = def, Button = btn, Stars = new Image[3] };
                for (int s = 0; s < 3; s++)
                {
                    float x0 = 0.71f + s * 0.09f;
                    card.Stars[s] = UIFactory.Icon("Star" + s, t, new Vector2(x0, 0.5f), new Vector2(x0 + 0.08f, 0.9f), SpriteFactory.Star, Palette.Panel3);
                }
                UIFactory.Label("Goal", t, new Vector2(0.7f, 0.08f), new Vector2(0.98f, 0.48f), "Hedef " + def.Goal + " yolcu\nÖdül " + def.Reward + " TL", 24, Palette.Cream, TextAnchor.MiddleCenter);

                var lockBg = UIFactory.Panel("Lock", t, Vector2.zero, Vector2.one, new Color(0.06f, 0.07f, 0.1f, 0.78f), true);
                lockBg.raycastTarget = false;
                UIFactory.Icon("LockIcon", lockBg.transform, new Vector2(0.42f, 0.4f), new Vector2(0.58f, 0.9f), SpriteFactory.Lock, Palette.MutedDark);
                UIFactory.Label("LockText", lockBg.transform, new Vector2(0f, 0.05f), new Vector2(1f, 0.4f), "Önceki hatta en az 1 yıldız al", 28, Palette.MutedDark, TextAnchor.MiddleCenter, FontStyle.Bold);
                card.Lock = lockBg.gameObject;
                routeCards.Add(card);
            }
            return cg;
        }

        void RefreshRoutes()
        {
            foreach (var c in routeCards)
            {
                int stars = Save.Data.routeStars[c.Def.Index];
                for (int s = 0; s < 3; s++) c.Stars[s].color = s < stars ? Palette.Yellow : Palette.Panel3;
                c.Lock.SetActive(!Routes.IsUnlocked(c.Def.Index));
            }
        }

        // =====================================================================
        //  Garaj
        // =====================================================================

        CanvasGroup BuildGarage(Transform canvas)
        {
            var cg = MakeScreen("GarageMenu", canvas);
            var g = UIFactory.SafeRect(cg.transform);
            Header(g, "GARAJ", true);

            var glow = UIFactory.Icon("Glow", g, new Vector2(0.25f, 0.66f), new Vector2(0.75f, 0.92f), SpriteFactory.Glow, new Color(1f, 0.8f, 0.3f, 0.3f));
            glow.preserveAspect = true;
            garagePreview = UIFactory.Icon("Preview", g, new Vector2(0.38f, 0.69f), new Vector2(0.62f, 0.9f), SpriteFactory.Dolmus, Color.white);
            garageSkinName = UIFactory.Label("SkinName", g, new Vector2(0.05f, 0.645f), new Vector2(0.95f, 0.69f), "", 38, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);

            UIFactory.Label("SkinsTitle", g, new Vector2(0.05f, 0.6f), new Vector2(0.95f, 0.64f), "DOLMUŞ RENKLERİ", 28, Palette.Yellow, TextAnchor.MiddleLeft, FontStyle.Bold);
            for (int i = 0; i < Garage.Skins.Length; i++)
            {
                var def = Garage.Skins[i];
                float x0 = 0.04f + i * 0.155f;
                var b = UIFactory.Button("Skin" + i, g, new Vector2(x0, 0.475f), new Vector2(x0 + 0.145f, 0.6f), Palette.Panel2, "", 24, Palette.Cream, () => OnSkin(def));
                UIFactory.Icon("Icon", b.transform, new Vector2(0.2f, 0.32f), new Vector2(0.8f, 0.95f), SpriteFactory.DolmusSkin(def), Color.white);
                var price = UIFactory.Label("Price", b.transform, new Vector2(0f, 0.02f), new Vector2(1f, 0.32f), "", 22, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
                skinCards.Add(new SkinCard { Def = def, Bg = (Image)b.targetGraphic, Price = price });
            }

            UIFactory.Label("UpTitle", g, new Vector2(0.05f, 0.425f), new Vector2(0.95f, 0.465f), "YÜKSELTMELER (kalıcı)", 28, Palette.Yellow, TextAnchor.MiddleLeft, FontStyle.Bold);
            Sprite[] icons = { SpriteFactory.Portrait(PassengerKind.Teyze), SpriteFactory.Heart, SpriteFactory.Simit, SpriteFactory.Tea };
            Color[] tints = { Color.white, Palette.Coral, Color.white, Color.white };
            for (int u = 0; u < 4; u++)
            {
                int id = u;
                float y1 = 0.415f - u * 0.095f, y0 = y1 - 0.085f;
                var row = UIFactory.Panel("Up" + u, g, new Vector2(0.04f, y0), new Vector2(0.96f, y1), Palette.Panel2, true);
                var t = row.transform;
                UIFactory.Icon("Icon", t, new Vector2(0.02f, 0.12f), new Vector2(0.13f, 0.88f), icons[u], tints[u]);
                UIFactory.Label("Name", t, new Vector2(0.15f, 0.5f), new Vector2(0.62f, 0.95f), Garage.UpgradeNames[u], 32, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
                UIFactory.Label("Desc", t, new Vector2(0.15f, 0.05f), new Vector2(0.62f, 0.5f), Garage.UpgradeDescs[u], 22, Palette.MutedDark, TextAnchor.MiddleLeft);
                var ur = new UpgradeRow { Id = id, Pips = new Image[Garage.MaxLevel(u)] };
                for (int p = 0; p < ur.Pips.Length; p++)
                {
                    float x0 = 0.15f + p * 0.035f + 0.33f;
                    ur.Pips[p] = UIFactory.Icon("Pip" + p, t, new Vector2(x0, 0.6f), new Vector2(x0 + 0.028f, 0.88f), SpriteFactory.Circle, Palette.Panel3);
                }
                ur.Buy = UIFactory.Button("Buy", t, new Vector2(0.67f, 0.15f), new Vector2(0.97f, 0.85f), Palette.Yellow, "", 30, Palette.Asphalt, () => OnUpgrade(id));
                ur.BuyText = ur.Buy.GetComponentInChildren<Text>();
                upgradeRows.Add(ur);
            }
            UIFactory.Label("Tip", g, new Vector2(0.05f, 0.02f), new Vector2(0.95f, 0.05f),
                "Para kazanmak için: kasa + hat ödülleri + günlük görevler", 24, Palette.MutedDark, TextAnchor.MiddleCenter);
            return cg;
        }

        void OnSkin(SkinDef s)
        {
            if (Garage.BuyOrSelectSkin(s))
            {
                gm.Feedback.Buy();
                gm.Player.RefreshSkin();
                RefreshGarage();
            }
            else
            {
                gm.Feedback.Wrong();
                gm.Hud.Toast("Yetersiz bakiye: " + s.Price + " TL gerekiyor");
            }
        }

        void OnUpgrade(int u)
        {
            if (Garage.BuyUpgrade(u))
            {
                gm.Feedback.Buy();
                gm.Hud.Toast(Garage.UpgradeNames[u] + " seviye " + Garage.Level(u) + "!");
                gm.Score.Reset();
                RefreshGarage();
            }
            else if (!Garage.IsMax(u))
            {
                gm.Feedback.Wrong();
                gm.Hud.Toast("Yetersiz bakiye: " + Garage.Cost(u) + " TL gerekiyor");
            }
        }

        void RefreshGarage()
        {
            var cur = Garage.Current;
            garagePreview.sprite = SpriteFactory.DolmusSkin(cur);
            garageSkinName.text = cur.Name;
            foreach (var c in skinCards)
            {
                bool owned = Garage.Owns(c.Def.Id);
                bool selected = cur.Id == c.Def.Id;
                c.Bg.color = selected ? Palette.Hex("3E5A4A") : Palette.Panel2;
                c.Price.text = selected ? "SEÇİLİ" : owned ? "SEÇ" : c.Def.Price + " TL";
                c.Price.color = selected ? Palette.Hex("7FD1A6") : owned ? Palette.Cream : (Save.Data.wallet >= c.Def.Price ? Palette.Yellow : Palette.Gray);
            }
            foreach (var r in upgradeRows)
            {
                int lvl = Garage.Level(r.Id);
                for (int p = 0; p < r.Pips.Length; p++) r.Pips[p].color = p < lvl ? Palette.Yellow : Palette.Panel3;
                bool max = Garage.IsMax(r.Id);
                r.BuyText.text = max ? "MAKS" : Garage.Cost(r.Id) + " TL";
                r.Buy.interactable = !max && Save.Data.wallet >= Garage.Cost(r.Id);
            }
        }

        // =====================================================================
        //  Günlük görevler
        // =====================================================================

        CanvasGroup BuildMissions(Transform canvas)
        {
            var cg = MakeScreen("MissionsMenu", canvas);
            var m = UIFactory.SafeRect(cg.transform);
            Header(m, "GÖREVLER", true);
            UIFactory.Label("Info", m, new Vector2(0.05f, 0.86f), new Vector2(0.95f, 0.91f),
                "Her gün 3 yeni görev. Tamamlayınca ödül cüzdanına eklenir.", 28, Palette.MutedDark, TextAnchor.MiddleCenter);

            for (int i = 0; i < 3; i++)
            {
                float y1 = 0.83f - i * 0.2f, y0 = y1 - 0.17f;
                var bg = UIFactory.Panel("Mission" + i, m, new Vector2(0.05f, y0), new Vector2(0.95f, y1), Palette.Panel2, true);
                UIFactory.AddShadow(bg, 6f, 0.35f);
                var t = bg.transform;
                var mc = new MissionCard { Bg = bg };
                mc.Title = UIFactory.Label("Title", t, new Vector2(0.05f, 0.55f), new Vector2(0.75f, 0.92f), "", 36, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
                var barBg = UIFactory.Panel("BarBg", t, new Vector2(0.05f, 0.2f), new Vector2(0.62f, 0.4f), Palette.Panel3, true);
                barBg.pixelsPerUnitMultiplier = 3f;
                mc.Fill = UIFactory.Panel("Fill", barBg.transform, Vector2.zero, Vector2.one, Palette.Hex("7FD1A6"), true);
                mc.Fill.pixelsPerUnitMultiplier = 3f;
                mc.Progress = UIFactory.Label("Progress", t, new Vector2(0.64f, 0.12f), new Vector2(0.8f, 0.48f), "", 28, Palette.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
                var rw = UIFactory.Panel("Reward", t, new Vector2(0.79f, 0.22f), new Vector2(0.97f, 0.78f), Palette.Hex("3A3220"), true);
                UIFactory.Icon("Coin", rw.transform, new Vector2(0.04f, 0.15f), new Vector2(0.36f, 0.85f), SpriteFactory.Coin(1), Color.white);
                mc.Reward = UIFactory.Label("Amount", rw.transform, new Vector2(0.36f, 0f), new Vector2(0.98f, 1f), "", 28, Palette.Yellow, TextAnchor.MiddleCenter, FontStyle.Bold);
                mc.Check = UIFactory.Icon("Check", t, new Vector2(0.8f, 0.15f), new Vector2(0.96f, 0.85f), SpriteFactory.Check, Palette.Hex("7FD1A6"));
                missionCards.Add(mc);
            }

            var info = UIFactory.Panel("Stats", m, new Vector2(0.05f, 0.08f), new Vector2(0.95f, 0.2f), Palette.Panel2, true);
            UIFactory.Label("Text", info.transform, new Vector2(0.05f, 0f), new Vector2(0.95f, 1f),
                "İpucu: Hat modunda yıldız topla, serbest seferde rekor kır.\nGarajda yükseltmeler oyunu kolaylaştırır.", 28, Palette.MutedDark, TextAnchor.MiddleCenter);
            return cg;
        }

        void RefreshMissions()
        {
            Missions.EnsureToday();
            var d = Save.Data;
            for (int i = 0; i < 3; i++)
            {
                var def = Missions.Def(i);
                var mc = missionCards[i];
                bool done = d.missionDone[i];
                int prog = Mathf.Min(d.missionProgress[i], def.Target);
                mc.Title.text = def.Text;
                mc.Title.color = done ? Palette.Hex("7FD1A6") : Palette.Cream;
                mc.Progress.text = def.Type == MissionType.RunCash ? prog + " TL" : prog + "/" + def.Target;
                mc.Fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.001f, prog / (float)def.Target), 1f);
                mc.Fill.enabled = prog > 0;
                mc.Reward.text = "+" + def.Reward;
                mc.Reward.transform.parent.gameObject.SetActive(!done);
                mc.Check.gameObject.SetActive(done);
                mc.Bg.color = done ? Palette.Hex("24382E") : Palette.Panel2;
            }
        }

        // =====================================================================
        //  Ayarlar
        // =====================================================================

        CanvasGroup BuildSettings(Transform canvas)
        {
            var cg = MakeScreen("SettingsMenu", canvas);
            var s = UIFactory.SafeRect(cg.transform);
            Header(s, "AYARLAR", true);

            var sound = UIFactory.Button("Sound", s, new Vector2(0.1f, 0.7f), new Vector2(0.9f, 0.8f), Palette.Panel2, "", 44, Palette.Cream, () =>
            {
                Save.Data.sound = !Save.Data.sound;
                Save.Write();
                gm.Feedback.Click();
                RefreshSettings();
            });
            soundText = sound.GetComponentInChildren<Text>();
            var vib = UIFactory.Button("Vibration", s, new Vector2(0.1f, 0.57f), new Vector2(0.9f, 0.67f), Palette.Panel2, "", 44, Palette.Cream, () =>
            {
                Save.Data.vibration = !Save.Data.vibration;
                Save.Write();
                gm.Feedback.Click();
                RefreshSettings();
            });
            vibText = vib.GetComponentInChildren<Text>();
            var reset = UIFactory.Button("Reset", s, new Vector2(0.1f, 0.4f), new Vector2(0.9f, 0.49f), Palette.Hex("4A2A2A"), "", 36, Palette.Hex("FFB4A8"), () =>
            {
                if (!resetArmed)
                {
                    resetArmed = true;
                    RefreshSettings();
                    return;
                }
                Save.ResetAll();
                resetArmed = false;
                gm.Score.ResetBest();
                gm.Player.RefreshSkin();
                gm.Hud.Toast("İlerleme sıfırlandı");
                RefreshSettings();
            });
            resetText = reset.GetComponentInChildren<Text>();

            UIFactory.Label("Credits", s, new Vector2(0.05f, 0.1f), new Vector2(0.95f, 0.3f),
                "<b>Dolmuş Dash</b>\nTasarım ve geliştirme: Merve Barışık (23080410015)\nBMU1421 Dijital Oyun Tasarımı · Unity 6\nTüm görseller ve sesler kodla üretildi.",
                30, Palette.MutedDark, TextAnchor.MiddleCenter);
            return cg;
        }

        void RefreshSettings()
        {
            soundText.text = "Ses: " + (Save.Data.sound ? "AÇIK" : "KAPALI");
            vibText.text = "Titreşim: " + (Save.Data.vibration ? "AÇIK" : "KAPALI");
            resetText.text = resetArmed ? "Emin misin? Tekrar bas: her şey silinir" : "İlerlemeyi sıfırla";
        }

        // =====================================================================
        //  Gösterme ve geçişler
        // =====================================================================

        public void HideAll()
        {
            foreach (var s in screens) s.gameObject.SetActive(false);
        }

        public void ShowMain()
        {
            resetArmed = false;
            Show(main, RefreshMain);
        }

        void Show(CanvasGroup target, System.Action refresh)
        {
            gm.Feedback.Click();
            refresh?.Invoke();
            foreach (var s in screens) s.gameObject.SetActive(s == target);
            if (fade != null) StopCoroutine(fade);
            fade = StartCoroutine(FadeIn(target));
        }

        IEnumerator FadeIn(CanvasGroup cg)
        {
            var rt = (RectTransform)cg.transform;
            float t = 0f;
            const float d = 0.25f;
            while (t < d)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / d);
                cg.alpha = k;
                rt.anchoredPosition = new Vector2(0f, (1f - HudUI.EaseOutCubic(k)) * -60f);
                yield return null;
            }
            cg.alpha = 1f;
            rt.anchoredPosition = Vector2.zero;
        }

        void Update()
        {
            if (gm == null) return;
            string w = Save.Data.wallet + " TL";
            foreach (var t in walletTexts)
                if (t.gameObject.activeInHierarchy && t.text != w) t.text = w;

            if (main.gameObject.activeSelf)
            {
                float tt = Time.unscaledTime;
                logo.anchoredPosition = new Vector2(0f, Mathf.Sin(tt * 2.2f) * 10f);
                logo.localEulerAngles = new Vector3(0f, 0f, -12f + Mathf.Sin(tt * 1.6f) * 4f);
                playButton.localScale = Vector3.one * (1f + Mathf.Sin(tt * 4f) * 0.035f);
            }
            if (garage.gameObject.activeSelf)
                garagePreview.rectTransform.localEulerAngles = new Vector3(0f, 0f, Mathf.Sin(Time.unscaledTime * 1.2f) * 10f);
        }
    }
}
