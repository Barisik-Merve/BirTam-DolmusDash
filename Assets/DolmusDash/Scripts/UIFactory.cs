using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DolmusDash
{
    /// <summary>Arayüz (UI) elemanlarını kodla oluşturmak için yardımcılar.</summary>
    public static class UIFactory
    {
        static Font font;

        public static Font Font
        {
            get
            {
                if (font == null)
                {
                    try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
                    if (font == null)
                    {
                        try { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
                    }
                }
                return font;
            }
        }

        // ---- Güvenli alan (çentik, yuvarlak köşe, alt çubuk) ----
        // Screen.safeArea'nın ekrana oranı. Masaüstünde ve çentiksiz ekranda hepsi 0 olur.
        // Oyun dikey ve kilitli olduğu için oyun başında bir kez okunur.
        static float Frac(float v) => Mathf.Clamp(v, 0f, 0.15f);
        public static float SafeTop => Screen.height > 0 ? Frac(1f - Screen.safeArea.yMax / Screen.height) : 0f;
        public static float SafeBottom => Screen.height > 0 ? Frac(Screen.safeArea.yMin / Screen.height) : 0f;
        public static float SafeLeft => Screen.width > 0 ? Frac(Screen.safeArea.xMin / Screen.width) : 0f;
        public static float SafeRight => Screen.width > 0 ? Frac(1f - Screen.safeArea.xMax / Screen.width) : 0f;

        /// <summary>
        /// Tam ekran bir panelin içine güvenli alan kadar içeride duran bir alan açar.
        /// Arka plan çentiğin arkasına uzanır, düğme ve yazılar güvenli alanda kalır.
        /// </summary>
        public static RectTransform SafeRect(Transform fullScreenParent)
        {
            return Rect("Safe", fullScreenParent, new Vector2(SafeLeft, SafeBottom), new Vector2(1f - SafeRight, 1f - SafeTop));
        }

        public static Canvas CreateCanvas()
        {
            var go = new GameObject("UI", typeof(RectTransform));
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform Rect(string name, Transform parent, Vector2 aMin, Vector2 aMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return rt;
        }

        public static Image Panel(string name, Transform parent, Vector2 aMin, Vector2 aMax, Color color, bool rounded = false)
        {
            var rt = Rect(name, parent, aMin, aMax);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            if (rounded)
            {
                img.sprite = SpriteFactory.RoundedUI;
                img.type = Image.Type.Sliced;
            }
            return img;
        }

        public static Text Label(string name, Transform parent, Vector2 aMin, Vector2 aMax, string text, int size,
            Color color, TextAnchor anchor = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            var rt = Rect(name, parent, aMin, aMax);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = anchor;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = true;
            t.raycastTarget = false;
            return t;
        }

        public static Button Button(string name, Transform parent, Vector2 aMin, Vector2 aMax, Color bg,
            string label, int size, Color labelColor, UnityAction onClick, Sprite sprite = null)
        {
            var img = Panel(name, parent, aMin, aMax, bg, sprite == null);
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Simple;
                img.preserveAspect = true;
            }
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            var colors = b.colors;
            colors.highlightedColor = new Color(0.95f, 0.95f, 0.95f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.75f);
            colors.disabledColor = new Color(1f, 1f, 1f, 0.35f);
            b.colors = colors;
            if (onClick != null) b.onClick.AddListener(onClick);
            img.gameObject.AddComponent<UIPunch>();
            Label("Label", img.transform, Vector2.zero, Vector2.one, label, size, labelColor, TextAnchor.MiddleCenter, FontStyle.Bold);
            return b;
        }

        /// <summary>Altına yumuşak gölge ekler.</summary>
        public static void AddShadow(Graphic g, float distance = 6f, float alpha = 0.3f)
        {
            var sh = g.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, alpha);
            sh.effectDistance = new Vector2(0f, -distance);
        }

        public static void AddOutline(Text t, Color c, float d = 2f)
        {
            var o = t.gameObject.AddComponent<Outline>();
            o.effectColor = c;
            o.effectDistance = new Vector2(d, -d);
        }

        public static Image Icon(string name, Transform parent, Vector2 aMin, Vector2 aMax, Sprite sprite, Color color)
        {
            var img = Panel(name, parent, aMin, aMax, color);
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        /// <summary>Kenarlardan piksel cinsinden boşluk bırakır.</summary>
        public static void Inset(RectTransform rt, float px)
        {
            rt.offsetMin = new Vector2(px, px);
            rt.offsetMax = new Vector2(-px, -px);
        }
    }
}
