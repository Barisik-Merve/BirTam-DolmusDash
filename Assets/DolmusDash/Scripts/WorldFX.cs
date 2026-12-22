using System.Collections.Generic;
using UnityEngine;

namespace DolmusDash
{
    /// <summary>
    /// Basit parçacık sistemi: kıvılcım, duman, toz, su sıçraması, parıltı, egzoz ve hız çizgileri.
    /// Parçacıklar havuzda tutulur, yok edilmez.
    /// </summary>
    public class WorldFX : MonoBehaviour
    {
        class Particle
        {
            public SpriteRenderer R;
            public Vector3 Vel;
            public float Life, Age, Size0, Size1, Gravity, Spin;
            public Color Col;
            public bool Stretch;
        }

        GameManager gm;
        readonly List<Particle> live = new List<Particle>();
        readonly Stack<Particle> pool = new Stack<Particle>();
        float exhaustTimer, speedLineTimer;

        public void Init(GameManager manager)
        {
            gm = manager;
        }

        public void Clear()
        {
            foreach (var p in live)
            {
                p.R.gameObject.SetActive(false);
                pool.Push(p);
            }
            live.Clear();
        }

        Particle Spawn(Sprite sprite, Vector3 pos, Vector3 vel, float life, float size0, float size1, Color col, int order, float gravity = 0f, bool stretch = false)
        {
            Particle p;
            if (pool.Count > 0) p = pool.Pop();
            else
            {
                var go = new GameObject("FX");
                go.transform.SetParent(transform, false);
                p = new Particle { R = go.AddComponent<SpriteRenderer>() };
            }
            p.R.gameObject.SetActive(true);
            p.R.sprite = sprite;
            p.R.sortingOrder = order;
            p.R.transform.position = pos;
            p.R.transform.rotation = Quaternion.identity;
            p.Vel = vel;
            p.Life = life;
            p.Age = 0f;
            p.Size0 = size0;
            p.Size1 = size1;
            p.Col = col;
            p.Gravity = gravity;
            p.Stretch = stretch;
            p.Spin = Random.Range(-180f, 180f);
            live.Add(p);
            return p;
        }

        // ---------- Hazır efektler ----------

        public void Sparks(Vector3 pos, int count = 18)
        {
            for (int i = 0; i < count; i++)
            {
                Vector2 d = Random.insideUnitCircle.normalized * Random.Range(3f, 9f);
                Color c = Random.value < 0.5f ? Palette.Hex("FFD166") : Palette.Hex("FF8C42");
                Spawn(SpriteFactory.Glow, pos, d, Random.Range(0.25f, 0.5f), 0.5f, 0.1f, c, 30, -6f);
            }
            Smoke(pos, 8);
        }

        public void Smoke(Vector3 pos, int count = 6)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 v = new Vector3(Random.Range(-0.8f, 0.8f), Random.Range(0.2f, 1.2f), 0f);
                float g = Random.Range(0.45f, 0.65f);
                Spawn(SpriteFactory.Glow, pos + (Vector3)(Random.insideUnitCircle * 0.4f), v, Random.Range(0.8f, 1.4f), 0.8f, 2.4f, new Color(g, g, g, 0.7f), 29);
            }
        }

        public void Dust(Vector3 pos)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector3 v = new Vector3(Random.Range(-2.5f, 2.5f), Random.Range(-2f, 0.5f), 0f);
                Spawn(SpriteFactory.Glow, pos, v, Random.Range(0.4f, 0.7f), 0.5f, 1.4f, new Color(0.85f, 0.75f, 0.6f, 0.75f), 12);
            }
        }

        public void Splash(Vector3 pos)
        {
            for (int i = 0; i < 16; i++)
            {
                Vector3 v = new Vector3(Random.Range(-4f, 4f), Random.Range(1f, 5f), 0f);
                Spawn(SpriteFactory.Glow, pos, v, Random.Range(0.35f, 0.6f), 0.45f, 0.15f, new Color(0.65f, 0.82f, 1f, 0.9f), 12, -14f);
            }
        }

        public void Sparkle(Vector3 pos, Color c)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 d = Random.insideUnitCircle.normalized * Random.Range(2f, 4.5f);
                var p = Spawn(SpriteFactory.Star, pos, d, Random.Range(0.4f, 0.7f), 0.45f, 0.05f, c, 30);
                p.Spin = Random.Range(-400f, 400f);
            }
            Spawn(SpriteFactory.Ring, pos, Vector3.zero, 0.35f, 0.6f, 2.4f, new Color(c.r, c.g, c.b, 0.8f), 30);
        }

        public void SpeedLines(float strength)
        {
            var L = gm.Layout;
            int n = Mathf.CeilToInt(strength * 3f);
            for (int i = 0; i < n; i++)
            {
                float x = Random.Range(-L.RoadHalfWidth, L.RoadHalfWidth);
                var pos = new Vector3(x, L.RoadTopY - Random.Range(0f, 2f), 0f);
                var p = Spawn(SpriteFactory.Pixel, pos, new Vector3(0f, -gm.Difficulty.Speed * 3.2f, 0f), 0.45f, 1f, 1f, new Color(1f, 1f, 1f, 0.22f * strength), 22, 0f, true);
                p.R.transform.localScale = new Vector3(0.05f, 1.8f, 1f);
            }
        }

        // ---------- Güncelleme ----------

        void Update()
        {
            if (gm == null) return;
            float dt = Time.deltaTime;

            if (gm.State == GameState.Playing)
            {
                // Egzoz dumanı
                exhaustTimer -= dt;
                if (exhaustTimer <= 0f)
                {
                    exhaustTimer = 0.09f;
                    Vector3 back = gm.Player.Position + new Vector3(Random.Range(-0.4f, 0.4f), -1.5f * gm.Layout.Scale, 0f);
                    Spawn(SpriteFactory.Glow, back, new Vector3(Random.Range(-0.3f, 0.3f), -gm.Difficulty.Speed * 0.6f, 0f), 0.5f, 0.35f, 0.9f, new Color(0.7f, 0.7f, 0.7f, 0.35f), 6);
                }

                // Hız çizgileri: hız arttıkça yoğunlaşır
                float speedK = Mathf.Clamp01((gm.Difficulty.Speed - 6.5f) / 4f);
                if (speedK > 0f)
                {
                    speedLineTimer -= dt;
                    if (speedLineTimer <= 0f)
                    {
                        speedLineTimer = 0.08f;
                        SpeedLines(speedK);
                    }
                }
            }

            for (int i = live.Count - 1; i >= 0; i--)
            {
                var p = live[i];
                p.Age += dt;
                if (p.Age >= p.Life)
                {
                    p.R.gameObject.SetActive(false);
                    live.RemoveAt(i);
                    pool.Push(p);
                    continue;
                }
                float k = p.Age / p.Life;
                p.Vel.y += p.Gravity * dt;
                var t = p.R.transform;
                t.position += p.Vel * dt;
                if (!p.Stretch)
                {
                    float s = Mathf.Lerp(p.Size0, p.Size1, k);
                    t.localScale = new Vector3(s, s, 1f);
                    t.Rotate(0f, 0f, p.Spin * dt);
                }
                p.R.color = new Color(p.Col.r, p.Col.g, p.Col.b, p.Col.a * (1f - k));
            }
        }
    }
}
