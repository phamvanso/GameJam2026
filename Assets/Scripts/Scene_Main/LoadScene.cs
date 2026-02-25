using UnityEngine;

public class LoadScene : MonoBehaviour
{

    public void Load_Scene(string nameScene)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(nameScene);
    }
}
