using System.Collections.Generic;
using UnityEngine;

namespace DolmusDash
{
    public class Passenger
    {
        public PassengerKind Kind;
        public string Phrase;
        public int Fare;
        public int Paid;
        public int Change;
        public int Bonus;
        public float Patience;
        public float MaxPatience;

        public string KindLabel
        {
            get
            {
                switch (Kind)
                {
                    case PassengerKind.Ogrenci: return "ÖĞRENCİ";
                    case PassengerKind.Teyze: return "TEYZE · sabırlı";
                    case PassengerKind.Aceleci: return "ACELESİ VAR! · +10 bonus";
                    default: return "YOLCU";
                }
            }
        }
    }

    /// <summary>
    /// Para üstü sistemi: yolcu tipleri, sıra, ücret üretimi, sabır süresi ve doğru/yanlış kontrolü.
    /// </summary>
    public class FareSystem
    {
        static readonly int[] Notes = { 50, 100, 200 };

        readonly GameManager gm;
        readonly List<Passenger> queue = new List<Passenger>();
        readonly List<int> selected = new List<int>();

        public Passenger Active => queue.Count > 0 ? queue[0] : null;
        public int WaitingCount => Mathf.Max(0, queue.Count - 1);
        public int SelectedSum { get; private set; }
        public int SelectedCount => selected.Count;
        public IReadOnlyList<int> Selected => selected;

        public bool CanAcceptPassenger => queue.Count < (gm.Difficulty.DoublePassengers ? 2 : 1);

        // İlk kullanım: her seferin ilk ödemesinde gerçek tutarlardan örnek gösterilir.
        bool examplePending = true;
        public bool ShowExample => examplePending && Active != null;

        /// <summary>Para üstünü verilebilecek paralara böler (ör. 70 → "50+20").</summary>
        public static string Breakdown(int change)
        {
            int[] vals = { 50, 20, 10, 5, 1 };
            var parts = new List<string>();
            foreach (int v in vals)
                while (change >= v) { parts.Add(v.ToString()); change -= v; }
            return string.Join("+", parts);
        }

        public FareSystem(GameManager manager)
        {
            gm = manager;
        }

        public void Reset()
        {
            queue.Clear();
            ClearSelection();
            examplePending = true;
        }

        public void AddPassenger()
        {
            var c = gm.Config;
            var d = gm.Difficulty;

            var phrases = new List<string> { "Bir tam!" };
            var fares = new List<int> { c.fullFare };
            if (d.Student) { phrases.Add("Bir öğrenci!"); fares.Add(c.studentFare); }
            if (d.GroupFares)
            {
                phrases.Add("İki tam!"); fares.Add(c.fullFare * 2);
                phrases.Add("Bir tam, bir öğrenci!"); fares.Add(c.fullFare + c.studentFare);
                phrases.Add("İki öğrenci!"); fares.Add(c.studentFare * 2);
            }
            if (d.BigFares)
            {
                phrases.Add("Üç tam!"); fares.Add(c.fullFare * 3);
                phrases.Add("İki tam, bir öğrenci!"); fares.Add(c.fullFare * 2 + c.studentFare);
            }

            int i = Random.Range(0, phrases.Count);
            int fare = fares[i];

            // "Üstü kalsın!" diyen cömert yolcu
            if (d.Stage >= 2 && Random.value < c.tipChance)
            {
                int tip = gm.Score.AddTip(fare);
                gm.Feedback.Tip();
                gm.Feedback.FloatTray("“Üstü kalsın!” +" + tip, Palette.Green);
                return;
            }

            // Yolcu tipi
            PassengerKind kind;
            if (phrases[i].Contains("öğrenci")) kind = PassengerKind.Ogrenci;
            else
            {
                float r = Random.value;
                if (d.Stage >= 2 && r < 0.18f) kind = PassengerKind.Aceleci;
                else if (r < 0.42f) kind = PassengerKind.Teyze;
                else kind = PassengerKind.Normal;
            }

            var valid = new List<int>();
            foreach (int n in Notes)
                if (n > fare) valid.Add(n);
            if (valid.Count == 0) valid.Add(fare + 50);
            int paid = valid[Random.Range(0, Mathf.Min(2, valid.Count))];

            var p = new Passenger
            {
                Kind = kind,
                Phrase = phrases[i],
                Fare = fare,
                Paid = paid,
                Change = paid - fare,
                Bonus = kind == PassengerKind.Aceleci ? 10 : 0
            };
            queue.Add(p);
            if (queue.Count == 1) Activate(p);
            gm.Feedback.Pickup();
        }

