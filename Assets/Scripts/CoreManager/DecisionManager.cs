using UnityEngine;

public class DecisionManager : MonoBehaviour
{
    public DayManager dayManager;

    public void AllowEntry()
    {
        // Sau này check logic endgame ở đây
        StartCoroutine(dayManager.HandleAllow());
    }

    public void Detain()
    {
        // Sau này check logic endgame ở đây
        StartCoroutine(dayManager.HandleDetain());
    }
}