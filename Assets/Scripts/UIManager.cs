using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
    {
        public GameObject endDayPopup;

        public void ShowEndDayPopup(EndingType ending)
        {
            endDayPopup.SetActive(true);
            // set text + hình ảnh theo ending
        }

        public void LoadToSceneMenu()
        {
            SceneManager.LoadScene(0);
        }
    }