using System.Linq;
using System.Collections.Generic;
using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;

using TopviewMH.Skill;
using TopviewMH.Input;

namespace TopviewMH.Editor.Combograph
{
    [ScriptedImporter(1, ComboGraph.AssetExtension)]
    public class ComboGraphAssetImport : ScriptedImporter
    {
        private ComboGraphData _comboGraphData = null;

        private Queue<ContextNode> _bfsQueue = new Queue<ContextNode>();

        public override void OnImportAsset(AssetImportContext ctx)
        {
            var graph = GraphDatabase.LoadGraphForImporter<ComboGraph>(ctx.assetPath);
            
            if(graph == null)
            {
                Debug.LogError($"Failed to load combo graph editor : {ctx.assetPath}");
                return;
            }

            CompileGraph(graph);
        }

        /// <summary>
        /// 콤보 그래프의 내용을 콤보 데이터로 가공하여 저장합니다.
        /// </summary>
        /// <param name="graph"></param>
        private void CompileGraph(ComboGraph graph)
        {
            // 시작 노드에서 콤보 그래프 데이터를 담을 SO를 가져온다.
            var startNode = graph.GetNodes().OfType<StartNode>().FirstOrDefault();
            if(startNode == null)
            {
                return;
            }

            startNode.GetNodeOptionByName(StartNode.comboDataOptionId).TryGetValue(out ScriptableObject data);
            _comboGraphData = data as ComboGraphData;
            if(_comboGraphData == null)
            {
                Debug.LogWarning("Scriptable Object in Start Node is not a type of ComboGraphData!");
                return;
            }

            // 그래프를 갱신하기 이전, 그래프 데이터를 초기화시킨다.
            _comboGraphData.comboGraph.Clear();

            // 그래프의 시작 노드의 ID는 start, 스킬 데이터는 없다.
            _comboGraphData.comboGraph.AddNode("start", null);

            // ContextNode 내에 있는 NextComboBlock Node 처리.
            foreach(var comboNode in startNode.blockNodes)
            {
                // 필요 입력값의 리스트를 가져옴.
                var inputList = GetInputsList(comboNode);

                // NextComboBlock Node 에는 나가는 포트가 하나밖에 없음.
                // 나가는 포트를 가져오고, 그 포트와 연결된 포트를 가져온다.
                // 연결된 포트는 곧 다음 콤보의 ContextNode의 입력 포트.
                var outputPort = comboNode.GetOutputPort(0);
                var nextComboPort = outputPort.firstConnectedPort;

                // 나가는 포트와 연결된 포트가 없으면 애초에 해당 Block Node가 있을 필요가 없음.
                // 이 분기에 들어온 것은 잘못된 경우. 경고 로그 출력.
                if(nextComboPort == null)
                {
                    Debug.LogWarning("Combo Graph : Next Combo Block Node required next combo!");
                    continue;
                }

                // 연결된 포트를 소유하고 있는 노드를 가져옴.
                var nextComboNode = nextComboPort.GetNode();
                if(nextComboNode is ContextNode nodeInstance)
                {
                    // 노드 내에 있는 콤보 이름과 스킬 데이터를 가져옴.
                    nodeInstance.GetNodeOptionByName(ComboContextNode.comboNameId).TryGetValue(out string nextComboName);
                    nodeInstance.GetNodeOptionByName(ComboContextNode.skillDataId).TryGetValue(out ScriptableObject skillData);

                    // 노드, 엣지 추가.
                    bool addNodeSuccess = _comboGraphData.comboGraph.AddNode(nextComboName, skillData as SkillData);
                    _comboGraphData.comboGraph.AddEdge("start", nextComboName, inputList);

                    // BFS 순회를 위한 Enqueue
                    // 노드 추가가 성공했을 경우, 이 노드는 새로운 노드이므로 탐색이 필요함.
                    // 노드 추가가 실패했을 경우, 그래프 내에 이미 해당 노드가 있다는 뜻. 이미 탐색하였으므로 탐색할 필요가 없으니 넘어감.
                    if(addNodeSuccess)
                    {
                        _bfsQueue.Enqueue(nodeInstance);
                    }
                }
            }

            // bfs로 그래프를 순회하며 처리한다.
            while(_bfsQueue.TryDequeue(out ContextNode nextNode))
            {
                AddDataToGraph(nextNode);
            }
        }

