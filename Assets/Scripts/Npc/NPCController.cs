using System.Collections;
using System.Collections.Generic;
using Npc;
using UnityEngine;
using UnityEngine.UI;

public class NPCController : MonoBehaviour
{
    public GameObject face;
    
    [Header("Movement")]
    public float moveSpeed = 5f;
    public Transform leftPoint;
    public Transform centerPoint;
    public Transform rightPoint;
    
    [Header("Symptom visuals for THIS NPC")]
    public List<SymptomVisual> symptomVisuals;
    
    [Header("Detain Effect")]
    public GameObject electricEffectUI;

    private Coroutine moveRoutine;
    private Dictionary<SymptomType, GameObject> symptomMap;
    private RuntimeNPC runtimeData;

    private void Awake()
    {
        symptomMap = new Dictionary<SymptomType, GameObject>();

        foreach (var s in symptomVisuals)
        {
            symptomMap[s.symptomType] = s.visual;
            s.visual.SetActive(false);
        }
    }

    public void Setup(List<SymptomType> symptoms)
    {
        ResetSymptoms();
        
        face.SetActive(true);

        foreach (var s in symptoms)
        {
            if (symptomMap.ContainsKey(s))
            {
                symptomMap[s].SetActive(true);
            }
        }
    }
    
    public void MoveIn()
    {
        transform.position = leftPoint.position;
        StartMove(centerPoint.position);
    }
    
    public void MoveOut()
    {
        StartMove(rightPoint.position);
    }

    void StartMove(Vector3 target)
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        moveRoutine = StartCoroutine(MoveTo(target));
    }

    IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = target;
    }
    
    public IEnumerator PlayDetainEffect()
    {
        if (electricEffectUI != null)
        {
            face.SetActive(false);
            GetComponent<Image>().enabled = false;
            foreach (var obj in symptomMap)
            {
                obj.Value.SetActive(false);
            }
            electricEffectUI.SetActive(true);
            yield return new WaitForSeconds(1.2f);
            GetComponent<Image>().enabled = true;
            electricEffectUI.SetActive(false);
        }
    }

    public void HideClothes(bool isHide)
    {
        face.SetActive(!isHide);
    }

    private void ResetSymptoms()
    {
        foreach (var obj in symptomMap.Values)
        {
            obj.SetActive(false);
        }
    }
    
    public void BindData(RuntimeNPC data)
    {
        runtimeData = data;
    }

    public RuntimeNPC GetData()
    {
        return runtimeData;
    }

    public Sprite GetPortrait()
    {
        return face.GetComponent<Image>().sprite;
    }

    public void ResetNpc()
    {
        face.SetActive(false);
    }
}