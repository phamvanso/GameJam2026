using UnityEngine;
using System.Collections.Generic;

namespace Npc
{
    public class NPCVisualController : MonoBehaviour
    {
        [Header("Faces (3–5 cái)")]
        public List<GameObject> faces;

        [Header("Symptoms")]
        public List<SymptomVisual> symptomVisuals;

        private Dictionary<SymptomType, GameObject> symptomMap;

        private void Awake()
        {
            symptomMap = new Dictionary<SymptomType, GameObject>();

            foreach (var s in symptomVisuals)
            {
                symptomMap[s.symptomType] = s.visual;
            }

            ResetAll();
        }

        public void Setup(RuntimeNPC npc)
        {
            ResetAll();

            // Random face
            if (faces.Count > 0)
            {
                GameObject face = faces[Random.Range(0, faces.Count)];
                face.SetActive(true);
            }

            // Active symptoms
            foreach (var symptom in npc.symptoms)
            {
                if (symptomMap.ContainsKey(symptom))
                {
                    symptomMap[symptom].SetActive(true);
                }
            }
        }

        private void ResetAll()
        {
            foreach (var face in faces)
                face.SetActive(false);

            foreach (var obj in symptomMap.Values)
                obj.SetActive(false);
        }
    }

}