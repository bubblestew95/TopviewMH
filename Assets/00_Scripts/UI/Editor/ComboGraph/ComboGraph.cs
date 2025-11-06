using System;
using System.Linq;

using UnityEngine;
using UnityEditor;
using Unity.GraphToolkit;
using Unity.GraphToolkit.Editor;


namespace Editor.Combograph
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

        private void CheckGraphErrors(GraphLogger infos)
        {
            var startNode = GetNodes().OfType<StartComboNode>().ToList();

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

        public override void OnGraphChanged(GraphLogger graphLogger)
        {
            CheckGraphErrors(graphLogger);
        }

        
        
    }

}
