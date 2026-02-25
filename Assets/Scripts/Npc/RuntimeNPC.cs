using System.Collections.Generic;
using UnityEngine;

namespace Npc
{
    public class RuntimeNPC
    {
        public bool isInfected;
        public List<SymptomType> symptoms = new List<SymptomType>();
        
        public float temperature;
        public int heartRate;
        
        public DecisionResult decision;
        public Sprite portrait;
    }
}