using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Editor.Combograph
{
    [Serializable]
    [UseWithContext(typeof(ComboContextNode), typeof(StartNode))]
    public class NextComboBlock : BlockNode
    {
        [Serializable]
        internal enum ComboInputType
        {
            LightAttack,
            HeavyAttack,
        }

        const string inputSizeId = "InputSize";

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
                context.AddInputPort<ComboInputType>($"InputActions {i + 1}")
                    .Build();
            }

            context.AddOutputPort("NextCombo")
                .WithConnectorUI(PortConnectorUI.Arrowhead)
                .Build();
        }
    }
}
