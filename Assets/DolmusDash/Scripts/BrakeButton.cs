using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

namespace DolmusDash
{
    /// <summary>
    /// Basılı tutuldukça fren yapan buton. Altındaki çubuk fren enerjisini gösterir.
    /// Freni başlatan parmak takip edilir: başka bir parmak (ör. para veren) freni açık tutamaz.
    /// Etiket: FREN (hazır / fren yapıyor) · BIRAK (basılı ama enerji bitti) · DOLUYOR (bırakıldı, enerji artıyor).
    /// </summary>
    public class BrakeButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        const int NoPointer = int.MinValue;

        GameManager gm;
        Image bg, fill;
        RectTransform fillRT;
        Text label;

        int pointerId = NoPointer;   // UI olayındaki kimlik
        int touchId = -1;            // dokunmatik parmağın kimliği (-1: fare)

        public bool Held { get; private set; }
        public RectTransform Rect { get; private set; }

        public static BrakeButton Create(GameManager manager, Transform canvas)
        {
            // Alt çubuk (home indicator) ve yuvarlak köşelerden uzak dursun
            float l = UIFactory.SafeLeft, b0 = UIFactory.SafeBottom;
            var img = UIFactory.Panel("BrakeButton", canvas, new Vector2(0.015f + l, 0.012f + b0), new Vector2(0.205f + l, 0.08f + b0), Palette.Coral, true);
            UIFactory.AddShadow(img, 6f, 0.45f);
            var b = img.gameObject.AddComponent<BrakeButton>();
            b.gm = manager;
            b.bg = img;
            b.Rect = img.rectTransform;

            b.label = UIFactory.Label("Label", img.transform, new Vector2(0.04f, 0.32f), new Vector2(0.96f, 0.98f), "FREN", 40, Palette.Cream, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIFactory.AddOutline(b.label, new Color(0f, 0f, 0f, 0.3f));
            b.label.horizontalOverflow = HorizontalWrapMode.Overflow; // "DOLUYOR" dar ekranda bölünmesin
            b.label.resizeTextForBestFit = true;
            b.label.resizeTextMinSize = 20;
            b.label.resizeTextMaxSize = 40;
            var barBg = UIFactory.Panel("EnergyBg", img.transform, new Vector2(0.12f, 0.12f), new Vector2(0.88f, 0.3f), new Color(0f, 0f, 0f, 0.35f), true);
            barBg.pixelsPerUnitMultiplier = 4f;
            barBg.raycastTarget = false;
            b.fill = UIFactory.Panel("Energy", barBg.transform, Vector2.zero, Vector2.one, Palette.Cream, true);
            b.fill.pixelsPerUnitMultiplier = 4f;
            b.fill.raycastTarget = false;
            b.fillRT = b.fill.rectTransform;
            return b;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (Held) return; // fren zaten başka bir parmakla basılı
            Held = true;
            pointerId = e.pointerId;
            touchId = -1;
#if ENABLE_INPUT_SYSTEM
            if (e is ExtendedPointerEventData x && x.pointerType == UIPointerType.Touch) touchId = x.touchId;
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (e.pointerId >= 0) touchId = e.pointerId;
#endif
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == pointerId) Release();
        }

        /// <summary>Freni bırakır (duraklatma, odak kaybı, yeni sefer).</summary>
        public void Release()
        {
            Held = false;
            pointerId = NoPointer;
            touchId = -1;
        }

        /// <summary>Freni başlatan parmak / fare tuşu hâlâ basılı mı?</summary>
        bool TrackedPointerDown()
        {
#if ENABLE_INPUT_SYSTEM
            if (touchId >= 0)
            {
                var ts = Touchscreen.current;
                if (ts == null) return false;
                foreach (var t in ts.touches)
                    if (t.touchId.ReadValue() == touchId) return t.press.isPressed;
                return false;
            }
            var m = Mouse.current;
            return m != null && m.leftButton.isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (touchId >= 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    var t = Input.GetTouch(i);
                    if (t.fingerId == touchId) return t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled;
                }
                return false;
            }
            return Input.GetMouseButton(0);
#else
            return true;
#endif
        }

        public void SetVisible(bool v)
        {
            if (!v) Release();
            gameObject.SetActive(v);
        }

        void Update()
        {
            if (gm == null) return;
            // Güvenlik: "bırakma" olayı kaçarsa fren basılı kalmasın
            if (Held && !TrackedPointerDown()) Release();

            var d = gm.Difficulty;
            float e = d.BrakeEnergy;
            fillRT.anchorMax = new Vector2(Mathf.Max(0.001f, e), 1f);
            fill.enabled = e > 0.01f;
            fill.color = e < 0.25f ? Palette.Yellow : Palette.Cream;

            bool input = d.BrakeInput;
            bool empty = e <= 0.001f;
            if (input && empty) label.text = "BIRAK";                 // basılı ama enerji bitti: dolması için bırak
            else if (!input && e < 0.999f) label.text = "DOLUYOR";    // bırakıldı, enerji artıyor (yine de basılabilir)
            else label.text = "FREN";

            bg.color = d.Braking ? Palette.Hex("E8603F") : (input && empty ? Palette.Gray : Palette.Coral);
            transform.localScale = Vector3.one * (Held ? 0.93f : 1f);
        }
    }
}
