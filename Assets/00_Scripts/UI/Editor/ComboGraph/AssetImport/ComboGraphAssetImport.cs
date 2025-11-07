using System.Linq;
using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;

using Utility.Graph;

namespace Editor.Combograph
{
    [ScriptedImporter(1, ComboGraph.AssetExtension)]
    public class ComboGraphAssetImport : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            var graph = GraphDatabase.LoadGraphForImporter<ComboGraph>(ctx.assetPath);
        }

        private void CompileGraph(ComboGraph graph)
        {
            var startNode = graph.GetNodes().OfType<StartNode>().FirstOrDefault();

            // startNode.GetNodeOptionByName(StartNode.comboDataOptionId).TryGetValue(out ScriptableObject comboData);
        }
    }
}
