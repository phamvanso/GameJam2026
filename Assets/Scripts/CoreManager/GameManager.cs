using System.Collections;
using System.Collections.Generic;
using Npc;
using Scene_Main;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public DayManager dayManager;
    public GameSummaryPopupUI gameSummaryPopupUI;
    public EndingPopupManager endingPopupManager;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        dayManager.StartDay();
    }

    public void EndDay(List<RuntimeNPC> dayResults)
    {
        // EndingType result = EvaluateDay(dayResults);
        //
        // Debug.Log($"Manh --- Check Result: {result}");
        // gameSummaryPopupUI.Show();

        StartCoroutine(EndDayRoutine(dayResults));
    }
    
    IEnumerator EndDayRoutine(List<RuntimeNPC> results)
    {
        yield return new WaitForSeconds(2f);

        EndingType ending = EvaluateDay(results);

        DaySummaryData summary = CalculateDaySummary(results);

        gameSummaryPopupUI.SetSummary(summary);
        gameSummaryPopupUI.Show();
        
        yield return new WaitForSeconds(3f);
        endingPopupManager.ShowEnding(ending);
    }

    
    public EndingType EvaluateDay(List<RuntimeNPC> results)
    {
        bool infectedAllowed = false;
        bool healthyDetained = false;

        foreach (var npc in results)
        {
            if (npc.isInfected && npc.decision == DecisionResult.Allowed)
                infectedAllowed = true;

            if (!npc.isInfected && npc.decision == DecisionResult.Detained)
                healthyDetained = true;
        }

        if (!infectedAllowed && !healthyDetained)
            return EndingType.Perfect;

        if (infectedAllowed)
            return EndingType.InfectedInside;

        return EndingType.FalseAccusation;
    }
    
    public DaySummaryData CalculateDaySummary(List<RuntimeNPC> results)
    {
        DaySummaryData data = new DaySummaryData();
        data.totalVisitors = results.Count;

        foreach (var npc in results)
        {
            if (npc.decision == DecisionResult.Allowed)
                data.totalAllowed++;

            if (npc.isInfected)
                data.totalInfected++;

            if (!npc.isInfected && npc.decision == DecisionResult.Detained)
                data.falseDetained++;
        }

        return data;
    }

}