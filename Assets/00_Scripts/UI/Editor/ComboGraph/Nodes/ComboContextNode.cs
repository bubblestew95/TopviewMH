using System;
using Unity.GraphToolkit.Editor;

using UnityEngine;

namespace TopviewMH.Editor.Combograph
{
    [Serializable]
    public class ComboContextNode : ContextNode
    {
        internal const string comboNameId = "comboName";
        internal const string skillDataId = "skillData";
        internal const string fromPrevComboId = "fromPrevCombo";
        
        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<string>(comboNameId)
                .WithDisplayName("Combo Name")
                .WithDefaultValue("New Combo")
                .Build();
            
            context.AddOption<ScriptableObject>(skillDataId)
                .WithDisplayName("Skill Data")
                .WithDefaultValue(null)
                .Build();
        }
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort(fromPrevComboId)
                .WithDisplayName(string.Empty)
                .Build();
        }
    }
}
