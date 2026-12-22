// Teslim için Windows derlemesi alır. Proje ayarlarını derlemeden sonra eski hâline döndürür.
// Aktif derleme platformu Windows değilse hiçbir şey yapmaz (platform değiştirilmez).
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DolmusDash.EditorTools
{
    public static class DolmusDashBuild
    {
        const string OutDir = "Build/Windows";
        const string ExeName = "BirTam.exe";

        [MenuItem("Dolmuş Dash/Teslim İçin Windows Derlemesi Al (.exe)", false, 31)]
        static void BuildWindows()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64 &&
                EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows)
            {
                EditorUtility.DisplayDialog("Dolmuş Dash", "Aktif platform Windows değil. Platform değiştirilmedi, derleme alınmadı.", "Tamam");
                return;
            }

            string[] scenes = { "Assets/DolmusDash/Scenes/DolmusDash.unity" };

            // Eski ayarları sakla
            var oldMode = PlayerSettings.fullScreenMode;
            int oldW = PlayerSettings.defaultScreenWidth, oldH = PlayerSettings.defaultScreenHeight;
            bool oldNative = PlayerSettings.defaultIsNativeResolution;
            bool oldResizable = PlayerSettings.resizableWindow;

            BuildReport report;
            try
            {
                // Dikey telefon oranında pencere (9:16)
                PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
                PlayerSettings.defaultIsNativeResolution = false;
                PlayerSettings.defaultScreenWidth = 450;
                PlayerSettings.defaultScreenHeight = 800;
                PlayerSettings.resizableWindow = true;

                Directory.CreateDirectory(OutDir);
                var opt = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = Path.Combine(OutDir, ExeName),
                    target = EditorUserBuildSettings.activeBuildTarget,
                    options = BuildOptions.None
                };
                report = BuildPipeline.BuildPlayer(opt);
            }
            finally
            {
                PlayerSettings.fullScreenMode = oldMode;
                PlayerSettings.defaultScreenWidth = oldW;
                PlayerSettings.defaultScreenHeight = oldH;
                PlayerSettings.defaultIsNativeResolution = oldNative;
                PlayerSettings.resizableWindow = oldResizable;
                AssetDatabase.SaveAssets();
            }

            var s = report.summary;
            string msg = "Sonuç: " + s.result + "\nHata: " + s.totalErrors + "  Uyarı: " + s.totalWarnings +
                         "\nBoyut: " + (s.totalSize / (1024f * 1024f)).ToString("0.0") + " MB\nSüre: " + s.totalTime.TotalSeconds.ToString("0") + " sn\nKlasör: " + Path.GetFullPath(OutDir);
            File.WriteAllText(Path.Combine(OutDir, "DERLEME_SONUCU.txt"), msg);
            Debug.Log("[DolmusDash] " + msg.Replace("\n", " | "));
            EditorUtility.DisplayDialog("Dolmuş Dash", msg, "Tamam");
        }

        [MenuItem("Dolmuş Dash/Windows Derlemesini Çalıştır", false, 32)]
        static void RunWindows()
        {
            string exe = Path.GetFullPath(Path.Combine(OutDir, ExeName));
            if (!File.Exists(exe))
            {
                EditorUtility.DisplayDialog("Dolmuş Dash", "Önce derleme alın: " + exe, "Tamam");
                return;
            }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var proc = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe) });
            double windowAt = -1;
            EditorApplication.CallbackFunction poll = null;
            poll = () =>
            {
                double t = sw.Elapsed.TotalSeconds;
                bool exited = proc.HasExited;
                if (!exited && windowAt < 0) { proc.Refresh(); if (proc.MainWindowHandle != System.IntPtr.Zero) windowAt = t; }
                if (t < 12 && !exited) return;
                EditorApplication.update -= poll;
                string log = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile), "AppData", "LocalLow", PlayerSettings.companyName, PlayerSettings.productName, "Player.log");
                string report = "Çalıştırma: " + System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") +
                                "\n12 sn sonra çalışıyor mu: " + (exited ? "HAYIR (çıkış kodu " + proc.ExitCode + ")" : "EVET") +
                                "\nPencere açılış süresi: " + (windowAt < 0 ? "ölçülemedi" : windowAt.ToString("0.0") + " sn");
                if (File.Exists(log))
                {
                    string[] lines;
                    try { using (var fs = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) using (var r = new StreamReader(fs)) lines = r.ReadToEnd().Split('\n'); }
                    catch (System.Exception e) { lines = new[] { "okunamadı: " + e.Message }; }
                    int errors = 0; foreach (var l in lines) if (l.Contains("Exception") || l.Contains("Error")) errors++;
                    report += "\nPlayer.log satır: " + lines.Length + ", hata/istisna satırı: " + errors;
                }
                File.WriteAllText(Path.Combine(OutDir, "CALISTIRMA_KONTROLU.txt"), report);
                Debug.Log("[DolmusDash] " + report.Replace("\n", " | "));
            };
            EditorApplication.update += poll;
        }
    }
}
