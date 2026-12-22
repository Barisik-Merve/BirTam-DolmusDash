using UnityEngine;

namespace DolmusDash
{
    public enum GameState { Menu, Countdown, Playing, Paused, GameOver }

    /// <summary>Bir seferin sonucu (sonuç ekranı için).</summary>
    public class RunResult
    {
        public bool IsRoute;
        public bool Won;
        public string Title;
        public int Stars;
        public bool NewStars;
        public int Earned;        // cüzdana eklenen toplam
        public int RouteReward;
        public bool NewBest;
    }

    /// <summary>
    /// Oyunun beyni: durum makinesi (menü, geri sayım, oyun, mola, bitti), mod seçimi
    /// (hat veya serbest sefer), ödüller ve tüm sistemlerin bağlandığı yer.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        const float CountdownTime = 3f;

        public static GameManager I { get; private set; }

        public GameConfig Config { get; private set; }
        public WorldLayout Layout { get; private set; }
        public Camera Cam { get; private set; }
        public GameState State { get; private set; } = GameState.Menu;
        public float PlayTime { get; private set; }
        public bool CanRestart { get; set; }
        public RouteDef Route { get; private set; }   // null = serbest sefer

        public DifficultyManager Difficulty { get; private set; }
        public ScoreManager Score { get; private set; }
        public FareSystem Fares { get; private set; }
        public FeedbackManager Feedback { get; private set; }
        public RoadScroller Road { get; private set; }
        public LaneController Player { get; private set; }
        public TrafficSpawner Traffic { get; private set; }
        public WorldFX FX { get; private set; }
        public Weather Weather { get; private set; }
        public ChangeTrayUI Tray { get; private set; }
        public HudUI Hud { get; private set; }
        public MenuUI Menu { get; private set; }
        public InputReader Controls { get; private set; }

        float countdown;
        int lastBeep;
        int lastStage;
        bool nightReported;

        public void Setup(GameConfig config, WorldLayout layout, Camera cam)
        {
            I = this;
            Config = config;
            Layout = layout;
            Cam = cam;
            SaveKeys.Refresh();
            if (SaveKeys.TestMode) Debug.Log("Dolmuş Dash: TEST KAYDI kullanılıyor, gerçek kayda dokunulmuyor.");
            Save.Load();
            Missions.EnsureToday();

            Difficulty = new DifficultyManager(config);
            Score = new ScoreManager(config, this);
            Fares = new FareSystem(this);

            Road = new GameObject("Road").AddComponent<RoadScroller>();
            Road.Init(this);
            Weather = new GameObject("Weather").AddComponent<Weather>();
            Weather.Init(this);
            Player = new GameObject("Dolmus").AddComponent<LaneController>();
            Player.Init(this);
            Traffic = new GameObject("Traffic").AddComponent<TrafficSpawner>();
            Traffic.Init(this);
            FX = new GameObject("FX").AddComponent<WorldFX>();
            FX.Init(this);

            var canvas = UIFactory.CreateCanvas();
            Tray = canvas.gameObject.AddComponent<ChangeTrayUI>();
            Tray.Build(this, canvas.transform);
            Feedback = gameObject.AddComponent<FeedbackManager>();
            Feedback.Init(this, canvas.transform);
            Hud = canvas.gameObject.AddComponent<HudUI>();
            Hud.Build(this, canvas.transform);
            Menu = canvas.gameObject.AddComponent<MenuUI>();
            Menu.Build(this, canvas.transform);
            Hud.BringToastToFront();

            Controls = gameObject.AddComponent<InputReader>();
            Controls.Init(this);

            GoToMenu();
        }

        void Update()
        {
            float dt = Time.deltaTime;

            switch (State)
            {
                case GameState.Menu:
                    Road.Tick(dt * 0.6f);
                    return;
                case GameState.Countdown:
                    UpdateCountdown(dt);
                    return;
                case GameState.Playing:
                    break;
                default:
                    return;
            }

            PlayTime += dt;
            Difficulty.Paying = Fares.Active != null;
            bool wasBraking = Difficulty.Braking;
            Difficulty.Tick(dt);
            if (Difficulty.Braking && !wasBraking) Feedback.Brake();
            Difficulty.Evaluate(PlayTime);

            if (Difficulty.Stage != lastStage)
            {
                lastStage = Difficulty.Stage;
                Feedback.StageUp();
                Hud.ShowBanner("AŞAMA " + lastStage + " · " + Difficulty.StageName.ToUpper(),
                    Difficulty.TimeOfDay + " oldu! " + DifficultyManager.NewsOf(lastStage), Palette.Yellow);

                if (Route == null && lastStage == 4 && Random.value < 0.6f)
                {
                    Weather.SetRain(true);
                    Hud.Toast("Yağmur başladı! Yol kaygan, su birikintilerine dikkat.");
                }
                if (lastStage == 7 && Weather.Raining && (Route == null || !Route.Rain))
                {
                    Weather.SetRain(false);
                    Hud.Toast("Yağmur dindi, şafak söküyor.");
                }
                if (Route == null && lastStage == 5 && !nightReported)
                {
                    nightReported = true;
                    ReportMission(MissionType.Night, 1);
                }
            }

            Road.Tick(dt);
            Player.Tick(dt);
            Traffic.Tick(dt);
            if (State != GameState.Playing) return; // kaza olduysa dur
            Fares.Tick(dt * Difficulty.TimeScale);
            if (State != GameState.Playing) return; // sabır biterken son kalp gittiyse mesafe puanı eklenmez
            Score.AddDistance(Difficulty.Speed * dt);

            if (Route != null && Score.Served >= Route.Goal && State == GameState.Playing)
                WinRoute();
        }

