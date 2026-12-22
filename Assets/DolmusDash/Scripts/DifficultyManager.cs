using UnityEngine;

namespace DolmusDash
{
    /// <summary>
    /// Zorluk eğrisi: 8 aşama, bir günün saatleri gibi ilerler.
    ///  1 Isınma (sabah)        - yavaş, seyrek trafik, yalnızca "Bir tam!"
    ///  2 Alışma (öğle)         - öğrenci bileti, çukurlar, otobüs/kamyon, çay ve kalp
    ///  3 Baskı (ikindi)        - şerit değiştiren arabalar, ikili ödemeler
    ///  4 Akşam trafiği (akşam) - yan yana iki araç, yağmur ihtimali
    ///  5 Gece (gece)           - aynı anda iki yolcu, karanlık, farlar
    ///  6 Gece yarısı           - olaylar (çevirme, kaza, polis) daha sık
    ///  7 Şafak                 - büyük ödemeler (üç kişi), yağmur diner
    ///  8 Efsane (yeni gün)     - en yüksek hız, en yoğun trafik
    /// Çay toplandığında birkaç saniye ağır çekim olur.
    /// </summary>
    public class DifficultyManager
    {
        public const int StageCount = 8;
        public const float SlowDuration = 4f;
        const float SlowFactor = 0.5f;

        static readonly float[] DefaultStageTimes = { 30f, 60f, 90f, 120f, 160f, 200f, 250f };
        // Aşama başlangıçlarındaki karanlık (gündüz 0 → gece ~0.6 → şafak → gündüz)
        static readonly float[] DarknessAtStage = { 0f, 0f, 0.08f, 0.28f, 0.5f, 0.6f, 0.3f, 0f };

        static readonly string[] Names = { "Isınma", "Alışma", "Baskı", "Akşam Trafiği", "Gece", "Gece Yarısı", "Şafak", "Efsane" };
        static readonly string[] Times = { "Sabah", "Öğle", "İkindi", "Akşam", "Gece", "Gece yarısı", "Şafak", "Yeni gün" };
        static readonly string[] News =
        {
            "Kolay gelsin şoför!",
            "Öğrenciler, çukurlar ve otobüsler yolda!",
            "Şerit değiştiren arabalar ve ikili ödemeler!",
            "İşten çıkış saati: yan yana iki araç!",
            "Karanlık çöktü: aynı anda iki yolcu!",
            "Çevirme, kaza ve polis daha sık!",
            "Erkenciler geldi: üç kişilik ödemeler!",
            "Şehrin en hızlı dolmuşu sen misin?"
        };

        readonly GameConfig c;
        float baseSpeed;
        float[] times;

        public int Stage { get; private set; } = 1;
        /// <summary>Yolun ve trafiğin hızı: ağır çekim, fren ve hesap modu hepsi etkiler.</summary>
        public float Speed => baseSpeed * WorldScale;
        public float CarInterval { get; private set; }
        public float Patience { get; private set; }
        public float SlowTimer { get; private set; }
        /// <summary>Sadece ağır çekim (yolcu sabrını da yavaşlatır).</summary>
        public float TimeScale => SlowTimer > 0f ? SlowFactor : 1f;

        /// <summary>Dünyanın (yol, trafik) zaman çarpanı.</summary>
        public float WorldScale => TimeScale * brakeScale * payScale;

        // ---- Fren ----
        public bool BrakeInput { get; set; }
        public bool Braking { get; private set; }
        public float BrakeEnergy { get; private set; } = 1f;
        float brakeScale = 1f;

        // ---- Hesap modu ----
        public bool Paying { get; set; }
        float payScale = 1f;
        public bool CalmTraffic => Paying && c.easeWhilePaying;

        /// <summary>0 = gündüz, 1 = koyu gece.</summary>
        public float Darkness { get; private set; }

        // ---- Aşamalara göre açılan özellikler ----
        public bool Potholes => Stage >= 2;
        public bool Student => Stage >= 2;
        public bool PowerUps => Stage >= 2;
        public bool BigVehicles => Stage >= 2;
        public bool LaneChangers => Stage >= 3;
        public bool GroupFares => Stage >= 3;
        public bool SecondCars => Stage >= 4;
        public bool DoublePassengers => Stage >= 5;
        public bool BigFares => Stage >= 7;
        /// <summary>Özel olayların sıklık çarpanı (küçük = daha sık).</summary>
        public float EventRate => Stage >= 6 ? 0.65f : 1f;
        /// <summary>Yan yana araç ve şerit değiştirme ihtimali çarpanı.</summary>
        public float TrafficBoost => Stage >= 8 ? 1.6f : Stage >= 6 ? 1.25f : 1f;

        public DifficultyManager(GameConfig config)
        {
            c = config;
            Reset();
        }

        float StageTime(int i)
        {
            if (times == null)
                times = c.stageTimes != null && c.stageTimes.Length >= DefaultStageTimes.Length ? c.stageTimes : DefaultStageTimes;
            return times[i];
        }

