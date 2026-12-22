using System;
using System.Collections.Generic;
using UnityEngine;

namespace DolmusDash
{
    // =====================================================================
    //  KAYIT: cüzdan, garaj, yükseltmeler, hat yıldızları, görevler, ayarlar
    // =====================================================================

    [Serializable]
    public class SaveData
    {
        public int wallet;
        public List<string> ownedSkins = new List<string> { "klasik" };
        public string skin = "klasik";
        public int[] upgrades = new int[4];
        public int[] routeStars = new int[4];
        public string missionDate = "";
        public int[] missionIds = new int[3];
        public int[] missionProgress = new int[3];
        public bool[] missionDone = new bool[3];
        public bool sound = true;
        public bool vibration = true;
        public int totalRuns;
    }

    /// <summary>
    /// Kayıt anahtarları. Editörde proje kökünde "DolmusDash_TestKaydi.txt" dosyası "1" içeriyorsa
    /// oyun gerçek kayda dokunmaz, ayrı bir TEST kaydı kullanır. Telefonda her zaman gerçek kayıt.
    /// </summary>
    public static class SaveKeys
    {
        public const string RealSave = "DolmusDash_Save";
        public const string RealBest = "DolmusDash_Best";
        public const string TestFlagFile = "DolmusDash_TestKaydi.txt";
        static bool testMode;

        public static bool TestMode => testMode;
        public static string SaveKey => testMode ? RealSave + "_TEST" : RealSave;
        public static string BestKey => testMode ? RealBest + "_TEST" : RealBest;

        /// <summary>Oyun başlarken bir kez okunur.</summary>
        public static void Refresh()
        {
            testMode = false;
#if UNITY_EDITOR
            try
            {
                testMode = System.IO.File.Exists(TestFlagFile) && System.IO.File.ReadAllText(TestFlagFile).Trim() == "1";
            }
            catch { testMode = false; }
#endif
        }
    }

    /// <summary>Oyuncunun ilerlemesini cihazda (PlayerPrefs) JSON olarak saklar.</summary>
    public static class Save
    {
        static string Key => SaveKeys.SaveKey;
        static SaveData data;

        public static SaveData Data
        {
            get
            {
                if (data == null) Load();
                return data;
            }
        }

        public static void Load()
        {
            string json = PlayerPrefs.GetString(Key, "");
            data = string.IsNullOrEmpty(json) ? new SaveData() : JsonUtility.FromJson<SaveData>(json);
            if (data == null) data = new SaveData();
            if (data.ownedSkins == null || data.ownedSkins.Count == 0) data.ownedSkins = new List<string> { "klasik" };
            if (string.IsNullOrEmpty(data.skin)) data.skin = "klasik";
            data.upgrades = Fit(data.upgrades, 4);
            data.routeStars = Fit(data.routeStars, Routes.All.Length);
            data.missionIds = Fit(data.missionIds, 3);
            data.missionProgress = Fit(data.missionProgress, 3);
            if (data.missionDone == null || data.missionDone.Length != 3) data.missionDone = new bool[3];
        }

        static int[] Fit(int[] a, int n)
        {
            if (a != null && a.Length == n) return a;
            var r = new int[n];
            if (a != null) Array.Copy(a, r, Mathf.Min(a.Length, n));
            return r;
        }

        public static void Write()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            data = new SaveData();
            PlayerPrefs.DeleteKey(SaveKeys.BestKey);
            Write();
        }

        public static bool Spend(int amount)
        {
            if (Data.wallet < amount) return false;
            Data.wallet -= amount;
            Write();
            return true;
        }

