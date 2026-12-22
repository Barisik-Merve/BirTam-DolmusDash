using UnityEngine;

namespace DolmusDash
{
    /// <summary>
    /// Oyunun tüm denge (balans) değerleri. Kodu değiştirmeden Inspector'dan ayarlanır.
    /// Oluşturmak için: Unity menüsü > Dolmuş Dash > 2) Ayar Dosyası Oluştur
    /// </summary>
    [CreateAssetMenu(fileName = "DolmusDashConfig", menuName = "Dolmuş Dash/Oyun Ayarları")]
    public class GameConfig : ScriptableObject
    {
        [Header("Hız (birim/saniye)")]
        public float startSpeed = 5f;
        public float maxSpeed = 11f;
        [Tooltip("Kaç saniyede en yüksek hıza ulaşılır")]
        public float secondsToMaxSpeed = 180f;

        [Header("Trafik")]
        [Tooltip("Başlangıçta iki araç satırı arasındaki süre")]
        public float carIntervalStart = 1.6f;
        public float carIntervalMin = 0.75f;
        [Tooltip("Araç görünmeden önce uyarı okunun süresi")]
        public float warningTime = 0.6f;
        [Range(0f, 1f)] public float potholeChance = 0.25f;
        [Range(0f, 1f)] public float laneChangeCarChance = 0.3f;
        [Range(0f, 1f)] public float secondCarChance = 0.35f;

        [Header("Fren")]
        [Tooltip("Fren yaparken oyun hızının çarpanı (0.4 = %40 hız)")]
        [Range(0.2f, 0.8f)] public float brakeSpeedFactor = 0.4f;
        [Tooltip("Dolu fren enerjisiyle kaç saniye fren yapılabilir")]
        public float brakeSeconds = 2.5f;
        [Tooltip("Boş fren enerjisinin dolma süresi (saniye)")]
        public float brakeRecharge = 5f;

        [Header("Hesap modu: yolcu para uzatınca yol sakinleşir")]
        public bool easeWhilePaying = true;
        [Range(0.5f, 1f)] public float payingSpeedFactor = 0.8f;
        [Tooltip("Araç satırları arası süre bu kadar uzar")]
        public float payingTrafficFactor = 1.7f;

        [Header("Yolcular")]
        public float passengerIntervalMin = 3.5f;
        public float passengerIntervalMax = 6f;
        [Tooltip("Yolcunun sabır süresi (başlangıç)")]
        public float patienceStart = 9f;
        [Tooltip("Yolcunun sabır süresi (ustalık aşaması)")]
        public float patienceMin = 6f;
        [Range(0f, 1f)] public float tipChance = 0.1f;

        [Header("Aşamalar (8 aşama)")]
        [Tooltip("2. aşamadan 8. aşamaya kadar her aşamanın başladığı saniye (7 değer)")]
        public float[] stageTimes = { 30f, 60f, 90f, 120f, 160f, 200f, 250f };
        [Tooltip("Gece yarısından sonra eklenen ekstra hız")]
        public float extraLateSpeed = 1.5f;

        [Header("Puan")]
        public float metersPerUnit = 5f;
        public int pointsPer100m = 1;
        public int correctPoints = 10;
        public int fastBonus = 5;
        public float fastSeconds = 3f;
        public int tipPoints = 15;
        public int streakForDouble = 5;
        [Tooltip("Kazadan sonra trafiğe karşı koruma süresi (saniye)")]
        public float hitProtection = 1.5f;
        public int startHearts = 3;

        [Header("Ücretler (oyun içi TL)")]
        public int fullFare = 30;
        public int studentFare = 20;

        public static GameConfig CreateDefault()
        {
            var c = CreateInstance<GameConfig>();
            c.name = "DolmusDashConfig (varsayılan)";
            return c;
        }
    }
}
