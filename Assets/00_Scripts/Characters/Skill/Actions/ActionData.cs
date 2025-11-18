using UnityEngine;

namespace TopviewMH.Skill
{
    public abstract class ActionData : ScriptableObject
    {
        public float actionTime;

        public abstract void PerformAction(GameObject owner);
    }
}

