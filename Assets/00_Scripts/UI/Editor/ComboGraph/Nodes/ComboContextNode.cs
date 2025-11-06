using System;
using System.Collections.Generic;
using Unity.GraphToolkit.Editor;

using UnityEngine;
using UnityEngine.InputSystem;

namespace Editor.Combograph
{
    [Serializable]
    public class ComboContextNode : ContextNode
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("FromPreviousCombo")
                .Build();
        }
    }

    [UseWithContext(typeof(ComboContextNode))]
    [Serializable]
    public class ToNextComboNode : BlockNode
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
                .Build();
        }
    }
}
