using System;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace Editor.Combograph
{
    [Serializable]
    public class TestContextNode : ContextNode
    {

    }

    [Serializable]
    [UseWithContext(typeof(TestContextNode))]
    public class TestBlockNode : BlockNode
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort<int>("InputInt").Build();
        }
    }
}
