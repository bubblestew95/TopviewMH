using System.Linq;
using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;

using TopviewMH.Utility.Graph;

namespace TopviewMH.Editor.Combograph
{
    [ScriptedImporter(1, ComboGraph.AssetExtension)]
    public class ComboGraphAssetImport : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            var graph = GraphDatabase.LoadGraphForImporter<ComboGraph>(ctx.assetPath);


        }

        /// <summary>
        /// 콤보 그래프의 내용을 콤보 데이터로 가공하여 저장합니다.
        /// </summary>
        /// <param name="graph"></param>
        private void CompileGraph(ComboGraph graph)
        {
            var startNode = graph.GetNodes().OfType<StartNode>().FirstOrDefault();

            startNode.GetNodeOptionByName(StartNode.comboDataOptionId).TryGetValue(out ScriptableObject data);


        }
    }
}
