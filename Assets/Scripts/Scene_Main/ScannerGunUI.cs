using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Scene_Main
{
    public class ScannerGunUI : MonoBehaviour,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler
    {
        public ScannerPopupUI popup;
        public GameObject gunOff;
        
        private RectTransform rectTransform;
        private Vector2 originalPosition;
        private Canvas canvas;

        private Image image;
        private Sprite originalSprite;
        
        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvas = GetComponentInParent<Canvas>();
            image = GetComponent<Image>();
        }

        private void Start()
        {
            image.color = new  Color(255,255,255,0);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            originalPosition = rectTransform.anchoredPosition;
            popup.gameObject.SetActive(false);
            image.color = new  Color(255,255,255,255);
            gunOff.SetActive(false);
        }

        public void OnDrag(PointerEventData eventData)
        {
            rectTransform.anchoredPosition +=
                eventData.delta / canvas.scaleFactor;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            rectTransform.anchoredPosition = originalPosition;
            popup.gameObject.SetActive(false);
            image.color = new  Color(255,255,255,0);
            gunOff.SetActive(true);
        }
    }
}