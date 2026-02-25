using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue/Dialogue Data")]
public class DialogueData : ScriptableObject
{
    [TextArea(5, 10)]
    public string fullText;

    [HideInInspector]
    public string[] lines;
    public void GenerateLines()
    {
        lines = fullText
            .Split(new char[] { '.' }, System.StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < lines.Length; i++)
        {
            lines[i] = lines[i].Trim() + ".";
        }
    }

}
