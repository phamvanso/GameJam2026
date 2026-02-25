using TMPro;
using UnityEngine;

namespace Scene_Main
{
    public class ScannerPopupUI : MonoBehaviour
    {
        public TextMeshProUGUI temperatureText;
        public TextMeshProUGUI heartRateText;

        public void Show(float temp, int heartRate)
        {
            gameObject.SetActive(true);
            temperatureText.text = $"{temp:0.0} °C";
            heartRateText.text = $"{heartRate} bpm";
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}