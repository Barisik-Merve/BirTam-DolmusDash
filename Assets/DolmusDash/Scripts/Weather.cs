using System.Collections.Generic;
using UnityEngine;

namespace DolmusDash
{
    /// <summary>
    /// Yağmur: yağmur çizgileri, ıslak yol tonu. Yağmurda yol kaygan olur
    /// (dolmuş şerit değiştirirken daha geç tepki verir) ve su birikintileri çıkar.
    /// </summary>
    public class Weather : MonoBehaviour
    {
        GameManager gm;
        readonly List<Transform> drops = new List<Transform>();
        readonly List<SpriteRenderer> dropRenderers = new List<SpriteRenderer>();
        SpriteRenderer wet;
        float intensity;     // 0..1 (yumuşak geçiş)

        public bool Raining { get; private set; }

        public void Init(GameManager manager)
        {
            gm = manager;
            var L = gm.Layout;

            var wetGO = new GameObject("WetRoad");
            wetGO.transform.SetParent(transform, false);
            wetGO.transform.localScale = new Vector3(L.HalfW * 2f + 4f, L.HalfH * 2f + 4f, 1f);
            wet = wetGO.AddComponent<SpriteRenderer>();
            wet.sprite = SpriteFactory.Pixel;
            wet.sortingOrder = 19;
            wet.color = new Color(0.15f, 0.25f, 0.4f, 0f);

            for (int i = 0; i < 80; i++)
            {
                var go = new GameObject("Drop");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(Random.Range(-L.HalfW, L.HalfW), Random.Range(-L.HalfH, L.RoadTopY), 0f);
                go.transform.rotation = Quaternion.Euler(0f, 0f, 12f);
                go.transform.localScale = new Vector3(0.045f, Random.Range(0.5f, 0.9f), 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = SpriteFactory.Pixel;
                sr.sortingOrder = 24;
                sr.color = new Color(0.8f, 0.9f, 1f, 0f);
                drops.Add(go.transform);
                dropRenderers.Add(sr);
            }
        }

        public void SetRain(bool on)
        {
            Raining = on;
        }

        public void ResetInstant(bool on)
        {
            Raining = on;
            intensity = on ? 1f : 0f;
        }

        void Update()
        {
            if (gm == null) return;
            var L = gm.Layout;
            float dt = Time.deltaTime;
            intensity = Mathf.MoveTowards(intensity, Raining ? 1f : 0f, dt * 0.5f);

            wet.color = new Color(0.15f, 0.25f, 0.4f, 0.14f * intensity);
            if (intensity <= 0.001f)
            {
                if (dropRenderers[0].color.a > 0f)
                    foreach (var r in dropRenderers) r.color = new Color(0.8f, 0.9f, 1f, 0f);
                return;
            }

            float fall = 22f * (gm.State == GameState.Playing ? gm.Difficulty.WorldScale : 1f);
            for (int i = 0; i < drops.Count; i++)
            {
                var t = drops[i];
                var p = t.position;
                p.y -= fall * dt;
                p.x -= fall * 0.2f * dt;
                if (p.y < -L.HalfH - 1f)
                {
                    p.y = L.RoadTopY + Random.Range(0f, 2f);
                    p.x = Random.Range(-L.HalfW, L.HalfW + 2f);
                }
                t.position = p;
                dropRenderers[i].color = new Color(0.8f, 0.9f, 1f, 0.4f * intensity);
            }
        }
    }
}
