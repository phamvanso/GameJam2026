using System.Collections;
using Npc;
using TMPro;
using UnityEngine;

namespace Scene_Main
{
    public class GameSummaryPopupUI : MonoBehaviour
    {
        public RectTransform panel;
        public float slideDuration = 1f;

        [Header("Summary Texts")]
        public TMP_Text totalVisitorsText;
        public TMP_Text allowedText;
        public TMP_Text infectedText;
        public TMP_Text falseDetainedText;

        
        private Vector2 centerPos;
        private float offscreenX;

        private Canvas canvas;

        private void Awake()
        {
            canvas = GetComponentInParent<Canvas>();

            centerPos = panel.anchoredPosition;

            CalculateOffscreenX();

            panel.anchoredPosition = new Vector2(offscreenX, centerPos.y);
            gameObject.SetActive(false);
        }

        void CalculateOffscreenX()
        {
            float canvasWidth = canvas.GetComponent<RectTransform>().rect.width;
            float panelWidth = panel.rect.width;

            // ngoài mép trái canvas
            offscreenX = -(canvasWidth / 2f + panelWidth);
        }

        public void SetSummary(DaySummaryData data)
        {
            totalVisitorsText.text = "Total: " +  data.totalVisitors + " individuals inspected today.";
            allowedText.text = data.totalAllowed + " Residents granted access.";
            infectedText.text = data.totalInfected +  " Infected residents eliminated.";
            falseDetainedText.text = data.falseDetained + " Infected residents mistaken admitted.";
        }
        
        public void Show()
        {
            gameObject.SetActive(true);
            StartCoroutine(SlideIn());
        }

        IEnumerator SlideIn()
        {
            float t = 0f;
            Vector2 startPos = new Vector2(offscreenX, centerPos.y);

            while (t < slideDuration)
            {
                t += Time.deltaTime;
                float lerp = Mathf.Clamp01(t / slideDuration);
                panel.anchoredPosition =
                    Vector2.Lerp(startPos, centerPos, EaseOutCubic(lerp));
                yield return null;
            }

            panel.anchoredPosition = centerPos;
        }

        public void Hide()
        {
            
            panel.anchoredPosition = new Vector2(offscreenX, centerPos.y);
            gameObject.SetActive(false);
        }

        float EaseOutCubic(float x)
        {
            return 1f - Mathf.Pow(1f - x, 3f);
        }
    }
}