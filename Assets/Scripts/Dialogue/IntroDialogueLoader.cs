using UnityEngine;

public class IntroDialogueLoader : MonoBehaviour
{
    public DialogueData introDialogue;

    void Start()
    {
        PlayerPrefs.DeleteKey("INTRO_PLAYED"); 
        if (PlayerPrefs.GetInt("INTRO_PLAYED", 0) == 1)
        {
            return;
        }
        DialogueManager.Instance.PlayDialogue(introDialogue);
        PlayerPrefs.SetInt("INTRO_PLAYED", 1);
        PlayerPrefs.Save();
    }
}