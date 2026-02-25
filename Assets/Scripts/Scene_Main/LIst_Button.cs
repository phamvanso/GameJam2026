using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LIst_Button : MonoBehaviour
{
    // Đổi GameObject thành CanvasGroup để điều khiển độ mờ và tương tác
    // Lưu ý: Bạn cần gán component CanvasGroup của scence_Main vào đây trong Inspector

    public GameObject scence_UI_Setting;
    public GameObject scence_UI_ListPerson;
    public GameObject scence_UI_Symtoms;
    public GameObject scence_Id_Person;
    public GameObject Symtoms_1;
    public GameObject Symtoms_2;


    public void Open_List()
    {
        Debug.Log("List Button Clicked");
    }

    public void Click_Btn_True()
    {
        Debug.Log("Click Btn True");
    }

    public void Click_Btn_False()
    {
        Debug.Log("Click Btn False");
    }

    public void Click_List_Person()
    {
        //scence_UI_ListPerson.SetActive(true);
    }

    public void Click_btn_Symtoms()
    {
        scence_UI_Symtoms.SetActive(true);
    }
    public void Close_Symtoms()
    {
        scence_UI_Symtoms.SetActive(false);
    }
    public void Next_Symtoms_to_2()
    {
        Symtoms_2.SetActive(true);
        Symtoms_1.SetActive(false);
    }
    public void Back_Symtoms_to_1()
    {
        Symtoms_1.SetActive(true);
        Symtoms_2.SetActive(false);
    }



    public void Click_Id_Person()
    {
        //scence_Id_Person.SetActive(true);
    }
    public void Close_Id_Person()
    {
        scence_Id_Person.SetActive(false);
    }

    public void Pause_Game()
    {
        Time.timeScale = 0f;
        Debug.Log("Game Paused");

        // 1. Hiện UI Setting
        if (scence_UI_Setting != null)
        {
            scence_UI_Setting.SetActive(true);
        }


    }

    public void Resume_Game()
    {
        Time.timeScale = 1f;
        Debug.Log("Game Resumed");

        // 1. Ẩn UI Setting
        if (scence_UI_Setting != null)
        {
            scence_UI_Setting.SetActive(false);
        }
    }

    public void Restart_Game()
    {
        Time.timeScale = 1f;
        Debug.Log("Game Restarted");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}