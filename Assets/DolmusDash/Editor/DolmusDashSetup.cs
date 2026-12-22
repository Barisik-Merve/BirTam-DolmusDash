using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DolmusDash.EditorTools
{
    /// <summary>
    /// Unity'nin üst menüsüne "Dolmuş Dash" ekler. Tek tıkla sahneyi kurar ve ayarları yapar.
    /// </summary>
    public static class DolmusDashSetup
    {
        const string Folder = "Assets/DolmusDash";
        const string ScenePath = Folder + "/Scenes/DolmusDash.unity";
        const string ConfigPath = Folder + "/DolmusDashConfig.asset";

        [MenuItem("Dolmuş Dash/1) Sahneyi Kur ve Aç", false, 1)]
        public static void SetupScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(Folder + "/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 10f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color32(0xC9, 0xBF, 0xA8, 0xFF);
            camGO.transform.position = new Vector3(0f, 0f, -10f);
            camGO.AddComponent<AudioListener>();

            var boot = new GameObject("DolmusDash").AddComponent<DolmusDashBootstrap>();
            var cfg = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
            if (cfg != null) boot.config = cfg;

            EditorSceneManager.SaveScene(scene, ScenePath);

            // Build ayarları: sahne ilk sırada, ekran dikey
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            scenes.RemoveAll(s => s.path == ScenePath);
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.productName = "Dolmus Dash";
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Dolmuş Dash",
                "Sahne hazır!\n\n" +
                "1) Game penceresinin üstündeki çözünürlük menüsünden dikey bir boyut seç (ör. 1080x1920).\n" +
                "2) Play'e bas.\n\n" +
                "Klavye: ← → şerit · 1-5 para · Enter ver · Backspace geri al · Esc mola",
                "Tamam");
        }

        [MenuItem("Dolmuş Dash/2) Ayar Dosyası Oluştur", false, 2)]
        public static void CreateConfig()
        {
            var cfg = AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
            if (cfg == null)
            {
                cfg = ScriptableObject.CreateInstance<GameConfig>();
                AssetDatabase.CreateAsset(cfg, ConfigPath);
                AssetDatabase.SaveAssets();
            }

            var boot = Object.FindFirstObjectByType<DolmusDashBootstrap>();
            if (boot != null)
            {
                boot.config = cfg;
                EditorUtility.SetDirty(boot);
                EditorSceneManager.MarkSceneDirty(boot.gameObject.scene);
                EditorSceneManager.SaveScene(boot.gameObject.scene);
            }

            Selection.activeObject = cfg;
            EditorGUIUtility.PingObject(cfg);
        }

        [MenuItem("Dolmuş Dash/3) En İyi Skoru Sıfırla", false, 20)]
        public static void ResetBest()
        {
            SaveKeys.Refresh();
            if (!EditorUtility.DisplayDialog("En iyi skor sıfırlansın mı?", (SaveKeys.TestMode ? "TEST kaydının" : "GERÇEK kaydın") + " en iyi skoru silinecek.", "Sıfırla", "Vazgeç")) return;
            PlayerPrefs.DeleteKey(SaveKeys.BestKey);
            Debug.Log("Dolmuş Dash: en iyi skor sıfırlandı (" + SaveKeys.BestKey + ").");
        }

        [MenuItem("Dolmuş Dash/4) Tüm İlerlemeyi Sıfırla", false, 21)]
        public static void ResetProgress()
        {
            SaveKeys.Refresh();
            if (!EditorUtility.DisplayDialog("Tüm ilerleme sıfırlansın mı?", (SaveKeys.TestMode ? "TEST kaydı" : "GERÇEK kayıt") + " silinecek: cüzdan, garaj, yıldızlar, görevler, rekor.", "Sıfırla", "Vazgeç")) return;
            Save.ResetAll();
            Debug.Log("Dolmuş Dash: ilerleme sıfırlandı (" + SaveKeys.SaveKey + ").");
        }

        [MenuItem("Dolmuş Dash/5) Sunum İçin +2000 TL Ekle", false, 22)]
        public static void DemoMoney()
        {
            SaveKeys.Refresh();
            Save.Load();
            Save.Earn(2000);
            Debug.Log("Dolmuş Dash: cüzdana 2000 TL eklendi (toplam " + Save.Data.wallet + " TL).");
        }

        [MenuItem("Dolmuş Dash/6) Sunum İçin Tüm Hatları Aç", false, 23)]
        public static void UnlockRoutes()
        {
            SaveKeys.Refresh();
            Save.Load();
            for (int i = 0; i < Save.Data.routeStars.Length; i++)
                if (Save.Data.routeStars[i] < 1) Save.Data.routeStars[i] = 1;
            Save.Write();
            Debug.Log("Dolmuş Dash: tüm hatlar açıldı.");
        }

        // ---------------- Kayıt ve test yardımcıları ----------------
        // Kurallar: hiçbir yedek dosyasının üzerine yazılmaz, geri yükleme her zaman onay ister,
        // otomatik geri yükleme yoktur. Dosyalar proje kökünde (Assets dışında) durur.
        const string BackupFile = "DolmusDash_IlerlemeYedegi.txt";
        static readonly string[] ProgressKeys = { SaveKeys.RealSave, SaveKeys.RealBest };

        static string[] ReadRealProgress()
        {
            var lines = new List<string>();
            foreach (var k in ProgressKeys)
            {
                if (!PlayerPrefs.HasKey(k)) { lines.Add(k + "\t-"); continue; }
                string v = k == SaveKeys.RealBest ? PlayerPrefs.GetInt(k, 0).ToString() : PlayerPrefs.GetString(k, "");
                lines.Add(k + "\t" + v);
            }
            return lines.ToArray();
        }

        /// <summary>Gerçek kaydı yeni, tarihli bir dosyaya yazar (sadece okur, kayda dokunmaz).</summary>
        static string WriteDatedSnapshot(string tag)
        {
            string name = "DolmusDash_Kayit_" + System.DateTime.Now.ToString("yyyy-MM-dd_HHmmss") + tag + ".txt";
            int n = 2;
            while (File.Exists(name)) name = name.Replace(".txt", "_" + n++ + ".txt");
            File.WriteAllLines(name, ReadRealProgress());
            return name;
        }

        // Editör her açıldığında (oturum başına bir kez) gerçek kaydın tarihli kopyasını alır.
        // Bu yalnız okuma yapar; hiçbir şeyi geri yüklemez.
        [InitializeOnLoadMethod]
        static void SnapshotOncePerSession()
        {
            if (SessionState.GetBool("DolmusDash_Snapshot", false)) return;
            SessionState.SetBool("DolmusDash_Snapshot", true);
            EditorApplication.delayCall += () =>
            {
                try { Debug.Log("Dolmuş Dash: gerçek kaydın tarihli kopyası alındı → " + WriteDatedSnapshot("_otomatik")); }
                catch (System.Exception e) { Debug.LogWarning("Dolmuş Dash: tarihli kopya alınamadı: " + e.Message); }
            };
        }

        [MenuItem("Dolmuş Dash/Test/Güncel Kaydı Tarihli Yedekle", false, 40)]
        public static void BackupProgress()
        {
            Debug.Log("Dolmuş Dash: gerçek kayıt yedeklendi → " + Path.GetFullPath(WriteDatedSnapshot("")));
        }

        [MenuItem("Dolmuş Dash/Test/Yedekten Geri Yükle (onaylı)...", false, 41)]
        public static void RestoreProgress()
        {
            if (Application.isPlaying) { Debug.LogWarning("Önce Play modunu durdur, sonra geri yükle."); return; }
            string path = EditorUtility.OpenFilePanel("Geri yüklenecek Dolmuş Dash yedeğini seç", Path.GetFullPath("."), "txt");
            if (string.IsNullOrEmpty(path)) return;
            var lines = File.ReadAllLines(path);
            string summary = string.Join("\n", lines).Replace("\t", " = ");
            if (summary.Length > 600) summary = summary.Substring(0, 600) + "…";
            if (!EditorUtility.DisplayDialog("Kaydı geri yükle?",
                "Gerçek kayıt şu dosyadaki değerlerle DEĞİŞTİRİLECEK:\n" + Path.GetFileName(path) + "\n\n" + summary +
                "\n\nÖnce mevcut kaydın tarihli kopyası alınır.", "Evet, geri yükle", "Vazgeç")) return;

            Debug.Log("Dolmuş Dash: geri yüklemeden önce kopya → " + WriteDatedSnapshot("_geriyuklemeOncesi"));
            foreach (var line in lines)
            {
                int tab = line.IndexOf('\t');
                if (tab < 0) continue;
                string k = line.Substring(0, tab), v = line.Substring(tab + 1);
                if (k != SaveKeys.RealSave && k != SaveKeys.RealBest) continue;
                if (v == "-") PlayerPrefs.DeleteKey(k);
                else if (k == SaveKeys.RealBest) PlayerPrefs.SetInt(k, int.Parse(v));
                else PlayerPrefs.SetString(k, v);
            }
            PlayerPrefs.Save();
            Debug.Log("Dolmuş Dash: kayıt geri yüklendi ← " + Path.GetFileName(path));
        }

        // ---------------- Senaryo testi (yalnız editör + TEST kaydı) ----------------
        // Trafik şansa bağlı olduğu için hat sonu kurallarını oyunun kendi koduyla adım adım dener:
        // 1 yanlış ödeme → hedefe bir kala doğru ödemeler → bahşiş (hat bitmemeli) → son doğru ödeme (bir kez ödül).
        [MenuItem("Dolmuş Dash/Test/Senaryo: Tek Hata + Bahşiş + Hat Sonu", false, 60)]
        public static void ScenarioRouteEnd()
        {
            var gm = GameManager.I;
            if (!Application.isPlaying || gm == null) { Debug.LogWarning("Senaryo: önce Play'e bas ve bir HAT başlat."); return; }
            if (!SaveKeys.TestMode) { Debug.LogWarning("Senaryo: yalnız TEST KAYDI açıkken çalışır (gerçek kayıt korunur)."); return; }
            if (gm.Route == null || gm.State != GameState.Playing) { Debug.LogWarning("Senaryo: bir hatta, sürüş sırasında çalıştır."); return; }
            gm.StartCoroutine(RunScenario(gm));
        }

        static System.Collections.IEnumerator RunScenario(GameManager gm)
        {
            var route = gm.Route;
            var s = gm.Score;
            int walletBefore = Save.Data.wallet;
            int starsBefore = Save.Data.routeStars[route.Index];
            int mistakesBefore = s.Mistakes;
            Debug.Log("SENARYO başladı: " + route.Name + " · hedef " + route.Goal + " · cüzdan " + walletBefore + " TL · yıldız " + starsBefore + " · hata " + mistakesBefore);

            s.Wrong("Yolcular şikâyet etti!", "senaryo: bilerek yanlış ödeme");
            for (int i = s.Served; i < route.Goal - 1; i++) s.Correct(false, gm.Config.fullFare, 0);
            int tipPts = s.AddTip(gm.Config.fullFare);
            Debug.Log("SENARYO: hedefe bir kala bahşiş verildi (+" + tipPts + " puan) · doğru yolcu " + s.Served + "/" + route.Goal);

            yield return new WaitForSecondsRealtime(0.5f);
            bool stillPlaying = gm.State == GameState.Playing;
            Debug.Log(stillPlaying
                ? "SENARYO GEÇTİ: bahşişten sonra hat bitmedi (" + s.Served + "/" + route.Goal + ")."
                : "SENARYO BAŞARISIZ: bahşişten sonra durum " + gm.State + ".");
            if (!stillPlaying) yield break;

            int revenue = s.Revenue + gm.Config.fullFare; // son ödemeyle birlikte kasa
            s.Correct(false, gm.Config.fullFare, 0);
            Debug.Log("SENARYO: son doğru ödeme verildi · doğru yolcu " + s.Served + "/" + route.Goal + " · toplam hata " + s.Mistakes);

            yield return new WaitForSecondsRealtime(2.5f);
            int stars = Save.Data.routeStars[route.Index];
            int gained = Save.Data.wallet - walletBefore;
            int expected = revenue + route.Reward;
            Debug.Log("SENARYO SONUÇ: durum " + gm.State + " · hata " + s.Mistakes + " · yıldız " + stars + " (beklenen " + Routes.StarsFor(s.Mistakes) + ")" +
                      " · cüzdana eklenen " + gained + " TL (beklenen kasa " + revenue + " + ödül " + route.Reward + " = " + expected + ")" +
                      (gained == expected ? " · ÖDÜL BİR KEZ VERİLDİ" : " · ÖDÜL FARKLI!"));
        }

        // Sunum için: Game görünümünü (editör çerçevesi olmadan) PNG olarak proje kökündeki Sunum_Ekran klasörüne kaydeder.
        [MenuItem("Dolmuş Dash/Sunum İçin Ekran Görüntüsü Kaydet (PNG)", false, 30)]
        public static void CaptureForSlides()
        {
            if (!Application.isPlaying) { Debug.LogWarning("Ekran görüntüsü için önce Play'e bas (Game görünümü açık olmalı)."); return; }
            Directory.CreateDirectory("Sunum_Ekran");
            string path = "Sunum_Ekran/BirTam_" + System.DateTime.Now.ToString("HHmmss") + ".png";
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("Dolmuş Dash: ekran görüntüsü kaydedildi → " + Path.GetFullPath(path));
        }

        [MenuItem("Dolmuş Dash/Test/Test Kaydını Aç (gerçek kayda dokunma)", false, 43)]
        public static void TestModeOn()
        {
            File.WriteAllText(SaveKeys.TestFlagFile, "1");
            Debug.Log("Dolmuş Dash: TEST KAYDI açık. Play modunda gerçek kayıt kullanılmaz.");
        }

        [MenuItem("Dolmuş Dash/Test/Test Kaydını Kapat", false, 44)]
        public static void TestModeOff()
        {
            File.WriteAllText(SaveKeys.TestFlagFile, "0");
            Debug.Log("Dolmuş Dash: TEST KAYDI kapalı. Play modunda gerçek kayıt kullanılır.");
        }

        [MenuItem("Dolmuş Dash/Test/Test Kaydını Sıfırla", false, 45)]
        public static void TestReset()
        {
            PlayerPrefs.DeleteKey(SaveKeys.RealSave + "_TEST");
            PlayerPrefs.DeleteKey(SaveKeys.RealBest + "_TEST");
            PlayerPrefs.Save();
            Debug.Log("Dolmuş Dash: test kaydı sıfırlandı (gerçek kayıt değişmedi).");
        }

        [MenuItem("Dolmuş Dash/Test/SampleScene'i Derleme Listesinden Çıkar", false, 42)]
        public static void CleanBuildList()
        {
            var keep = new List<EditorBuildSettingsScene>();
            foreach (var sc in EditorBuildSettings.scenes)
                if (!sc.path.EndsWith("SampleScene.unity")) keep.Add(sc);
            EditorBuildSettings.scenes = keep.ToArray();
            Debug.Log("Dolmuş Dash: derleme listesinde " + keep.Count + " sahne kaldı (SampleScene dosyası silinmedi).");
        }
    }
}