        void Activate(Passenger p)
        {
            float k = p.Kind == PassengerKind.Teyze ? 1.4f : p.Kind == PassengerKind.Aceleci ? 0.65f : 1f;
            p.MaxPatience = gm.Difficulty.Patience * k * Garage.PatienceMultiplier;
            p.Patience = p.MaxPatience;
        }

        public void Tick(float dt)
        {
            var p = Active;
            if (p == null) return;

            p.Patience -= dt;
            if (p.Patience <= 0f)
            {
                gm.Feedback.Wrong();
                gm.Feedback.FloatTray("Sabrı tükendi, indi! -1 kalp", Palette.Coral);
                examplePending = false;
                Next();
                gm.Score.Wrong("Yolcular beklemekten bıktı!", "sabır bitti");
            }
        }

        public bool AddCoin(int value)
        {
            if (Active == null || gm.State != GameState.Playing) return false;
            if (SelectedSum + value > 500) return false;
            selected.Add(value);
            SelectedSum += value;
            gm.Feedback.Coin();
            return true;
        }

        public void Undo()
        {
            if (selected.Count == 0 || gm.State != GameState.Playing) return;
            int last = selected[selected.Count - 1];
            selected.RemoveAt(selected.Count - 1);
            SelectedSum -= last;
            gm.Feedback.Click();
        }

        public void Scatter()
        {
            if (selected.Count == 0) return;
            ClearSelection();
            gm.Feedback.FloatTray("Çukur! Paralar dağıldı", Palette.Amber);
        }

        public void Give()
        {
            var p = Active;
            if (p == null || gm.State != GameState.Playing) return;

            if (SelectedSum == p.Change)
            {
                bool fast = (p.MaxPatience - p.Patience) <= gm.Config.fastSeconds;
                int pts = gm.Score.Correct(fast, p.Fare, p.Bonus);
                if (fast) gm.ReportMission(MissionType.Fast, 1);
                if (p.Kind == PassengerKind.Ogrenci) gm.ReportMission(MissionType.Students, p.Phrase.Contains("İki öğrenci") ? 2 : 1);
                if (p.Kind == PassengerKind.Teyze) gm.ReportMission(MissionType.Aunties, 1);
                gm.Feedback.Correct();
                gm.Tray.CashBurst(Mathf.Clamp(p.Fare / 10, 3, 8));
                string msg = "Doğru! +" + pts;
                if (fast) msg += " (hızlı!)";
                gm.Feedback.FloatTray(msg, Palette.Green);
                examplePending = false;
                Next();
            }
            else
            {
                string msg = SelectedSum < p.Change ? "Eksik verdin!" : "Fazla verdin!";
                gm.Feedback.Wrong();
                gm.Feedback.FloatTray(msg + " Doğrusu " + p.Change + " TL  -1 kalp", Palette.Coral);
                examplePending = false;
                Next();
                gm.Score.Wrong("Yolcular şikâyet etti!", "yanlış para üstü");
            }
        }

        void Next()
        {
            if (queue.Count > 0) queue.RemoveAt(0);
            ClearSelection();
            if (Active != null) Activate(Active);
        }

        void ClearSelection()
        {
            selected.Clear();
            SelectedSum = 0;
        }
    }
}
