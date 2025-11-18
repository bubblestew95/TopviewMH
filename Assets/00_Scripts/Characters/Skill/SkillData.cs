using System.Collections.Generic;
using UnityEngine;

namespace TopviewMH.Skill
{
    [CreateAssetMenu(fileName = "SkillData", menuName = "ScriptableObjects/SkillData", order = 1)]
    public class SkillData : ScriptableObject
    {
        public string skillName;
        public float multiplier;
        public AnimationClip animationClip;
        public float animationTime;

        public List<ActionData> skillActions;
    }
}