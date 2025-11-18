using UnityEngine;
using TopviewMH.Utility.Graph;

namespace TopviewMH.Skill
{
    [CreateAssetMenu(fileName = "ComboGraphData", menuName = "Scriptable Object/Combo Graph Data")]
    public class ComboGraphData : ScriptableObject
    {
        public DirectedGraph<SkillData> comboGraph;

        public ComboGraphData()
        {
            comboGraph = new DirectedGraph<SkillData>();
        }
    }

}
