using UnityEngine;

namespace DolmusDash
{
    /// <summary>Puan, kasa (hasılat), mesafe, seri, kalpler, istatistikler ve en iyi skor.</summary>
    public class ScoreManager
    {
        static string BestKey => SaveKeys.BestKey;

        readonly GameConfig c;
        readonly GameManager gm;
        float nextMilestone;

        public int Score { get; private set; }
        public int Hearts { get; private set; }
        public int Streak { get; private set; }
        public int Best { get; private set; }
        public float Meters { get; private set; }
        public bool NewBest { get; private set; }

        // İstatistikler (oyun sonu ekranı için)
        public int Revenue { get; private set; }
        public int Served { get; private set; }
        public int Mistakes { get; private set; }
        public int NearMisses { get; private set; }
        public int Simits { get; private set; }

        public int MaxHearts => c.startHearts + Garage.ExtraHearts;
        public int DropOffs { get; private set; }
        public int StreakGoal => c.streakForDouble;
        public int Multiplier => Streak >= c.streakForDouble ? 2 : 1;

        public ScoreManager(GameConfig config, GameManager manager)
        {
            c = config;
            gm = manager;
            Best = PlayerPrefs.GetInt(BestKey, 0);
            Reset();
        }

        public void Reset()
        {
            Score = 0;
            Hearts = MaxHearts;
            Streak = 0;
            DropOffs = 0;
            Meters = 0f;
            nextMilestone = 100f;
            NewBest = false;
            Revenue = 0;
            Served = 0;
            Mistakes = 0;
            NearMisses = 0;
            Simits = 0;
        }

        public void AddDistance(float units)
        {
            Meters += units * c.metersPerUnit;
            while (Meters >= nextMilestone)
            {
                Score += c.pointsPer100m * Multiplier;
                nextMilestone += 100f;
            }
        }

        /// <summary>Doğru para üstü. Kazanılan puanı döndürür.</summary>
        public int Correct(bool fast, int fare, int bonus)
        {
            Streak++;
            Served++;
            Revenue += fare;
            int pts = (c.correctPoints + (fast ? c.fastBonus : 0) + bonus) * Multiplier;
            Score += pts;
            if (Streak == c.streakForDouble)
            {
                gm.Feedback.StreakUp();
                gm.Hud.ShowBanner("SERİ x2!", "Puanların artık iki katı", Palette.Yellow);
                gm.ReportMission(MissionType.Streak, 1);
            }
            return pts;
        }

        /// <summary>"Üstü kalsın!" bahşişi: gelir ve puan verir ama doğru ödeme (Served) sayılmaz.</summary>
        public int AddTip(int fare)
        {
            Revenue += fare + 10;
            int pts = c.tipPoints * Multiplier;
            Score += pts;
            return pts;
        }

        public int AddNearMiss()
        {
            NearMisses++;
            int pts = 3 * Multiplier;
            Score += pts;
            return pts;
        }

        public int AddSimit()
        {
            Simits++;
            int pts = 5 * Multiplier;
            Score += pts;
            return pts;
        }

        public int AddDropOff()
        {
            DropOffs++;
            int pts = 15 * Multiplier;
            Score += pts;
            return pts;
        }

        public void MissDropOff()
        {
            Streak = 0;
        }

        public bool AddHeart()
        {
            if (Hearts >= MaxHearts) return false;
            Hearts++;
            return true;
        }

        /// <summary>
        /// Ortak can kaybı: kaza, yanlış para üstü ve sabrı tükenen yolcu buradan geçer.
        /// Bir kalp götürür, seriyi sıfırlar, hata sayısını bir artırır.
        /// Son kalp giderse oyunu bitirir ve true döndürür.
        /// </summary>
        public bool LoseHeart(string gameOverReason, string cause = null)
        {
            if (gm.State != GameState.Playing || Hearts <= 0) return Hearts <= 0;
            Streak = 0;
            Mistakes++;
            Hearts--;
            Debug.Log("Dolmuş Dash: -1 kalp (" + (cause ?? gameOverReason) + ") · kalan " + Hearts + " · t=" + gm.PlayTime.ToString("0.0"));
            if (Hearts > 0) return false;
            gm.GameOver(gameOverReason);
            return true;
        }

        /// <summary>Yanlış para üstü veya sabrı tükenen yolcu.</summary>
        public bool Wrong(string gameOverReason = "Yolcular şikâyet etti!", string cause = null)
        {
            return LoseHeart(gameOverReason, cause);
        }

        public void ResetBest()
        {
            Best = 0;
            PlayerPrefs.DeleteKey(BestKey);
        }

        public void SaveBest()
        {
            if (Score > Best)
            {
                Best = Score;
                NewBest = true;
                PlayerPrefs.SetInt(BestKey, Best);
                PlayerPrefs.Save();
            }
        }

        public string Rank
        {
            get
            {
                if (Score >= 400) return "Dolmuş Efsanesi";
                if (Score >= 200) return "Usta Şoför";
                if (Score >= 80) return "Kalfa Şoför";
                return "Çırak Şoför";
            }
        }
    }
}
