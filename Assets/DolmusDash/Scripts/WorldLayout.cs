using UnityEngine;

namespace DolmusDash
{
    /// <summary>
    /// Ekran ve dünya ölçüleri. Kamera ortografik, boyu 10 birim (ekran yüksekliği 20 birim).
    /// Ekranın üst kısmını para tepsisi (UI) kaplar, yol alt kısımda görünür.
    /// </summary>
    public class WorldLayout
    {
        public readonly float HalfH;
        public readonly float HalfW;
        public readonly float TrayFrac;
        public readonly float RoadTopY;     // Yolun görünen en üst noktası (tepsinin alt kenarı)
        public readonly float LaneW;        // Şerit genişliği
        public readonly float RoadHalfWidth;
        public readonly float PlayerY;
        public readonly float Scale;        // Dar ekranlarda araçları küçültmek için

        public WorldLayout(Camera cam, float trayFrac)
        {
            HalfH = cam.orthographicSize;
            HalfW = HalfH * cam.aspect;
            TrayFrac = trayFrac;
            RoadTopY = HalfH - 2f * HalfH * trayFrac;
            LaneW = Mathf.Min(2.4f, (HalfW * 2f) / 3.8f);
            Scale = LaneW / 2.6f;
            RoadHalfWidth = LaneW * 1.5f + 0.35f;
            PlayerY = -HalfH + 3f;
        }

        /// <summary>0 = sol, 1 = orta, 2 = sağ şerit</summary>
        public float LaneX(int lane)
        {
            return (lane - 1) * LaneW;
        }
    }
}
