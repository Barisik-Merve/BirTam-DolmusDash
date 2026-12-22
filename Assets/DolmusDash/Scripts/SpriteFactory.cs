using System;
using UnityEngine;

namespace DolmusDash
{
    public enum PassengerKind { Normal, Ogrenci, Teyze, Aceleci }

    /// <summary>
    /// Oyundaki tüm görselleri kodla çizer. Böylece projeye hiç resim dosyası eklemek gerekmez.
    /// İstersen sonra kendi sprite'larınla değiştirebilirsin.
    /// </summary>
    public static class SpriteFactory
    {
        const float PPU = 100f;

        static Sprite pixel, circle, roundedUI, pothole, passenger, arrow, heart, bus, truck,
            simit, tea, heartPickup, headlight, star, swipe, lamp, glow, ring, noteWhite;
        static Sprite[] cars, coins = new Sprite[2], notes = new Sprite[3], portraits = new Sprite[4];

        public static Sprite Pixel => pixel != null ? pixel : (pixel = MakePixel());
        public static Sprite Circle => circle != null ? circle : (circle = MakeCircle());
        public static Sprite RoundedUI => roundedUI != null ? roundedUI : (roundedUI = MakeRoundedUI());
        public static Sprite Dolmus => DolmusSkin(Garage.Current);

        static readonly System.Collections.Generic.Dictionary<string, Sprite> skinCache = new System.Collections.Generic.Dictionary<string, Sprite>();
        public static Sprite DolmusSkin(SkinDef s)
        {
            if (!skinCache.TryGetValue(s.Id, out Sprite sp) || sp == null)
            {
                sp = MakeDolmus(s.Body, s.Roof, s.Stripe);
                skinCache[s.Id] = sp;
            }
            return sp;
        }
        public static Sprite Pothole => pothole != null ? pothole : (pothole = MakePothole());
        public static Sprite Passenger => passenger != null ? passenger : (passenger = MakePassenger());
        public static Sprite Arrow => arrow != null ? arrow : (arrow = MakeArrow());
        public static Sprite Heart => heart != null ? heart : (heart = MakeHeart());
        public static Sprite Bus => bus != null ? bus : (bus = MakeBus());
        public static Sprite Truck => truck != null ? truck : (truck = MakeTruck());
        public static Sprite Simit => simit != null ? simit : (simit = MakeSimit());
        public static Sprite Tea => tea != null ? tea : (tea = MakeTea());
        public static Sprite HeartPickup => heartPickup != null ? heartPickup : (heartPickup = MakeHeartPickup());
        public static Sprite Headlight => headlight != null ? headlight : (headlight = MakeHeadlight());
        public static Sprite Star => star != null ? star : (star = MakeStar());
        public static Sprite Swipe => swipe != null ? swipe : (swipe = MakeSwipe());
        public static Sprite Lamp => lamp != null ? lamp : (lamp = MakeLamp());
        public static Sprite Glow => glow != null ? glow : (glow = MakeGlow());
        public static Sprite Ring => ring != null ? ring : (ring = MakeRing());
        /// <summary>Beyaz banknot: Image.color ile istenen renge boyanır.</summary>
        public static Sprite NoteWhite => noteWhite != null ? noteWhite : (noteWhite = MakeNote(Color.white));

        static Sprite cones, wreck, police, dropZone, puddle, shelter, manhole, lockIcon, checkIcon, backIcon, siren;
        static readonly System.Collections.Generic.Dictionary<int, Sprite> buildingCache = new System.Collections.Generic.Dictionary<int, Sprite>();

        public static Sprite Cones => cones != null ? cones : (cones = MakeCones());
        public static Sprite Wreck => wreck != null ? wreck : (wreck = MakeWreck());
        public static Sprite Police => police != null ? police : (police = MakePolice());
        public static Sprite DropZone => dropZone != null ? dropZone : (dropZone = MakeDropZone());
        public static Sprite Puddle => puddle != null ? puddle : (puddle = MakePuddle());
        public static Sprite Shelter => shelter != null ? shelter : (shelter = MakeShelter());
        public static Sprite Manhole => manhole != null ? manhole : (manhole = MakeManhole());
        public static Sprite Lock => lockIcon != null ? lockIcon : (lockIcon = MakeLock());
        public static Sprite Check => checkIcon != null ? checkIcon : (checkIcon = MakeCheck());
        public static Sprite Back => backIcon != null ? backIcon : (backIcon = MakeBack());
        public static Sprite Siren => siren != null ? siren : (siren = MakeSiren());

        /// <summary>Üstten görünen bina çatısı. Yol tarafında dükkân tentesi olabilir.</summary>
        public static Sprite Building(Color c, int variant)
        {
            int key = variant * 1000003 + Mathf.RoundToInt(c.r * 255) * 65536 + Mathf.RoundToInt(c.g * 255) * 256 + Mathf.RoundToInt(c.b * 255);
            if (!buildingCache.TryGetValue(key, out Sprite sp) || sp == null)
            {
                sp = MakeBuilding(c, variant);
                buildingCache[key] = sp;
            }
            return sp;
        }

