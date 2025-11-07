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
        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<string>("comboName")
                .WithDisplayName("Combo Name")
                .WithDefaultValue("New Combo")
                .Build();
            
            context.AddOption<ScriptableObject>("skillData")
                .WithDisplayName("Skill Data")
                .WithDefaultValue(null)
                .Build();
        }
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("fromPreviousCombo")
                .WithDisplayName(string.Empty)
                .Build();
        }
    }
}
