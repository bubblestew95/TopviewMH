using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Editor.Combograph
{
    [ScriptedImporter(1, ComboGraph.AssetExtension)]
    public class ComboGraphAssetImport : ScriptedImporter
    {
        
        public override void OnImportAsset(AssetImportContext ctx)
        {
            var graph = GraphDatabase.LoadGraphForImporter<ComboGraph>(ctx.assetPath);
        }
    }
}
