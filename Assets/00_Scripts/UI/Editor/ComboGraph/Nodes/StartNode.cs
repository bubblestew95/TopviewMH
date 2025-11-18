using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace TopviewMH.Editor.Combograph
{
    [Serializable]
    public class StartNode : ContextNode
    {
        internal const string comboDataOptionId = "comboData";

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<ScriptableObject>(comboDataOptionId)
                .WithDisplayName("Combo Graph Data")
                .WithDefaultValue(null)
                .Build();
        }
    }
}