        /// <summary>
        /// 입력받은 콤보 블록 노드에서 설정한 입력의 리스트를 리턴.
        /// </summary>
        /// <param name="comboNode"></param>
        /// <returns></returns>
        private List<EInputTypes> GetInputsList(BlockNode comboNode)
        {
            if(comboNode.GetNodeOptionByName(NextComboBlock.inputSizeId).TryGetValue(out int inputNum))
            {
                List<EInputTypes> inputList = new List<EInputTypes>();

                for (int i = 0; i < inputNum; ++i)
                {
                    var inputTypeOption = comboNode.GetInputPortByName($"{NextComboBlock.inputTypeId}{i}");

                    if(inputTypeOption.TryGetValue(out EInputTypes inputType))
                    {
                        inputList.Add(inputType);
                    }
                }

                return inputList;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 노드에서 데이터를 추출하여 그래프에 추가함.
        /// </summary>
        /// <param name="currentNode"></param>
        private void AddDataToGraph(ContextNode currentNode)
        {
            if(currentNode == null)
            {
                Debug.LogError("ComboGraph : Context Node not valid!");
                return;
            }

            currentNode.GetNodeOptionByName(ComboContextNode.comboNameId).TryGetValue(out string currentComboName);

            // ContextNode 내에 있는 NextComboBlock Node 처리.
            foreach(var comboNode in currentNode.blockNodes)
            {
                // 필요 입력값의 리스트를 가져옴.
                var inputList = GetInputsList(comboNode);

                // NextComboBlock Node 에는 나가는 포트가 하나밖에 없음.
                // 나가는 포트를 가져오고, 그 포트와 연결된 포트를 가져온다.
                // 연결된 포트는 곧 다음 콤보의 ContextNode의 입력 포트.
                var outputPort = comboNode.GetOutputPort(0);
                var nextComboPort = outputPort.firstConnectedPort;

                // 나가는 포트와 연결된 포트가 없으면 애초에 해당 Block Node가 있을 필요가 없음.
                // 이 분기에 들어온 것은 잘못된 경우. 경고 로그 출력.
                if(nextComboPort == null)
                {
                    Debug.LogWarning("Combo Graph : Next Combo Block Node required next combo!");
                    return;
                }

                // 연결된 포트를 소유하고 있는 노드를 가져옴.
                var nextComboNode = nextComboPort.GetNode();
                if(nextComboNode is ContextNode nodeInstance)
                {
                    // 노드 내에 있는 콤보 이름과 스킬 데이터를 가져옴.
                    nodeInstance.GetNodeOptionByName(ComboContextNode.comboNameId).TryGetValue(out string nextComboName);
                    nodeInstance.GetNodeOptionByName(ComboContextNode.skillDataId).TryGetValue(out ScriptableObject skillData);

                    // 노드, 엣지 추가.
                    bool addNodeSuccess = _comboGraphData.comboGraph.AddNode(nextComboName, skillData as SkillData);
                    _comboGraphData.comboGraph.AddEdge(currentComboName, nextComboName, inputList);

                    // BFS 순회를 위한 Enqueue
                    // 노드 추가가 성공했을 경우, 이 노드는 새로운 노드이므로 탐색이 필요함.
                    // 노드 추가가 실패했을 경우, 그래프 내에 이미 해당 노드가 있다는 뜻. 탐색할 필요가 없으니 넘어감.
                    if(addNodeSuccess)
                    {
                        _bfsQueue.Enqueue(nodeInstance);
                    }
                }
            }
        }
    }
}
