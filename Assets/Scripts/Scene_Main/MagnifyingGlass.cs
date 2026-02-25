using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Scene_Main
{
    public class MagnifyingGlassUI : MonoBehaviour,
        IBeginDragHandler,
        IDragHandler,
        IEndDragHandler
    {
        private RectTransform rectTransform;
        private Vector2 originalPosition;
        private Canvas canvas;
        private NPCController currentNPC;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvas = GetComponentInParent<Canvas>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            originalPosition = rectTransform.anchoredPosition;
        }

        public void OnDrag(PointerEventData eventData)
        {
            rectTransform.anchoredPosition +=
                eventData.delta / canvas.scaleFactor;
            
            CheckNPCUnderGlass();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            rectTransform.anchoredPosition = originalPosition;
        }
        
        void CheckNPCUnderGlass()
        {
            PointerEventData data = new PointerEventData(EventSystem.current);
            data.position = rectTransform.position;

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(data, results);

            NPCController foundNPC = null;

            foreach (var r in results)
            {
                foundNPC = r.gameObject.GetComponentInParent<NPCController>();
                if (foundNPC != null)
                    break;
            }

            if (foundNPC != currentNPC)
            {
                ClearNPC();

                if (foundNPC != null)
                {
                    currentNPC = foundNPC;
                    currentNPC.HideClothes(true);
                }
            }
        }

        void ClearNPC()
        {
            if (currentNPC != null)
            {
                currentNPC.HideClothes(false);
                currentNPC = null;
            }
        }
    }
}