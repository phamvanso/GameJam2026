using Npc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Scene_Main
{
    public class DaySummaryItemUI : MonoBehaviour
    {
        public Image portraitImage;
        public TextMeshProUGUI decisionText;

        public void Setup(RuntimeNPC data)
        {
            portraitImage.sprite = data.portrait;

            if (data.decision == DecisionResult.Allowed)
            {
                decisionText.text = "PASS";
                decisionText.color = Color.green;
            }
            else
            {
                decisionText.text = "DETAIN";
                decisionText.color = Color.red;
            }
        }
    }
}