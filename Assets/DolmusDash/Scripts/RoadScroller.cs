using System.Collections.Generic;
using UnityEngine;

namespace DolmusDash
{
    /// <summary>
    /// Şehir ve yol: asfalt, şerit çizgileri, yaya geçitleri, rögar kapakları, kaldırım, ağaçlar,
    /// sokak lambaları ve iki yanda binalar (çatılar, klimalar, dükkân tenteleri).
    /// Dolmuş sabit durur, şehir aşağı kayar: hız hissi buradan gelir.
    /// Ayrıca gece karartması ve çay molası (ağır çekim) tonunu yönetir.
    /// </summary>
    public class RoadScroller : MonoBehaviour
    {
        class Scrolling
        {
            public readonly List<Transform> Items = new List<Transform>();
            public float Span;
        }

        class Building
        {
            public Transform T;
            public SpriteRenderer R;
            public float Half;   // yarı uzunluk (y)
            public int Variant;
        }

        GameManager gm;
        readonly Scrolling dashes = new Scrolling();
        readonly Scrolling joints = new Scrolling();
        readonly Scrolling trees = new Scrolling();
        readonly Scrolling lamps = new Scrolling();
        readonly Scrolling crossings = new Scrolling();
        readonly Scrolling manholes = new Scrolling();
        readonly List<Building>[] buildings = { new List<Building>(), new List<Building>() };
        readonly List<SpriteRenderer> lampGlows = new List<SpriteRenderer>();
        SpriteRenderer night, slowTint;
        float bottom, top;
        Color[] theme = Routes.EndlessBuildings;