        public static void Earn(int amount)
        {
            Data.wallet += amount;
            Write();
        }
    }

    // =====================================================================
    //  HATLAR (bölümler)
    // =====================================================================

    public class RouteDef
    {
        public int Index;
        public string Name;
        public string City;
        public string Desc;
        public int Goal;          // taşınması gereken doğru yolcu sayısı
        public float StartTime;   // zorluk eğrisine kaçıncı saniyeden başlar
        public bool Rain;
        public int Reward;
        public Color Accent;
        public Color[] Buildings;
    }

    public static class Routes
    {
        public static readonly RouteDef[] All =
        {
            new RouteDef
            {
                Index = 0, Name = "Kızılay – Ulus", City = "ANKARA", Goal = 8, StartTime = 0f, Reward = 150,
                Desc = "Başkentin en işlek hattı. Isınmak için ideal.",
                Accent = Palette.Hex("C2452D"),
                Buildings = new[] { Palette.Hex("D9CBB0"), Palette.Hex("C9B79A"), Palette.Hex("B8A58A"), Palette.Hex("E3D6BC") }
            },
            new RouteDef
            {
                Index = 1, Name = "Kadıköy – Moda", City = "İSTANBUL", Goal = 12, StartTime = 30f, Reward = 250,
                Desc = "Dar sokaklar, bol öğrenci, bol çukur!",
                Accent = Palette.Hex("2E6FA8"),
                Buildings = new[] { Palette.Hex("E8B4A0"), Palette.Hex("F2D6A2"), Palette.Hex("B9D3C2"), Palette.Hex("D7C4E2") }
            },
            new RouteDef
            {
                Index = 2, Name = "Konak – Karşıyaka", City = "İZMİR", Goal = 15, StartTime = 45f, Reward = 350, Rain = true,
                Desc = "Yağmur başladı: yollar kaygan, su birikintileri var!",
                Accent = Palette.Hex("2B8A7E"),
                Buildings = new[] { Palette.Hex("F4EFE6"), Palette.Hex("E7DCC8"), Palette.Hex("CFE3E6"), Palette.Hex("F1DCC4") }
            },
            new RouteDef
            {
                Index = 3, Name = "Tatvan – Bitlis", City = "BİTLİS", Goal = 18, StartTime = 125f, Reward = 500,
                Desc = "Gece seferi. Zor ama efsane!",
                Accent = Palette.Hex("6B4FA0"),
                Buildings = new[] { Palette.Hex("A89A8A"), Palette.Hex("8F8173"), Palette.Hex("B9AC9C"), Palette.Hex("9C8E7E") }
            },
        };

        public static readonly Color[] EndlessBuildings =
        {
            Palette.Hex("E3C9A8"), Palette.Hex("D7B49A"), Palette.Hex("C8D6C0"), Palette.Hex("E8D9B8"), Palette.Hex("D9C2D8")
        };

        public static bool IsUnlocked(int i)
        {
            return i == 0 || Save.Data.routeStars[i - 1] >= 1;
        }

        /// <summary>1 yıldız: hedefe ulaş. 2: en fazla 1 hata. 3: hatasız.</summary>
        public static int StarsFor(int mistakes)
        {
            if (mistakes == 0) return 3;
            if (mistakes <= 1) return 2;
            return 1;
        }

        public static int TotalStars()
        {
            int s = 0;
            foreach (int v in Save.Data.routeStars) s += v;
            return s;
        }
    }

    // =====================================================================
    //  GARAJ: dolmuş görünümleri ve kalıcı yükseltmeler
    // =====================================================================

    public class SkinDef
    {
        public string Id;
        public string Name;
        public int Price;
        public Color Body;
        public Color Roof;
        public Color Stripe;
    }

    public static class Garage
    {
        public static readonly SkinDef[] Skins =
        {
            new SkinDef { Id = "klasik", Name = "Klasik Sarı", Price = 0, Body = Palette.Hex("F4B92B"), Roof = Palette.Hex("F7CD5C"), Stripe = Palette.Hex("1B1F2B") },
            new SkinDef { Id = "lacivert", Name = "Gece Mavisi", Price = 300, Body = Palette.Hex("2D4F8A"), Roof = Palette.Hex("4268A8"), Stripe = Palette.Hex("F4B92B") },
            new SkinDef { Id = "turkuaz", Name = "Turkuaz", Price = 500, Body = Palette.Hex("2BA3A0"), Roof = Palette.Hex("53C2BE"), Stripe = Palette.Hex("FAF6EC") },
            new SkinDef { Id = "visne", Name = "Vişne", Price = 800, Body = Palette.Hex("9E2B3A"), Roof = Palette.Hex("BF4152"), Stripe = Palette.Hex("FAF6EC") },
            new SkinDef { Id = "retro", Name = "Retro 70'ler", Price = 1200, Body = Palette.Hex("F0E6D2"), Roof = Palette.Hex("E0D2B8"), Stripe = Palette.Hex("C2452D") },
            new SkinDef { Id = "altin", Name = "Altın Dolmuş", Price = 2000, Body = Palette.Hex("E8C547"), Roof = Palette.Hex("FFE58A"), Stripe = Palette.Hex("8A5E00") },
        };

        public static SkinDef Get(string id)
        {
            foreach (var s in Skins) if (s.Id == id) return s;
            return Skins[0];
        }

        public static SkinDef Current => Get(Save.Data.skin);
        public static bool Owns(string id) => Save.Data.ownedSkins.Contains(id);

        // ---- Yükseltmeler ----
        public const int Patience = 0, ExtraHeart = 1, Magnet = 2, Teapot = 3;

        public static readonly string[] UpgradeNames = { "Sabırlı Yolcular", "Yedek Kalp", "Simit Mıknatısı", "Büyük Demlik" };
        public static readonly string[] UpgradeDescs =
        {
            "Her seviye yolcu sabrı +%12",
            "Her seviye oyuna +1 kalple başla",
            "Simit, çay ve kalpleri yan şeritten de çeker",
            "Her seviye çay molası +1 sn ağır çekim"
        };
        static readonly int[] MaxLevels = { 3, 2, 3, 3 };
        static readonly int[] BaseCosts = { 200, 500, 250, 200 };

        public static int Level(int u) => Save.Data.upgrades[u];
        public static int MaxLevel(int u) => MaxLevels[u];
        public static int Cost(int u) => BaseCosts[u] * (Level(u) + 1);
        public static bool IsMax(int u) => Level(u) >= MaxLevels[u];

        public static bool BuyUpgrade(int u)
        {
            if (IsMax(u) || !Save.Spend(Cost(u))) return false;
            Save.Data.upgrades[u]++;
            Save.Write();
            return true;
        }

        public static bool BuyOrSelectSkin(SkinDef s)
        {
            if (!Owns(s.Id))
            {
                if (!Save.Spend(s.Price)) return false;
                Save.Data.ownedSkins.Add(s.Id);
            }
            Save.Data.skin = s.Id;
            Save.Write();
            return true;
        }

        public static float PatienceMultiplier => 1f + 0.12f * Level(Patience);
        public static int ExtraHearts => Level(ExtraHeart);
        public static int MagnetLevel => Level(Magnet);
        public static float SlowBonus => Level(Teapot);
    }

    // =====================================================================
    //  GÜNLÜK GÖREVLER
    // =====================================================================

    public enum MissionType { Students, Aunties, NearMiss, Simit, RunCash, Fast, Streak, Night, DropOff, RouteWin }

    public class MissionDef
    {
        public MissionType Type;
        public int Target;
        public int Reward;
        public string Text;
        public bool IsRunMax; // tek turdaki en iyi değer mi, yoksa gün boyu toplam mı
    }

    public static class Missions
    {
        public static readonly MissionDef[] Pool =
        {
            new MissionDef { Type = MissionType.Students, Target = 4, Reward = 120, Text = "4 öğrenci taşı" },
            new MissionDef { Type = MissionType.Aunties, Target = 3, Reward = 120, Text = "3 teyzeyi taşı" },
            new MissionDef { Type = MissionType.NearMiss, Target = 3, Reward = 150, Text = "3 kez kıl payı kurtul" },
            new MissionDef { Type = MissionType.Simit, Target = 10, Reward = 100, Text = "10 simit topla" },
            new MissionDef { Type = MissionType.RunCash, Target = 300, Reward = 200, Text = "Tek seferde 300 TL kasa yap", IsRunMax = true },
            new MissionDef { Type = MissionType.Fast, Target = 5, Reward = 150, Text = "5 kez 3 saniyede para üstü ver" },
            new MissionDef { Type = MissionType.Streak, Target = 1, Reward = 150, Text = "SERİ x2'ye ulaş" },
            new MissionDef { Type = MissionType.Night, Target = 1, Reward = 250, Text = "Serbest seferde geceye ulaş" },
            new MissionDef { Type = MissionType.DropOff, Target = 3, Reward = 150, Text = "\"İnecek var!\" diyen 3 yolcuyu indir" },
            new MissionDef { Type = MissionType.RouteWin, Target = 1, Reward = 200, Text = "Bir hattı tamamla" },
        };

        /// <summary>Gün değiştiyse o günün 3 görevini seçer.</summary>
        public static void EnsureToday()
        {
            var d = Save.Data;
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            if (d.missionDate == today) return;
            d.missionDate = today;
            int seed = 17;
            foreach (char ch in today) seed = seed * 31 + ch;
            var rnd = new System.Random(seed);
            var ids = new List<int>();
            while (ids.Count < 3)
            {
                int id = rnd.Next(Pool.Length);
                if (!ids.Contains(id)) ids.Add(id);
            }
            for (int i = 0; i < 3; i++)
            {
                d.missionIds[i] = ids[i];
                d.missionProgress[i] = 0;
                d.missionDone[i] = false;
            }
            Save.Write();
        }

        public static MissionDef Def(int slot) => Pool[Mathf.Clamp(Save.Data.missionIds[slot], 0, Pool.Length - 1)];

        public static int OpenCount()
        {
            EnsureToday();
            int n = 0;
            for (int i = 0; i < 3; i++) if (!Save.Data.missionDone[i]) n++;
            return n;
        }

        /// <summary>Bir olay oldu: ilgili görevlerin ilerlemesini artır. Tamamlananları döndürür.</summary>
        public static void Report(MissionType type, int amount, Action<MissionDef> onComplete)
        {
            EnsureToday();
            var d = Save.Data;
            bool changed = false;
            for (int i = 0; i < 3; i++)
            {
                var def = Def(i);
                if (def.Type != type || d.missionDone[i]) continue;
                int before = d.missionProgress[i];
                d.missionProgress[i] = def.IsRunMax ? Mathf.Max(before, amount) : before + amount;
                if (d.missionProgress[i] != before) changed = true;
                if (d.missionProgress[i] >= def.Target)
                {
                    d.missionProgress[i] = def.Target;
                    d.missionDone[i] = true;
                    d.wallet += def.Reward;
                    changed = true;
                    onComplete?.Invoke(def);
                }
            }
            if (changed) Save.Write();
        }
    }
}
