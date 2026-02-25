using System.Collections;
using System.Collections.Generic;
using Npc;
using Scene_Main;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    public int minVisitors = 3;
    public int maxVisitors = 5;

    private int currentIndex;
    private int totalVisitors;

    [Header("References")]
    public NPCRandomizer randomizer;
    public DaySummaryPopupUI daySummaryPopupUI;
    public CardIdPopupUI cardIdPopupUI;
    
    private NPCController currentNPCController;
    private RuntimeNPC currentNPCData;
    private List<RuntimeNPC> dayResults = new List<RuntimeNPC>();
    
    public void StartDay()
    {
        currentIndex = 0;
        totalVisitors = Random.Range(minVisitors, maxVisitors + 1);
        ShowNextNPC();
    }

    public void ShowNextNPC()
    {
        ClearCurrentNPC();

        if (currentIndex >= totalVisitors)
        {
            GameManager.Instance.EndDay(dayResults);
            return;
        }

        
        currentNPCController =
            randomizer.ActivateRandomNPC(out currentNPCData);
        
        currentNPCController.MoveIn();
        currentNPCController.BindData(currentNPCData);

        currentIndex++;
    }
    
    public IEnumerator HandleAllow()
    {
        currentNPCData.decision = DecisionResult.Allowed;
        dayResults.Add(currentNPCData);

        currentNPCController.MoveOut();

        yield return new WaitForSeconds(2.0f);

        currentNPCController.gameObject.SetActive(false);
        ShowNextNPC();
    }
    
    public IEnumerator HandleDetain()
    {
        currentNPCData.decision = DecisionResult.Detained;
        dayResults.Add(currentNPCData);

        yield return currentNPCController.PlayDetainEffect();

        currentNPCController.gameObject.SetActive(false);
        ShowNextNPC();
    }

    public List<RuntimeNPC> GetDayResults()
    {
        return dayResults;
    }
    
    public RuntimeNPC GetCurrentNPC()
    {
        return currentNPCData;
    }

    public void OpenSummaryPopup()
    {
        daySummaryPopupUI.Show(dayResults);
    }

    public void OpenIdCardPanel()
    {
        cardIdPopupUI.ShowPopup(currentNPCData.portrait);
    }
    
    private void ClearCurrentNPC()
    {
        if (currentNPCController != null)
        {
            currentNPCController.ResetNpc();
        }
    }
}