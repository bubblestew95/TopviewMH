using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Editor.Combograph
{
    [Serializable]
    public class ComboNode : Node
    {
        internal const string PortName_TransitionStart = "transitionStart";
        internal const string PortName_TransitionEnd = "transitionEnd";

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<string>("ReceiveFrom")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .WithDisplayName("")
                .Build();

            context.AddInputPort<ScriptableObject>("SkillData").Build();

            context.AddInputPort<float>(PortName_TransitionStart)
                .WithDisplayName("Transition Start")
                .Build();

            context.AddInputPort<float>(PortName_TransitionEnd)
                .WithDisplayName("Transition End")
                .Build();

            context.AddOutputPort<string>("NextTo")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .WithDisplayName("")
                .Build();
        }
        
    }
}
