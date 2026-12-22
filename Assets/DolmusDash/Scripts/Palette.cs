using UnityEngine;

namespace DolmusDash
{
    /// <summary>Sunumdaki renk paletiyle aynı renkler.</summary>
    public static class Palette
    {
        public static readonly Color Asphalt = Hex("1B1F2B");
        public static readonly Color Panel2 = Hex("262B3A");
        public static readonly Color Panel3 = Hex("3A4052");
        public static readonly Color Road = Hex("3A3F4E");
        public static readonly Color Cream = Hex("FAF6EC");
        public static readonly Color Sand = Hex("F1E9D6");
        public static readonly Color Yellow = Hex("F4B92B");
        public static readonly Color Amber = Hex("8A5E00");
        public static readonly Color Green = Hex("1F7A55");
        public static readonly Color Coral = Hex("C2452D");
        public static readonly Color Body = Hex("4A4F5C");
        public static readonly Color Line = Hex("E3D8BF");
        public static readonly Color Sidewalk = Hex("C9BFA8");
        public static readonly Color Joint = Hex("B3A88F");
        public static readonly Color Curb = Hex("E8E1CF");
        public static readonly Color Gray = Hex("5A6072");
        public static readonly Color Gold = Hex("C9A227");
        public static readonly Color Brown = Hex("B5651D");
        public static readonly Color Blue = Hex("2E6FA8");
        public static readonly Color Teal = Hex("2B8A7E");
        public static readonly Color Tree = Hex("4E8F5A");
        public static readonly Color MutedDark = Hex("C9CCD6");

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out Color c);
            return c;
        }

        public static Color Lighten(Color c, float k = 0.45f)
        {
            return new Color(c.r + (1f - c.r) * k, c.g + (1f - c.g) * k, c.b + (1f - c.b) * k, 1f);
        }

        public static Color Darken(Color c, float k)
        {
            return new Color(c.r * k, c.g * k, c.b * k, 1f);
        }
    }
}
