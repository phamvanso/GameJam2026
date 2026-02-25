using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadScenePlay : MonoBehaviour
{
    

    public void LoadScene()
    {
        SceneManager.LoadScene(1);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
