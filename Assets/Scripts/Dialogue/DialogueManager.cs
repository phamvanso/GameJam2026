using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public GameObject intro;
    public static DialogueManager Instance;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [TextArea(3, 6)]
    string[] lines;

    public float typingSpeed = 0.03f;

    int index;
    bool isTyping;
    Coroutine typingCoroutine;

    void Start()
    {
        dialoguePanel.SetActive(false);
    }
    public void PlayDialogue(string[] newLines)
    {
        lines = newLines;
        index = 0;
        dialoguePanel.SetActive(true);
        StartTyping();
    }

    void StartTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in lines[index])
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }
    public void OnSkip()
    {
        if (isTyping)
        {
            StopCoroutine(typingCoroutine);
            dialogueText.text = lines[index];
            isTyping = false;
        }
        else
        {
            index++;

            if (index < lines.Length)
            {
                StartTyping();
            }
            else
            {
                EndDialogue();
            }
        }
    }

    void EndDialogue()
    {
        intro.SetActive(false);
        GameManager.Instance.StartGame();
        dialoguePanel.SetActive(false);
    }
    public void PlayDialogue(DialogueData data)
    {
        if (data == null) return;

        data.GenerateLines();
        PlayDialogue(data.lines);
    }

}