        /// <summary>0 = 1 TL, 1 = 5 TL madeni para</summary>
        public static Sprite Coin(int i)
        {
            if (coins[i] == null)
                coins[i] = i == 0
                    ? MakeCoin(Palette.Hex("D9B44A"), Palette.Hex("A9852A"))
                    : MakeCoin(Palette.Hex("E0C25A"), Palette.Hex("9A9A9A"));
            return coins[i];
        }

        /// <summary>0 = 10 TL, 1 = 20 TL, 2 = 50 TL banknot</summary>
        public static Sprite Note(int i)
        {
            if (notes[i] == null)
            {
                Color c = i == 0 ? Palette.Brown : i == 1 ? Palette.Blue : Palette.Green;
                notes[i] = MakeNote(c);
            }
            return notes[i];
        }

        public static Sprite Portrait(PassengerKind kind)
        {
            int i = (int)kind;
            if (portraits[i] == null) portraits[i] = MakePortrait(kind);
            return portraits[i];
        }

        public static Sprite RandomCar()
        {
            if (cars == null || cars[0] == null) // Play'e tekrar basınca eski resimler silinmiş olabilir
            {
                Color[] colors =
                {
                    Palette.Blue, Palette.Coral, Palette.Hex("E8E4DA"),
                    Palette.Green, Palette.Hex("7D8597"), Palette.Hex("6B4FA0")
                };
                cars = new Sprite[colors.Length];
                for (int i = 0; i < colors.Length; i++) cars[i] = MakeCar(colors[i]);
            }
            return cars[UnityEngine.Random.Range(0, cars.Length)];
        }

        // ---------- Temel ----------

        static Sprite MakePixel()
        {
            var t = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var px = new Color[16];
            for (int i = 0; i < px.Length; i++) px[i] = Color.white;
            t.SetPixels(px);
            t.filterMode = FilterMode.Point;
            t.Apply(false, true);
            return Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
        }

        static Sprite MakeCircle()
        {
            var p = new Painter(128, 128);
            p.Shape(Color.white, (x, y) => Circ(x, y, 64, 64, 62));
            return p.ToSprite(128f);
        }

        static Sprite MakeRing()
        {
            var p = new Painter(128, 128);
            p.Shape(Color.white, (x, y) => Mathf.Abs(Circ(x, y, 64, 64, 56)) - 6f);
            return p.ToSprite(128f);
        }

        static Sprite MakeGlow()
        {
            var p = new Painter(128, 128);
            p.Mask(Color.white, (x, y) => true, (x, y) =>
            {
                float d = Mathf.Sqrt((x - 64) * (x - 64) + (y - 64) * (y - 64)) / 64f;
                return Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d);
            });
            return p.ToSprite(128f);
        }

        static Sprite MakeRoundedUI()
        {
            var p = new Painter(64, 64);
            p.Shape(Color.white, (x, y) => RRect(x, y, 32, 32, 32, 32, 24));
            return p.ToSprite(100f, new Vector4(28, 28, 28, 28));
        }

        // ---------- Araçlar ----------