        public void Init(GameManager manager)
        {
            gm = manager;
            var L = gm.Layout;
            top = L.HalfH + 1f;
            bottom = -L.HalfH - 2f;
            float h = top - bottom;
            float cy = (top + bottom) * 0.5f;
            float side = L.HalfW - L.RoadHalfWidth;

            // Kaldırım ve asfalt
            Quad("Sidewalk", new Vector3(0, cy, 0), new Vector2(L.HalfW * 2f + 2f, h), Palette.Sidewalk, -3);
            Quad("Asphalt", new Vector3(0, cy, 0), new Vector2(L.RoadHalfWidth * 2f, h), Palette.Road, -1);
            Quad("CurbL", new Vector3(-L.RoadHalfWidth, cy, 0), new Vector2(0.18f, h), Palette.Curb, 0);
            Quad("CurbR", new Vector3(L.RoadHalfWidth, cy, 0), new Vector2(0.18f, h), Palette.Curb, 0);
            Quad("EdgeL", new Vector3(-L.RoadHalfWidth + 0.25f, cy, 0), new Vector2(0.06f, h), new Color(1f, 1f, 1f, 0.35f), 0);
            Quad("EdgeR", new Vector3(L.RoadHalfWidth - 0.25f, cy, 0), new Vector2(0.06f, h), new Color(1f, 1f, 1f, 0.35f), 0);

            // Şerit çizgileri
            const float dashGap = 2.6f;
            int n = Mathf.CeilToInt(h / dashGap) + 1;
            dashes.Span = n * dashGap;
            foreach (float x in new[] { -L.LaneW * 0.5f, L.LaneW * 0.5f })
                for (int i = 0; i < n; i++)
                    dashes.Items.Add(Quad("Dash", new Vector3(x, bottom + i * dashGap, 0), new Vector2(0.14f, 1.2f), Palette.Yellow, 1).transform);

            // Yaya geçidi (zebra) + dur çizgisi
            crossings.Span = 34f;
            var cross = new GameObject("Crossing").transform;
            cross.SetParent(transform, false);
            cross.position = new Vector3(0f, top + 6f, 0f);
            int stripes = Mathf.FloorToInt(L.RoadHalfWidth * 2f / 0.7f);
            for (int i = 0; i < stripes; i++)
            {
                float x = -L.RoadHalfWidth + 0.45f + i * 0.7f;
                var s = Quad("Zebra", Vector3.zero, new Vector2(0.38f, 1.6f), new Color(0.95f, 0.95f, 0.92f, 0.85f), 1);
                s.transform.SetParent(cross, false);
                s.transform.localPosition = new Vector3(x, 0f, 0f);
            }
            var stop = Quad("StopLine", Vector3.zero, new Vector2(L.RoadHalfWidth * 2f - 0.4f, 0.12f), new Color(0.95f, 0.95f, 0.92f, 0.85f), 1);
            stop.transform.SetParent(cross, false);
            stop.transform.localPosition = new Vector3(0f, -1.3f, 0f);
            crossings.Items.Add(cross);

            // Rögar kapakları
            manholes.Span = 13f;
            for (int i = 0; i < 2; i++)
            {
                var m = MakeSprite("Manhole", SpriteFactory.Manhole, new Vector3(L.LaneX(i * 2) + Random.Range(-0.4f, 0.4f), bottom + i * 6.5f + 2f, 0f), 0.9f * L.Scale, 1);
                manholes.Items.Add(m.transform);
            }

            // Kaldırım taşı çizgileri
            const float jointGap = 1.6f;
            int jc = Mathf.CeilToInt(h / jointGap) + 1;
            joints.Span = jc * jointGap;
            foreach (float sgn in new[] { -1f, 1f })
                for (int i = 0; i < jc; i++)
                    joints.Items.Add(Quad("Joint", new Vector3(sgn * (L.RoadHalfWidth + side * 0.5f), bottom + i * jointGap, 0), new Vector2(side, 0.05f), Palette.Joint, -2).transform);

            // Binalar (iki yanda, değişken uzunlukta)
            float bInner = L.RoadHalfWidth + 0.62f;
            float bWidth = 1.7f;
            for (int sideIdx = 0; sideIdx < 2; sideIdx++)
            {
                float sgn = sideIdx == 0 ? -1f : 1f;
                float y = bottom;
                int v = sideIdx * 5;
                while (y < top + 4f)
                {
                    var b = new Building { Variant = v++ };
                    var go = new GameObject("Building");
                    go.transform.SetParent(transform, false);
                    b.T = go.transform;
                    b.R = go.AddComponent<SpriteRenderer>();
                    b.R.sortingOrder = 2;
                    b.R.flipX = sgn < 0f;
                    float len = Random.Range(2.4f, 4.2f);
                    b.Half = len * 0.5f;
                    b.T.localScale = new Vector3(bWidth / 1.8f, len / 3.2f, 1f);
                    b.T.position = new Vector3(sgn * (bInner + bWidth * 0.5f), y + b.Half, 0f);
                    buildings[sideIdx].Add(b);
                    y += len + 0.18f;
                }
            }
            ApplyTheme();

            // Ağaçlar (kaldırımın iç kısmında)
            const float treeGap = 3.1f;
            int tc = Mathf.CeilToInt(h / treeGap) + 1;
            trees.Span = tc * treeGap;
            for (int i = 0; i < tc; i++)
            {
                float sgn = (i % 2 == 0) ? -1f : 1f;
                float x = sgn * (L.RoadHalfWidth + 0.38f);
                var go = new GameObject("Tree");
                go.transform.SetParent(transform, false);
                go.transform.position = new Vector3(x, bottom + i * treeGap, 0);
                go.transform.localScale = new Vector3(0.62f, 0.62f, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = SpriteFactory.Circle;
                sr.color = Palette.Tree;
                sr.sortingOrder = 3;
                var inner = new GameObject("Leaves");
                inner.transform.SetParent(go.transform, false);
                inner.transform.localScale = new Vector3(0.62f, 0.62f, 1f);
                inner.transform.localPosition = new Vector3(-0.1f, 0.1f, 0f);
                var sr2 = inner.AddComponent<SpriteRenderer>();
                sr2.sprite = SpriteFactory.Circle;
                sr2.color = Palette.Hex("6AAE73");
                sr2.sortingOrder = 4;
                trees.Items.Add(go.transform);
            }

            // Sokak lambaları (gece yanar)
            const float lampGap = 4.6f;
            int lc = Mathf.CeilToInt(h / lampGap) + 1;
            lamps.Span = lc * lampGap;
            for (int i = 0; i < lc; i++)
            {
                float sgn = (i % 2 == 0) ? 1f : -1f;
                var lsr = MakeSprite("Lamp", SpriteFactory.Lamp, new Vector3(sgn * (L.RoadHalfWidth + 0.3f), bottom + i * lampGap + 1.6f, 0f), 1f, 3);
                var glowGO = new GameObject("Glow");
                glowGO.transform.SetParent(lsr.transform, false);
                glowGO.transform.localScale = new Vector3(3.2f, 3.2f, 1f);
                var gsr = glowGO.AddComponent<SpriteRenderer>();
                gsr.sprite = SpriteFactory.Glow;
                gsr.sortingOrder = 22;
                gsr.color = new Color(1f, 0.85f, 0.45f, 0f);
                lampGlows.Add(gsr);
                lamps.Items.Add(lsr.transform);
            }

            // Gece karartması ve çay molası tonu (dünyanın üstünde, arayüzün altında)
            night = Quad("Night", Vector3.zero, new Vector2(L.HalfW * 2f + 4f, L.HalfH * 2f + 4f), new Color(0.04f, 0.06f, 0.2f, 0f), 20);
            slowTint = Quad("SlowTint", Vector3.zero, new Vector2(L.HalfW * 2f + 4f, L.HalfH * 2f + 4f), new Color(0.3f, 0.75f, 0.8f, 0f), 21);
        }

        /// <summary>Hatta göre bina renkleri.</summary>
        public void SetTheme(Color[] colors)
        {
            theme = colors != null && colors.Length > 0 ? colors : Routes.EndlessBuildings;
            ApplyTheme();
        }

        void ApplyTheme()
        {
            for (int s = 0; s < 2; s++)
                foreach (var b in buildings[s])
                    b.R.sprite = SpriteFactory.Building(theme[b.Variant % theme.Length], b.Variant % 7);
        }

        public void Tick(float dt)
        {
            float dy = gm.Difficulty.Speed * dt;
            Scroll(dashes, dy);
            Scroll(joints, dy);
            Scroll(trees, dy);
            Scroll(lamps, dy);
            Scroll(crossings, dy);
            Scroll(manholes, dy);
            ScrollBuildings(dy);
        }

        void ScrollBuildings(float dy)
        {
            for (int s = 0; s < 2; s++)
            {
                var list = buildings[s];
                float highest = float.MinValue;
                foreach (var b in list) highest = Mathf.Max(highest, b.T.position.y + b.Half);
                foreach (var b in list)
                {
                    var p = b.T.position;
                    p.y -= dy;
                    if (p.y + b.Half < bottom)
                    {
                        p.y = highest - dy + 0.18f + b.Half;
                        highest = p.y + b.Half;
                        b.Variant += 2;
                        b.R.sprite = SpriteFactory.Building(theme[b.Variant % theme.Length], b.Variant % 7);
                    }
                    b.T.position = p;
                }
            }
        }

        void Update()
        {
            if (gm == null) return;
            float d = gm.Difficulty.Darkness;
            night.color = new Color(0.04f, 0.06f, 0.2f, d);
            foreach (var g in lampGlows) g.color = new Color(1f, 0.85f, 0.45f, Mathf.Clamp01(d * 1.3f));
            float slow = gm.State == GameState.Playing && gm.Difficulty.SlowTimer > 0f ? 0.13f : 0f;
            var c = slowTint.color;
            c.a = Mathf.MoveTowards(c.a, slow, Time.deltaTime * 0.6f);
            slowTint.color = c;
        }

        void Scroll(Scrolling s, float dy)
        {
            foreach (var t in s.Items)
            {
                var p = t.position;
                p.y -= dy;
                if (p.y < bottom) p.y += s.Span;
                t.position = p;
            }
        }

        SpriteRenderer Quad(string name, Vector3 pos, Vector2 size, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Pixel;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        SpriteRenderer MakeSprite(string name, Sprite sprite, Vector3 pos, float scale, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return sr;
        }
    }
}
