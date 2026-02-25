using System.Collections.Generic;
using UnityEngine;

namespace Npc
{
    public class NPCRandomizer : MonoBehaviour
    {
        [Header("NPCs In Scene")]
        public List<NPCController> npcList;

        [Header("Infection Settings")]
        [Range(0f, 1f)]
        public float infectedChance = 0.4f;

        public int minSymptoms = 1;
        public int maxSymptoms = 3;

        public List<SymptomType> possibleSymptoms;

        public NPCController ActivateRandomNPC(out RuntimeNPC data)
        {
            // Tắt toàn bộ NPC trước
            foreach (var npcs in npcList)
            {
                npcs.gameObject.SetActive(false);
            }

            // Chọn NPC ngẫu nhiên
            NPCController npc =
                npcList[Random.Range(0, npcList.Count)];

            npc.gameObject.SetActive(true);

            // ===== Runtime Data =====
            data = new RuntimeNPC();
            data.portrait = npc.GetPortrait();
            data.isInfected = Random.value < infectedChance;

            if (data.isInfected)
            {
                int count = Random.Range(minSymptoms, maxSymptoms + 1);

                while (data.symptoms.Count < count)
                {
                    SymptomType s =
                        possibleSymptoms[Random.Range(0, possibleSymptoms.Count)];

                    if (!data.symptoms.Contains(s))
                        data.symptoms.Add(s);
                }
                
                data.temperature = Random.Range(38.0f, 40.2f);
                data.heartRate = Random.Range(95, 130);
            }
            else
            {
                data.temperature = Random.Range(36.5f, 37.2f);
                data.heartRate = Random.Range(60, 85);
            }

            npc.Setup(data.symptoms);
            return npc;
        }
    }
}