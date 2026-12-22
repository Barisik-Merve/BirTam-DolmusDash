using UnityEngine;
using UnityEngine.EventSystems;

namespace DolmusDash
{
    /// <summary>Butona basınca hafifçe küçülüp geri büyüyen "basma" animasyonu.</summary>
    public class UIPunch : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public float pressedScale = 0.9f;
        float target = 1f;
        float current = 1f;
        Vector3 baseScale = Vector3.one;

        void Awake()
        {
            baseScale = transform.localScale;
        }

        public void OnPointerDown(PointerEventData eventData) { target = pressedScale; }
        public void OnPointerUp(PointerEventData eventData) { target = 1f; }
        public void OnPointerExit(PointerEventData eventData) { target = 1f; }

        /// <summary>Kodla tetiklenen kısa zıplama (ör. klavye ile basınca).</summary>
        public void Kick()
        {
            current = pressedScale;
        }

        void Update()
        {
            current = Mathf.Lerp(current, target, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 22f));
            transform.localScale = baseScale * current;
        }
    }
}