        static Sprite MakeDolmus(Color body, Color roof, Color stripe)
        {
            var p = new Painter(170, 300);
            Color dark = Palette.Asphalt;
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => RRect(x, y, 85, 146, 80, 146, 32));
            p.Shape(body, (x, y) => RRect(x, y, 85, 152, 78, 144, 30));
            p.Shape(roof, (x, y) => RRect(x, y, 85, 140, 60, 92, 22));
            p.Shape(stripe, (x, y) => RRect(x, y, 8, 150, 3, 120, 2));
            p.Shape(stripe, (x, y) => RRect(x, y, 162, 150, 3, 120, 2));
            p.Shape(dark, (x, y) => RRect(x, y, 85, 252, 58, 20, 10));
            p.Shape(dark, (x, y) => RRect(x, y, 85, 30, 52, 12, 8));
            p.Shape(dark, (x, y) => RRect(x, y, 15, 150, 5, 70, 4));
            p.Shape(dark, (x, y) => RRect(x, y, 155, 150, 5, 70, 4));
            p.Shape(Palette.Cream, (x, y) => RRect(x, y, 85, 160, 34, 14, 5));
            p.Shape(dark, (x, y) => RRect(x, y, 85, 160, 24, 3, 1.5f));
            p.Shape(Palette.Darken(roof, 0.8f), (x, y) => RRect(x, y, 85, 200, 46, 3, 1.5f)); // tavan çizgisi
            p.Shape(Palette.Darken(roof, 0.8f), (x, y) => RRect(x, y, 85, 110, 46, 3, 1.5f));
            Color lamp = Palette.Hex("FFF3C4");
            p.Shape(lamp, (x, y) => Circ(x, y, 30, 286, 7));
            p.Shape(lamp, (x, y) => Circ(x, y, 140, 286, 7));
            p.Shape(Palette.Coral, (x, y) => RRect(x, y, 30, 14, 10, 4, 2));
            p.Shape(Palette.Coral, (x, y) => RRect(x, y, 140, 14, 10, 4, 2));
            return p.ToSprite(PPU);
        }

        static Sprite MakeCar(Color body)
        {
            var p = new Painter(145, 250);
            Color glass = Palette.Hex("222838");
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => RRect(x, y, 72.5f, 121, 68, 121, 28));
            p.Shape(body, (x, y) => RRect(x, y, 72.5f, 127, 66, 121, 28));
            p.Shape(Palette.Darken(body, 0.85f), (x, y) => RRect(x, y, 72.5f, 118, 50, 56, 18));
            p.Shape(glass, (x, y) => RRect(x, y, 72.5f, 195, 50, 18, 9));
            p.Shape(glass, (x, y) => RRect(x, y, 72.5f, 46, 46, 12, 7));
            p.Shape(Palette.Coral, (x, y) => RRect(x, y, 28, 12, 10, 4, 2));
            p.Shape(Palette.Coral, (x, y) => RRect(x, y, 117, 12, 10, 4, 2));
            return p.ToSprite(PPU);
        }

        static Sprite MakeBus()
        {
            var p = new Painter(160, 440);
            Color body = Palette.Hex("3E7CB1");
            Color glass = Palette.Hex("222838");
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => RRect(x, y, 80, 214, 76, 214, 24));
            p.Shape(body, (x, y) => RRect(x, y, 80, 222, 74, 214, 22));
            p.Shape(Palette.Hex("E8E4DA"), (x, y) => RRect(x, y, 80, 215, 56, 186, 14)); // beyaz tavan
            p.Shape(Palette.Hex("B9C2CC"), (x, y) => RRect(x, y, 80, 300, 30, 22, 6));  // havalandırma
            p.Shape(Palette.Hex("B9C2CC"), (x, y) => RRect(x, y, 80, 140, 30, 22, 6));
            p.Shape(glass, (x, y) => RRect(x, y, 80, 418, 62, 14, 7));
            for (int i = 0; i < 6; i++)
            {
                float cy = 70 + i * 55;
                p.Shape(glass, (x, y) => RRect(x, y, 12, cy, 4, 20, 3));
                p.Shape(glass, (x, y) => RRect(x, y, 148, cy, 4, 20, 3));
            }
            p.Shape(Palette.Coral, (x, y) => RRect(x, y, 26, 12, 12, 4, 2));
            p.Shape(Palette.Coral, (x, y) => RRect(x, y, 134, 12, 12, 4, 2));
            return p.ToSprite(PPU);
        }

        static Sprite MakeTruck()
        {
            var p = new Painter(150, 340);
            Color cab = Palette.Coral;
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => RRect(x, y, 75, 164, 71, 164, 16));
            p.Shape(Palette.Hex("9AA0A8"), (x, y) => RRect(x, y, 75, 130, 70, 124, 8));  // kasa
            p.Shape(Palette.Hex("B6BBC2"), (x, y) => RRect(x, y, 75, 130, 60, 114, 4));
            for (int i = 0; i < 5; i++)
            {
                float cy = 40 + i * 45;
                p.Shape(Palette.Hex("9AA0A8"), (x, y) => RRect(x, y, 75, cy, 58, 2, 1));
            }
            p.Shape(cab, (x, y) => RRect(x, y, 75, 296, 66, 40, 16));                 // kabin
            p.Shape(Palette.Hex("222838"), (x, y) => RRect(x, y, 75, 318, 52, 12, 6));
            return p.ToSprite(PPU);
        }

        static Sprite MakePothole()
        {
            var p = new Painter(140, 80);
            p.Shape(Palette.Hex("4E5466"), (x, y) => Ellipse(x, y, 70, 40, 68, 38));
            p.Shape(Palette.Hex("262B3A"), (x, y) => Ellipse(x, y, 70, 40, 58, 30));
            p.Shape(Palette.Hex("14171F"), (x, y) => Ellipse(x, y, 64, 36, 40, 18));
            return p.ToSprite(PPU);
        }

        static Sprite MakePassenger()
        {
            var p = new Painter(100, 150);
            Color skin = Palette.Hex("E0B48A");
            Color shirt = Palette.Teal;
            Color dark = Palette.Asphalt;
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => Ellipse(x, y, 50, 12, 30, 10));
            p.Shape(dark, (x, y) => RRect(x, y, 42, 30, 6, 22, 4));
            p.Shape(dark, (x, y) => RRect(x, y, 58, 30, 6, 22, 4));
            p.Shape(shirt, (x, y) => RRect(x, y, 50, 70, 22, 34, 14));
            p.Shape(shirt, (x, y) => RRect(x, y, 80, 100, 6, 30, 6));
            p.Shape(skin, (x, y) => Circ(x, y, 80, 134, 8));
            p.Shape(skin, (x, y) => Circ(x, y, 50, 118, 18));
            p.Shape(Palette.Hex("3B2A20"), (x, y) => Mathf.Max(Circ(x, y, 50, 122, 18), 124 - y));
            return p.ToSprite(PPU);
        }

        static Sprite MakeArrow()
        {
            var p = new Painter(90, 90);
            p.Shape(Palette.Coral, (x, y) => Circ(x, y, 45, 45, 43));
            p.Mask(Palette.Cream, (x, y) => InTriangle(x, y, 22, 60, 68, 60, 45, 24));
            return p.ToSprite(PPU);
        }

        static Sprite MakeHeadlight()
        {
            var p = new Painter(200, 300);
            p.Mask(Palette.Hex("FFF1B8"), (x, y) => InTriangle(x, y, 100, 0, 0, 300, 200, 300), (x, y) =>
            {
                float k = y / 300f;
                return Mathf.Clamp01(1f - k) * 0.55f;
            });
            return p.ToSprite(PPU);
        }

        static Sprite MakeLamp()
        {
            var p = new Painter(60, 60);
            p.Shape(Palette.Hex("5A6072"), (x, y) => Circ(x, y, 30, 30, 14));
            p.Shape(Palette.Hex("FFE9A3"), (x, y) => Circ(x, y, 30, 30, 8));
            return p.ToSprite(PPU);
        }


        // ---------- Şehir ve olaylar ----------

        static Sprite MakeBuilding(Color c, int variant)
        {
            // 180 x 320 px = 1.8 x 3.2 birim. Sol kenar yola bakar.
            var p = new Painter(180, 320);
            var rnd = new System.Random(variant * 97 + 13);
            Color wall = Palette.Darken(c, 0.78f);
            p.Shape(new Color(0, 0, 0, 0.22f), (x, y) => RRect(x, y, 96, 156, 82, 152, 6));
            p.Shape(wall, (x, y) => RRect(x, y, 92, 160, 84, 156, 6));
            p.Shape(c, (x, y) => RRect(x, y, 92, 160, 76, 148, 4));        // çatı
            // çatı detayları
            int kind = variant % 4;
            if (kind == 0 || kind == 2)
            {
                p.Shape(Palette.Hex("8C949E"), (x, y) => RRect(x, y, 120, 240, 22, 16, 3));   // klima
                p.Shape(Palette.Hex("6C737C"), (x, y) => Circ(x, y, 120, 240, 9));
            }
            if (kind == 1 || kind == 2)
            {
                p.Shape(Palette.Hex("4A6FA5"), (x, y) => RRect(x, y, 112, 110, 34, 26, 3));   // güneş paneli
                p.Shape(Palette.Hex("6B8FC2"), (x, y) => Mathf.Abs(RRect(x, y, 112, 110, 34, 26, 3)) - 1.5f);
                p.Shape(Palette.Hex("6B8FC2"), (x, y) => RRect(x, y, 112, 110, 1.2f, 26, 0));
            }
            if (kind == 3 || kind == 0)
            {
                p.Shape(Palette.Hex("D9DDE2"), (x, y) => Circ(x, y, 140, 70, 18));            // su deposu
                p.Shape(Palette.Hex("B9BEC4"), (x, y) => Circ(x, y, 140, 70, 10));
            }
            if (kind == 1 || kind == 3)
            {
                p.Shape(Palette.Hex("EDEDED"), (x, y) => Circ(x, y, 70, 260, 12));            // çanak anten
                p.Shape(Palette.Hex("BDBDBD"), (x, y) => Circ(x, y, 70, 260, 4));
            }
            // baca
            float cy = 40 + rnd.Next(200);
            p.Shape(Palette.Hex("8A5A44"), (x, y) => RRect(x, y, 60, cy, 9, 9, 2));
            // yol tarafında dükkân tentesi (çizgili)
            if (variant % 3 != 1)
            {
                Color a1 = variant % 2 == 0 ? Palette.Coral : Palette.Green;
                for (int i = 0; i < 8; i++)
                {
                    float sy = 70 + i * 24;
                    Color col = i % 2 == 0 ? a1 : Palette.Cream;
                    p.Shape(col, (x, y) => RRect(x, y, 14, sy, 10, 12, 1));
                }
            }
            return p.ToSprite(PPU);
        }

        static Sprite MakeCones()
        {
            var p = new Painter(220, 90);
            p.Shape(Palette.Hex("F2F2F2"), (x, y) => RRect(x, y, 110, 44, 104, 7, 3));     // bariyer
            for (int i = 0; i < 6; i++)
            {
                float sx = 14 + i * 38;
                p.Shape(Palette.Coral, (x, y) => RRect(x, y, sx + 10, 44, 9, 7, 1));
            }
            foreach (float cx in new[] { 28f, 110f, 192f })
            {
                p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => Circ(x, y, cx + 3, 40, 22));
                p.Shape(Palette.Hex("F28C28"), (x, y) => Circ(x, y, cx, 44, 21));
                p.Shape(Palette.Cream, (x, y) => Mathf.Abs(Circ(x, y, cx, 44, 13)) - 3f);
                p.Shape(Palette.Hex("F28C28"), (x, y) => Circ(x, y, cx, 44, 6));
            }
            return p.ToSprite(PPU);
        }

        static Sprite MakeWreck()
        {
            var p = new Painter(150, 250);
            Color body = Palette.Hex("8E949C");
            p.Shape(new Color(0, 0, 0, 0.3f), (x, y) => RRect(x, y, 76, 121, 68, 121, 28));
            p.Shape(body, (x, y) => RRect(x, y, 74, 127, 66, 121, 28));
            p.Shape(Palette.Darken(body, 0.8f), (x, y) => RRect(x, y, 74, 118, 50, 56, 18));
            p.Shape(Palette.Hex("2A2F3A"), (x, y) => RRect(x, y, 74, 46, 46, 12, 7));
            // ezik ön ve kırık cam
            p.Shape(Palette.Hex("5E636B"), (x, y) => Mathf.Max(RRect(x, y, 74, 225, 66, 22, 10), 200 - y - (x - 74) * 0.4f));
            p.Shape(Palette.Hex("A9C7DB"), (x, y) => RRect(x, y, 70, 192, 44, 14, 6));
            p.Shape(Palette.Hex("2A2F3A"), (x, y) => RRect(x, y, 60, 192, 18, 1.5f, 0.5f));
            p.Shape(Palette.Hex("2A2F3A"), (x, y) => RRect(x, y, 84, 196, 14, 1.5f, 0.5f));
            // uyarı üçgeni
            p.Mask(Palette.Coral, (x, y) => InTriangle(x, y, 120, 40, 100, 6, 140, 6));
            p.Mask(Palette.Cream, (x, y) => InTriangle(x, y, 120, 30, 108, 11, 132, 11));
            return p.ToSprite(PPU);
        }

        static Sprite MakePolice()
        {
            var p = new Painter(145, 250);
            Color glass = Palette.Hex("222838");
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => RRect(x, y, 72.5f, 121, 68, 121, 28));
            p.Shape(Palette.Hex("F4F6F8"), (x, y) => RRect(x, y, 72.5f, 127, 66, 121, 28));
            p.Shape(Palette.Hex("2E5DA8"), (x, y) => RRect(x, y, 72.5f, 80, 66, 18, 4));    // mavi şerit
            p.Shape(Palette.Hex("E9ECEF"), (x, y) => RRect(x, y, 72.5f, 118, 50, 56, 18));
            p.Shape(glass, (x, y) => RRect(x, y, 72.5f, 195, 50, 18, 9));
            p.Shape(glass, (x, y) => RRect(x, y, 72.5f, 46, 46, 12, 7));
            p.Shape(Palette.Hex("1B1F2B"), (x, y) => RRect(x, y, 72.5f, 130, 40, 9, 4));    // tepe lambası gövdesi
            return p.ToSprite(PPU);
        }

        static Sprite MakeSiren()
        {
            var p = new Painter(40, 40);
            p.Shape(Color.white, (x, y) => Circ(x, y, 20, 20, 18));
            return p.ToSprite(PPU);
        }

        static Sprite MakeDropZone()
        {
            var p = new Painter(200, 200);
            p.Shape(new Color(0.12f, 0.7f, 0.42f, 0.35f), (x, y) => RRect(x, y, 100, 100, 96, 96, 18));
            p.Shape(new Color(0.85f, 1f, 0.9f, 0.95f), (x, y) => Mathf.Abs(RRect(x, y, 100, 100, 92, 92, 16)) - 3f);
            // durak tabelası: yeşil daire içinde "D" benzeri işaret
            p.Shape(Palette.Green, (x, y) => Circ(x, y, 100, 104, 46));
            p.Shape(Palette.Cream, (x, y) => Mathf.Abs(Circ(x, y, 100, 104, 46)) - 4f);
            p.Shape(Palette.Cream, (x, y) => RRect(x, y, 86, 104, 7, 26, 2));
            p.Shape(Palette.Cream, (x, y) => Mathf.Max(Mathf.Abs(Circ(x, y, 92, 104, 26)) - 7f, 92 - x));
            return p.ToSprite(PPU);
        }

        static Sprite MakePuddle()
        {
            var p = new Painter(150, 90);
            p.Shape(new Color(0.45f, 0.62f, 0.85f, 0.55f), (x, y) => Mathf.Min(Ellipse(x, y, 70, 45, 62, 30), Ellipse(x, y, 104, 52, 36, 22)));
            p.Shape(new Color(0.8f, 0.9f, 1f, 0.5f), (x, y) => Ellipse(x, y, 58, 54, 22, 6));
            return p.ToSprite(PPU);
        }

        static Sprite MakeShelter()
        {
            // Üstten görünen otobüs/dolmuş durağı: çatı + tabela
            var p = new Painter(110, 220);
            p.Shape(new Color(0, 0, 0, 0.22f), (x, y) => RRect(x, y, 60, 106, 46, 100, 8));
            p.Shape(Palette.Hex("9FB7C9"), (x, y) => RRect(x, y, 56, 112, 46, 100, 8));
            p.Shape(Palette.Hex("C9DAE6"), (x, y) => RRect(x, y, 56, 112, 38, 92, 6));
            p.Shape(Palette.Green, (x, y) => Circ(x, y, 18, 200, 16));
            p.Shape(Palette.Cream, (x, y) => RRect(x, y, 18, 200, 3, 10, 1));
            return p.ToSprite(PPU);
        }

        static Sprite MakeManhole()
        {
            var p = new Painter(60, 60);
            p.Shape(Palette.Hex("4A4F5E"), (x, y) => Circ(x, y, 30, 30, 26));
            p.Shape(Palette.Hex("5C6273"), (x, y) => Mathf.Abs(Circ(x, y, 30, 30, 18)) - 2f);
            p.Shape(Palette.Hex("5C6273"), (x, y) => RRect(x, y, 30, 30, 16, 1.5f, 0.5f));
            return p.ToSprite(PPU);
        }

        static Sprite MakeLock()
        {
            var p = new Painter(80, 100);
            p.Shape(Color.white, (x, y) => Mathf.Max(Mathf.Abs(Circ(x, y, 40, 64, 20)) - 6f, 60 - y));
            p.Shape(Color.white, (x, y) => RRect(x, y, 40, 36, 32, 28, 6));
            p.Shape(new Color(0, 0, 0, 0.5f), (x, y) => Circ(x, y, 40, 40, 6));
            return p.ToSprite(PPU);
        }

        static Sprite MakeCheck()
        {
            var p = new Painter(80, 80);
            p.Shape(Color.white, (x, y) => Mathf.Min(
                Segment(x, y, 14, 42, 32, 22) - 7f,
                Segment(x, y, 32, 22, 66, 60) - 7f));
            return p.ToSprite(PPU);
        }

        static Sprite MakeBack()
        {
            var p = new Painter(80, 80);
            p.Shape(Color.white, (x, y) => Mathf.Min(
                Segment(x, y, 26, 40, 50, 64) - 6f,
                Segment(x, y, 26, 40, 50, 16) - 6f));
            return p.ToSprite(PPU);
        }

        static float Segment(float px, float py, float ax, float ay, float bx, float by)
        {
            float pax = px - ax, pay = py - ay, bax = bx - ax, bay = by - ay;
            float h = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
            float dx = pax - bax * h, dy = pay - bay * h;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        // ---------- Toplanabilirler ----------

        static Sprite MakeSimit()
        {
            var p = new Painter(110, 110);
            p.Shape(new Color(0, 0, 0, 0.2f), (x, y) => Mathf.Abs(Circ(x, y, 56, 52, 34)) - 18);
            p.Shape(Palette.Hex("C47A3A"), (x, y) => Mathf.Abs(Circ(x, y, 55, 56, 34)) - 17);
            p.Shape(Palette.Hex("A9622B"), (x, y) => Mathf.Abs(Circ(x, y, 55, 56, 34)) - 8);
            var rnd = new System.Random(7);
            for (int i = 0; i < 26; i++)
            {
                float a = (float)(rnd.NextDouble() * Math.PI * 2);
                float r = 34 + (float)(rnd.NextDouble() * 24 - 12);
                float cx = 55 + Mathf.Cos(a) * r, cy = 56 + Mathf.Sin(a) * r;
                p.Shape(Palette.Hex("F4E3B5"), (x, y) => Ellipse(x, y, cx, cy, 3.2f, 2f));
            }
            return p.ToSprite(PPU);
        }

        static Sprite MakeTea()
        {
            var p = new Painter(110, 130);
            p.Shape(new Color(1, 1, 1, 0.95f), (x, y) => Ellipse(x, y, 55, 18, 50, 14));      // tabak
            p.Shape(Palette.Hex("D6CFC0"), (x, y) => Ellipse(x, y, 55, 20, 32, 8));
            // ince belli çay bardağı
            p.Shape(new Color(1, 1, 1, 0.55f), (x, y) =>
            {
                float w = 22f + 9f * Mathf.Abs((y - 72f) / 42f);
                return Mathf.Max(Mathf.Abs(x - 55f) - w, Mathf.Abs(y - 72f) - 46f);
            });
            p.Shape(Palette.Hex("B23A14"), (x, y) =>
            {
                float w = 18f + 8f * Mathf.Abs((y - 66f) / 40f);
                return Mathf.Max(Mathf.Abs(x - 55f) - w, Mathf.Abs(y - 66f) - 36f);
            });
            p.Shape(new Color(1, 1, 1, 0.35f), (x, y) => RRect(x, y, 44, 75, 3, 22, 3));
            return p.ToSprite(PPU);
        }

        static Sprite MakeHeartPickup()
        {
            var p = new Painter(110, 110);
            p.Shape(new Color(1f, 0.55f, 0.55f, 0.35f), (x, y) => Circ(x, y, 55, 55, 52));
            p.Shape(Palette.Cream, (x, y) => Circ(x, y, 55, 55, 40));
            p.Mask(Palette.Coral, (x, y) => HeartTest(x, y, 55, 52, 24));
            return p.ToSprite(PPU);
        }

        // ---------- Arayüz ----------

        static Sprite MakeHeart()
        {
            var p = new Painter(64, 64);
            p.Mask(Color.white, (x, y) => HeartTest(x, y, 32, 30, 26));
            return p.ToSprite(64f);
        }

        static Sprite MakeCoin(Color face, Color rim)
        {
            var p = new Painter(140, 140);
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => Circ(x, y, 72, 66, 64));
            p.Shape(rim, (x, y) => Circ(x, y, 70, 72, 64));
            p.Shape(face, (x, y) => Circ(x, y, 70, 72, 52));
            p.Shape(Palette.Darken(face, 0.88f), (x, y) => Mathf.Abs(Circ(x, y, 70, 72, 44)) - 2f);
            p.Shape(new Color(1, 1, 1, 0.3f), (x, y) => Ellipse(x, y, 50, 98, 18, 9));
            return p.ToSprite(PPU);
        }

        static Sprite MakeNote(Color c)
        {
            var p = new Painter(220, 130);
            p.Shape(new Color(0, 0, 0, 0.25f), (x, y) => RRect(x, y, 112, 60, 104, 58, 14));
            p.Shape(c, (x, y) => RRect(x, y, 110, 66, 104, 58, 14));
            p.Shape(Palette.Darken(c, 0.8f), (x, y) => Mathf.Abs(RRect(x, y, 110, 66, 92, 46, 10)) - 2f);
            p.Shape(new Color(1, 1, 1, 0.18f), (x, y) => Circ(x, y, 52, 66, 28));
            p.Shape(new Color(1, 1, 1, 0.18f), (x, y) => Circ(x, y, 168, 66, 28));
            return p.ToSprite(PPU);
        }

        static Sprite MakePortrait(PassengerKind kind)
        {
            var p = new Painter(160, 160);
            Color bg, shirt, hair;
            switch (kind)
            {
                case PassengerKind.Ogrenci: bg = Palette.Hex("D6E6F5"); shirt = Palette.Blue; hair = Palette.Hex("2B1E16"); break;
                case PassengerKind.Teyze: bg = Palette.Hex("EADCF2"); shirt = Palette.Hex("6B4FA0"); hair = Palette.Hex("8E5BB5"); break;
                case PassengerKind.Aceleci: bg = Palette.Hex("F6D9D2"); shirt = Palette.Coral; hair = Palette.Hex("1E1E1E"); break;
                default: bg = Palette.Hex("D5EDE8"); shirt = Palette.Teal; hair = Palette.Hex("3B2A20"); break;
            }
            Color skin = Palette.Hex("E7BC93");
            Color dark = Palette.Asphalt;

            p.Shape(bg, (x, y) => Circ(x, y, 80, 80, 78));
            // gövde
            p.Shape(shirt, (x, y) => Mathf.Max(Ellipse(x, y, 80, 18, 56, 44), Circ(x, y, 80, 80, 78)));
            p.Shape(skin, (x, y) => RRect(x, y, 80, 58, 12, 12, 6)); // boyun

            if (kind == PassengerKind.Teyze)
            {
                p.Shape(hair, (x, y) => Circ(x, y, 80, 92, 40)); // başörtüsü
                p.Shape(hair, (x, y) => Ellipse(x, y, 80, 56, 30, 16));
            }
            p.Shape(skin, (x, y) => Ellipse(x, y, 80, 92, 28, 32)); // yüz

            if (kind == PassengerKind.Normal || kind == PassengerKind.Aceleci)
                p.Shape(hair, (x, y) => Mathf.Max(Ellipse(x, y, 80, 104, 30, 26), 110 - y));
            if (kind == PassengerKind.Ogrenci)
            {
                p.Shape(hair, (x, y) => Mathf.Max(Ellipse(x, y, 80, 104, 30, 26), 112 - y));
                p.Shape(Palette.Coral, (x, y) => Mathf.Max(Ellipse(x, y, 80, 118, 32, 16), 114 - y)); // şapka
                p.Shape(Palette.Coral, (x, y) => RRect(x, y, 100, 114, 22, 4, 3));
            }

            // gözler ve ağız
            p.Shape(dark, (x, y) => Circ(x, y, 69, 94, 3.5f));
            p.Shape(dark, (x, y) => Circ(x, y, 91, 94, 3.5f));
            if (kind == PassengerKind.Aceleci)
            {
                p.Shape(dark, (x, y) => RRect(x, y, 80, 76, 7, 2.5f, 2)); // gergin ağız
                p.Shape(dark, (x, y) => RRect(x, y, 69, 102, 6, 1.5f, 1));
                p.Shape(dark, (x, y) => RRect(x, y, 91, 102, 6, 1.5f, 1));
                p.Shape(Palette.Hex("7EC8F2"), (x, y) => Ellipse(x, y, 112, 104, 5, 8)); // ter damlası
            }
            else
            {
                p.Shape(dark, (x, y) => Mathf.Max(Mathf.Abs(Circ(x, y, 80, 86, 10)) - 1.8f, y - 80));
            }
            if (kind == PassengerKind.Teyze)
            {
                p.Shape(dark, (x, y) => Mathf.Abs(Circ(x, y, 69, 94, 8)) - 1.5f); // gözlük
                p.Shape(dark, (x, y) => Mathf.Abs(Circ(x, y, 91, 94, 8)) - 1.5f);
            }
            return p.ToSprite(PPU);
        }

        static Sprite MakeStar()
        {
            var p = new Painter(96, 96);
            var pts = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float a = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float r = (i % 2 == 0) ? 44f : 19f;
                pts[i] = new Vector2(48 + Mathf.Cos(a) * r, 46 + Mathf.Sin(a) * r);
            }
            p.Mask(Color.white, (x, y) => InPolygon(x, y, pts));
            return p.ToSprite(PPU);
        }

        static Sprite MakeSwipe()
        {
            var p = new Painter(160, 90);
            p.Shape(Color.white, (x, y) => RRect(x, y, 80, 45, 46, 6, 6));
            p.Mask(Color.white, (x, y) => InTriangle(x, y, 8, 45, 40, 72, 40, 18));
            p.Mask(Color.white, (x, y) => InTriangle(x, y, 152, 45, 120, 72, 120, 18));
            return p.ToSprite(PPU);
        }

        // ---------- Şekil fonksiyonları ----------

        static float RRect(float px, float py, float cx, float cy, float hw, float hh, float r)
        {
            float qx = Mathf.Abs(px - cx) - hw + r;
            float qy = Mathf.Abs(py - cy) - hh + r;
            float ox = Mathf.Max(qx, 0f);
            float oy = Mathf.Max(qy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        static float Circ(float px, float py, float cx, float cy, float r)
        {
            float dx = px - cx, dy = py - cy;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }

        static float Ellipse(float px, float py, float cx, float cy, float rx, float ry)
        {
            float dx = (px - cx) / rx, dy = (py - cy) / ry;
            return (Mathf.Sqrt(dx * dx + dy * dy) - 1f) * Mathf.Min(rx, ry);
        }

        static bool HeartTest(float x, float y, float cx, float cy, float s)
        {
            float u = (x - cx) / s;
            float v = (y - cy) / s;
            float a = u * u + v * v - 1f;
            return a * a * a - u * u * v * v * v <= 0f;
        }

        static bool InTriangle(float px, float py, float ax, float ay, float bx, float by, float cx, float cy)
        {
            float d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
            float d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
            float d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0;
            bool pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        static bool InPolygon(float x, float y, Vector2[] pts)
        {
            bool inside = false;
            for (int i = 0, j = pts.Length - 1; i < pts.Length; j = i++)
            {
                if ((pts[i].y > y) != (pts[j].y > y) &&
                    x < (pts[j].x - pts[i].x) * (y - pts[i].y) / (pts[j].y - pts[i].y) + pts[i].x)
                    inside = !inside;
            }
            return inside;
        }

        /// <summary>Basit piksel tuvali.</summary>
        class Painter
        {
            readonly int w, h;
            readonly Color[] px;

            public Painter(int width, int height)
            {
                w = width;
                h = height;
                px = new Color[w * h];
                for (int i = 0; i < px.Length; i++) px[i] = new Color(1f, 1f, 1f, 0f);
            }

            public void Shape(Color c, Func<float, float, float> sdf)
            {
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float a = Mathf.Clamp01(0.5f - sdf(x + 0.5f, y + 0.5f)) * c.a;
                        if (a > 0f) Blend(y * w + x, c, a);
                    }
            }

            public void Mask(Color c, Func<float, float, bool> inside, Func<float, float, float> alpha = null)
            {
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        int n = 0;
                        if (inside(x + 0.25f, y + 0.25f)) n++;
                        if (inside(x + 0.75f, y + 0.25f)) n++;
                        if (inside(x + 0.25f, y + 0.75f)) n++;
                        if (inside(x + 0.75f, y + 0.75f)) n++;
                        if (n == 0) continue;
                        float a = n / 4f * c.a;
                        if (alpha != null) a *= alpha(x + 0.5f, y + 0.5f);
                        if (a > 0f) Blend(y * w + x, c, a);
                    }
            }

            void Blend(int i, Color c, float a)
            {
                Color dst = px[i];
                float oa = a + dst.a * (1f - a);
                float inv = oa > 1e-5f ? 1f / oa : 0f;
                px[i] = new Color(
                    (c.r * a + dst.r * dst.a * (1f - a)) * inv,
                    (c.g * a + dst.g * dst.a * (1f - a)) * inv,
                    (c.b * a + dst.b * dst.a * (1f - a)) * inv,
                    oa);
            }

            public Sprite ToSprite(float ppu, Vector4 border = default)
            {
                var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
                t.wrapMode = TextureWrapMode.Clamp;
                t.filterMode = FilterMode.Bilinear;
                t.SetPixels(px);
                t.Apply(false, true);
                return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu, 0, SpriteMeshType.FullRect, border);
            }
        }
    }
}