        void UpdateCountdown(float dt)
        {
            Road.Tick(dt * 0.6f);
            Player.Tick(dt);
            countdown -= dt;
            int n = Mathf.CeilToInt(countdown);
            float frac = countdown - Mathf.Floor(countdown);
            if (n != lastBeep)
            {
                lastBeep = n;
                if (n > 0) Feedback.Beep(false);
            }
            if (countdown > 0f)
            {
                Hud.SetCountdown(n.ToString(), frac);
            }
            else
            {
                Feedback.Beep(true);
                Hud.SetCountdown("", 0f);
                State = GameState.Playing;
                if (Route != null)
                    Hud.ShowBanner(Route.Name.ToUpper(), Route.City + " · " + Difficulty.TimeOfDay + " · Hedef " + Route.Goal + " doğru para üstü", Palette.Yellow);
                else
                    Hud.ShowBanner("YOLA ÇIK!", "Serbest sefer · Aşama 1 · " + Difficulty.TimeOfDay, Palette.Yellow);
            }
        }

        // =====================================================================

        /// <summary>Aynı modu tekrar başlatır.</summary>
        public void StartGame()
        {
            StartGame(Route);
        }

        /// <summary>route = null ise serbest sefer (sonsuz mod).</summary>
        public void StartGame(RouteDef route)
        {
            Route = route;
            Time.timeScale = 1f;
            CanRestart = false;
            nightReported = false;
            Missions.EnsureToday();

            Traffic.Clear();
            Traffic.ResetTimers();
            FX.Clear();
            Fares.Reset();
            Score.Reset();
            Difficulty.Reset();
            PlayTime = route != null ? route.StartTime : 0f;
            Difficulty.Evaluate(PlayTime);
            lastStage = Difficulty.Stage;
            Road.SetTheme(route != null ? route.Buildings : Routes.EndlessBuildings);
            Weather.ResetInstant(route != null && route.Rain);
            Player.RefreshSkin();
            Player.ResetPlayer();
            Controls.ResetState();

            Menu.HideAll();
            Hud.HideAll();
            Hud.ShowHud(true);
            countdown = CountdownTime;
            lastBeep = -1;
            State = GameState.Countdown;
            Feedback.Click();
        }

        public void GameOver(string reason)
        {
            if (State != GameState.Playing) return;
            State = GameState.GameOver;
            EndRun(false, reason);
        }

        void WinRoute()
        {
            if (State != GameState.Playing) return;
            State = GameState.GameOver;
            Feedback.Win();
            FX.Sparkle(Player.Position + new Vector3(0f, 2f, 0f), Palette.Yellow);
            EndRun(true, "HAT TAMAMLANDI!");
        }

        void EndRun(bool won, string title)
        {
            var r = new RunResult { IsRoute = Route != null, Won = won, Title = title };
            int earned = Score.Revenue;

            if (Route != null && won)
            {
                r.Stars = Routes.StarsFor(Score.Mistakes);
                int prev = Save.Data.routeStars[Route.Index];
                if (r.Stars > prev)
                {
                    Save.Data.routeStars[Route.Index] = r.Stars;
                    r.NewStars = true;
                }
                r.RouteReward = Route.Reward;
                earned += Route.Reward;
                ReportMission(MissionType.RouteWin, 1);
            }
            if (Route == null)
            {
                Score.SaveBest();
                r.NewBest = Score.NewBest;
            }

            ReportMission(MissionType.RunCash, Score.Revenue);
            Save.Data.totalRuns++;
            r.Earned = earned;
            Save.Earn(earned);
            Hud.ShowResult(r);
        }

        public void NextRoute()
        {
            if (Route == null) { StartGame(null); return; }
            int next = Route.Index + 1;
            if (next < Routes.All.Length && Routes.IsUnlocked(next)) StartGame(Routes.All[next]);
            else GoToMenu();
        }

        public void ReportMission(MissionType type, int amount)
        {
            Missions.Report(type, amount, def =>
            {
                Hud.Toast("Görev tamamlandı: " + def.Text + "  +" + def.Reward + " TL");
                Feedback.StreakUp();
            });
        }

        public void TogglePause()
        {
            Controls.ResetState();
            if (State == GameState.Playing)
            {
                State = GameState.Paused;
                Time.timeScale = 0f;
                Hud.ShowPause(true);
            }
            else if (State == GameState.Paused)
            {
                State = GameState.Playing;
                Time.timeScale = 1f;
                Hud.ShowPause(false);
            }
        }

        public void GoToMenu()
        {
            Time.timeScale = 1f;
            State = GameState.Menu;
            if (Controls != null) Controls.ResetState();
            Route = null;
            Traffic.Clear();
            FX.Clear();
            Fares.Reset();
            Score.Reset();
            Difficulty.Reset();
            Road.SetTheme(Routes.EndlessBuildings);
            Weather.ResetInstant(false);
            Player.RefreshSkin();
            Player.ResetPlayer();
            Hud.HideAll();
            Hud.ShowHud(false);
            Menu.ShowMain();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused && State == GameState.Playing) TogglePause();
        }

        void OnApplicationFocus(bool focus)
        {
            if (!focus && Controls != null) Controls.ResetState(); // odak kaybında basılı kalan dokunuşları temizle
        }
    }
}
