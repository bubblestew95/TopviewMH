using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

using TopviewMH.Input;

namespace TopviewMH.Editor.Combograph
{
    [Serializable]
    [UseWithContext(typeof(ComboContextNode), typeof(StartNode))]
    public class NextComboBlock : BlockNode
    {
        internal const string toNextComboId = "NextCombo";

        internal const string inputTypeId = "Input";
        
        internal const string inputSizeId = "InputSize";

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<int>(inputSizeId)
                .WithDefaultValue(1)
                .Delayed()
                .Build();
        }

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            var inputSize = GetNodeOptionByName(inputSizeId);

            inputSize.TryGetValue(out int inputPortCount);

            for (int i = 0; i < inputPortCount; i++)
            {
                context.AddInputPort<EInputTypes>($"{inputTypeId}{i}")
                    .WithDisplayName($"Input Actions {i}")
                    .Build();
            }

            context.AddOutputPort(toNextComboId)
                .WithDisplayName("To Next Combo")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .Build();
        }
    }
}
