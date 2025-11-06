using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Editor.Combograph
{
    [Serializable]
    internal class StartComboNode : Node
    {
        internal const string PortName_ComboData = "comboData";
        
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<ScriptableObject>(PortName_ComboData)
                .WithDisplayName("Combo Data")
                .Build();
        }
    }
}
