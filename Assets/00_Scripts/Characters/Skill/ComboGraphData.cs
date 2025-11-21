using UnityEngine;
using TopviewMH.Utility.Graph;
using System.Collections.Generic;

using TopviewMH.Input;

namespace TopviewMH.Skill
{
    [CreateAssetMenu(fileName = "ComboGraphData", menuName = "Scriptable Object/Combo Graph Data")]
    public class ComboGraphData : ScriptableObject
    {
        public DirectedGraph<SkillData, List<EInputTypes>> comboGraph;

        public ComboGraphData()
        {
            comboGraph = new DirectedGraph<SkillData, List<EInputTypes>>();
        }
    }

}
