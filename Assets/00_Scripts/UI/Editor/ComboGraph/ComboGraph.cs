using System;
using System.Linq;

using UnityEditor;
using Unity.GraphToolkit.Editor;


namespace TopviewMH.Editor.Combograph
{
    [Graph(AssetExtension)]
    [Serializable]
    internal class ComboGraph : Graph
    {
        internal const string AssetExtension = "cbgrph";

        [MenuItem("Assets/Create/Custom Graph/Combo Graph", false)]
        static void CreateAssetFile()
        {
            GraphDatabase.PromptInProjectBrowserToCreateNewAsset<ComboGraph>();
        }

        
        public override void OnGraphChanged(GraphLogger graphLogger)
        {
            CheckGraphErrors(graphLogger);
        }

        private void CheckGraphErrors(GraphLogger infos)
        {
            var startNode = GetNodes().OfType<StartNode>().ToList();

            switch (startNode.Count)
            {
                case 0:
                    infos.LogError("Add a StartComboNode in your Combo graph.");
                    break;
                case > 1:
                    infos.LogError("There can be only one StartComboNode in your Combo graph.");
                    break;
            }
        }
    }

}