        /// <summary>Bir aşamanın başladığı saniye (1. aşama = 0).</summary>
        public float StartOf(int stage)
        {
            return stage <= 1 ? 0f : StageTime(Mathf.Min(stage, StageCount) - 2);
        }

        public void Reset()
        {
            times = null;
            SlowTimer = 0f;
            BrakeEnergy = 1f;
            BrakeInput = false;
            Braking = false;
            brakeScale = 1f;
            Paying = false;
            payScale = 1f;
            Evaluate(0f);
        }

        public void StartSlowMotion()
        {
            SlowTimer = SlowDuration + Garage.SlowBonus;
        }

        public void Tick(float dt)
        {
            if (SlowTimer > 0f) SlowTimer = Mathf.Max(0f, SlowTimer - dt);

            // Fren: basılı tutuldukça enerji harcanır, yalnız bırakınca yavaşça dolar
            float before = BrakeEnergy;
            Braking = BrakeInput && BrakeEnergy > 0f;
            if (Braking) BrakeEnergy = Mathf.Max(0f, BrakeEnergy - dt / Mathf.Max(0.1f, c.brakeSeconds));
            else if (!BrakeInput) BrakeEnergy = Mathf.Min(1f, BrakeEnergy + dt / Mathf.Max(0.1f, c.brakeRecharge));
#if UNITY_EDITOR
            MeasureBrake(before, dt);
#endif
            brakeScale = Mathf.MoveTowards(brakeScale, Braking ? c.brakeSpeedFactor : 1f, dt * 4f);

            // Hesap modu: yolcu para uzatınca yol biraz yavaşlar
            payScale = Mathf.MoveTowards(payScale, CalmTraffic ? c.payingSpeedFactor : 1f, dt * 1.5f);
        }

#if UNITY_EDITOR
        // Ölçüm (yalnız editör): tam depodan boşalma ve boş depodan dolma süreleri Console'a yazılır.
        float useTimer = -1f, fillTimer = -1f;
        void MeasureBrake(float before, float dt)
        {
            if (Braking && before >= 1f) useTimer = 0f;                 // tam depoyla frene başlandı
            if (useTimer >= 0f)
            {
                if (Braking || BrakeEnergy <= 0f) useTimer += dt;
                if (!BrakeInput && BrakeEnergy > 0f) useTimer = -1f;      // arada bırakıldı: ölçüm iptal
                else if (BrakeEnergy <= 0f)
                {
                    Debug.Log("Dolmuş Dash ölçüm: tam fren enerjisi " + useTimer.ToString("0.00") + " sn'de bitti (ayar " + c.brakeSeconds + " sn).");
                    useTimer = -1f;
                }
            }
            if (!BrakeInput && before <= 0f && BrakeEnergy > 0f) fillTimer = dt; // boş depodan dolum başladı
            else if (fillTimer >= 0f)
            {
                if (BrakeInput) fillTimer = -1f;
                else
                {
                    fillTimer += dt;
                    if (BrakeEnergy >= 1f)
                    {
                        Debug.Log("Dolmuş Dash ölçüm: boş depo " + fillTimer.ToString("0.00") + " sn'de doldu (ayar " + c.brakeRecharge + " sn).");
                        fillTimer = -1f;
                    }
                }
            }
        }
#endif

        public void Evaluate(float t)
        {
            Stage = 1;
            for (int i = 0; i < StageCount - 1; i++)
                if (t >= StageTime(i)) Stage = i + 2;

            float k = Mathf.Clamp01(t / c.secondsToMaxSpeed);
            baseSpeed = Mathf.Lerp(c.startSpeed, c.maxSpeed, k);
            // Gece yarısından sonra hız biraz daha artar
            baseSpeed += Mathf.Clamp01((t - StartOf(6)) / 90f) * c.extraLateSpeed;

            CarInterval = Mathf.Lerp(c.carIntervalStart, c.carIntervalMin, k);
            if (Stage == 1) CarInterval *= 1.3f;

            // Sabır her aşamada biraz kısalır: 1. aşama patienceStart, 8. aşama patienceMin
            Patience = Mathf.Lerp(c.patienceStart, c.patienceMin, (Stage - 1) / (float)(StageCount - 1));

            // Karanlık: aşama başlangıçları arasında yumuşak geçiş
            int s = Stage - 1;
            float from = DarknessAtStage[s];
            float to = s + 1 < StageCount ? DarknessAtStage[s + 1] : from;
            float a = StartOf(Stage), b = Stage < StageCount ? StartOf(Stage + 1) : a + 1f;
            Darkness = Mathf.Lerp(from, to, Mathf.Clamp01((t - a) / Mathf.Max(1f, b - a)));
        }

        public string StageName => NameOf(Stage);
        public string TimeOfDay => TimeOf(Stage);

        public static string NameOf(int stage) => Names[Mathf.Clamp(stage, 1, StageCount) - 1];
        public static string TimeOf(int stage) => Times[Mathf.Clamp(stage, 1, StageCount) - 1];
        public static string NewsOf(int stage) => News[Mathf.Clamp(stage, 1, StageCount) - 1];
    }
}
