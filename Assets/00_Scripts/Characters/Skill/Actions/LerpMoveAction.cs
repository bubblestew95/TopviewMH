using UnityEngine;

namespace TopviewMH.Skill
{
    [CreateAssetMenu(fileName = "LerpMoveAction", menuName = "ScriptableObjects/Actions/LerpMoveAction", order = 1)]
    public class LerpMoveAction : ActionData
    {
        public float duration = 2f;

        public override void PerformAction(GameObject owner)
        {
            throw new System.NotImplementedException();
        }
    }

}
