using System.Collections.Generic;
using UnityEngine;
using Npc;
using Scene_Main;

public class DaySummaryPopupUI : MonoBehaviour
{
    public Transform contentRoot;
    public DaySummaryItemUI itemPrefab;

    private List<GameObject> spawnedItems = new List<GameObject>();

    public void Show(List<RuntimeNPC> npcList)
    {
        gameObject.SetActive(true);
        Clear();

        foreach (var npc in npcList)
        {
            DaySummaryItemUI item =
                Instantiate(itemPrefab, contentRoot);

            item.gameObject.SetActive(true);
            item.Setup(npc);
            spawnedItems.Add(item.gameObject);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    void Clear()
    {
        foreach (var go in spawnedItems)
            Destroy(go);

        spawnedItems.Clear();
    }
}