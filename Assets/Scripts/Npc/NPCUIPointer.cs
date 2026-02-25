using Scene_Main;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Npc
{
    public class NPCUIPointer : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler
    {
        private NPCController npcUI;
        private ScannerGunUI  scannerGunUI;

        private void Awake()
        {
            npcUI = GetComponent<NPCController>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            //Debug.Log($"Manh --- Check: Collision Tag: {eventData.pointerDrag.gameObject.tag}");
            
            // Chỉ phản ứng khi object đang là kính lúp
            if (eventData.pointerDrag != null &&
                eventData.pointerDrag.CompareTag("MagnifyingGlass"))
            {
                npcUI.HideClothes(true);
            }
            
            if (eventData.pointerDrag != null &&
                eventData.pointerDrag.CompareTag("ScannerGun"))
            {
                scannerGunUI =
                    eventData.pointerDrag.GetComponent<ScannerGunUI>();

                RuntimeNPC data = npcUI.GetData();
                scannerGunUI.popup.Show(data.temperature, data.heartRate);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            npcUI.HideClothes(false);
            if (!scannerGunUI) return;
            scannerGunUI.popup.gameObject.SetActive(false);
        }
    }
}