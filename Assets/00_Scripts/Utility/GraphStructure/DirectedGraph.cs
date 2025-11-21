using System.Collections.Generic;
using UnityEngine;

namespace TopviewMH.Utility.Graph
{
    /// <typeparam name="TNodeData">각 노드의 데이터 타입</typeparam>
    /// <typeparam name="TEdgeData">각 엣지의 데이터 타입</typeparam>
    public class DirectedGraph<TNodeData, TEdgeData> where TNodeData : class
    {
        public Dictionary<string, Node<TNodeData, TEdgeData>> AllNodesMap { get; private set; }

        public DirectedGraph()
        {
            AllNodesMap = new Dictionary<string, Node<TNodeData, TEdgeData>>();
        }

        /// <summary>
        /// 그래프에 노드를 추가합니다.
        /// 만약 중복되는 id의 노드가 이미 그래프 내에 있다면, 추가하지 않는다.
        /// </summary>
        /// <param name="id">추가하고자 하는 노드의 id</param>
        /// <param name="data">노드에 들어갈 데이터</param>
        /// <returns>성공 시 True.</returns>
        public bool AddNode(string id, TNodeData data)
        {
            if (AllNodesMap.ContainsKey(id))
            {
                Debug.LogWarning($"[DirectedGraph] 노드 추가 실패: 이미 동일한 ID를 가진 노드가 존재합니다. ID: {id}");
                return false;
            }

            Node<TNodeData, TEdgeData> newNode = new Node<TNodeData, TEdgeData>(id, data);

            AllNodesMap.Add(id, newNode);

            return true;
        }

        /// <summary>
        /// 그래프에서 특정 ID를 가진 노드를 삭제합니다.
        /// </summary>
        /// <param name="id">삭제하고자 하는 노드의 id</param>
        public void DeleteNode(string id)
        {
            if (!AllNodesMap.ContainsKey(id))
            {
                Debug.LogWarning($"[DirectedGraph] 노드 삭제 실패: 해당 ID를 가진 노드가 존재하지 않습니다. ID: {id}");
                return;
            }

            Node<TNodeData, TEdgeData> nodeToDelete = AllNodesMap[id];

            // 모든 노드에서 이 노드로 향하는 엣지 제거
            foreach (var nodePair in AllNodesMap)
            {
                Node<TNodeData, TEdgeData> node = nodePair.Value;
                node.OutgoingEdges.RemoveAll(edge => edge.To == nodeToDelete);
            }

            // 노드 자체 제거
            AllNodesMap.Remove(id);
        }

        /// <summary>
        /// 그래프에 엣지를 추가합니다.
        /// </summary>
        /// <param name="fromId">엣지의 출발점</param>
        /// <param name="toId">엣지의 목적점</param>
        /// <param name="data">엣지에 들어갈 데이터</param>
        public void AddEdge(string fromId, string toId, TEdgeData data)
        {
            if (!AllNodesMap.ContainsKey(fromId) || !AllNodesMap.ContainsKey(toId))
            {
                Debug.LogWarning($"[DirectedGraph] 엣지 추가 실패: 존재하지 않는 노드 ID입니다. FromID: {fromId}, ToID: {toId}");
                return;
            }

            Node<TNodeData, TEdgeData> fromNode = AllNodesMap[fromId];
            Node<TNodeData, TEdgeData> toNode = AllNodesMap[toId];

            // 이미 동일한 엣지가 있다면, 엣지를 추가하지 않음.
            foreach (var edge in fromNode.OutgoingEdges)
            {
                if (edge.To == toNode)
                {
                    Debug.LogWarning($"[DirectedGraph] 엣지 추가 실패: 이미 동일한 엣지가 존재합니다. FromID: {fromId}, ToID: {toId}");
                    return;
                }
            }

            Edge<TNodeData, TEdgeData> newEdge = new Edge<TNodeData, TEdgeData>(fromNode, toNode, data);
            fromNode.OutgoingEdges.Add(newEdge);
        }

        /// <summary>
        /// 그래프에 엣지를 추가합니다. 엣지 데이터에는 default 값이 들어갑니다.
        /// </summary>
        /// <param name="fromId">엣지의 출발점</param>
        /// <param name="toId">엣지의 목적점</param>
        public void AddEdge(string fromId, string toId)
        {
            AddEdge(fromId, toId, default(TEdgeData));
        }

        /// <summary>
        /// 그래프에서 특정 엣지를 삭제합니다.
        /// </summary>
        /// <param name="fromId">엣지의 출발점</param>
        /// <param name="toId">엣지의 도착점</param>
        public void DeleteEdge(string fromId, string toId)
        {
            if (!AllNodesMap.ContainsKey(fromId) || !AllNodesMap.ContainsKey(toId))
            {
                Debug.LogWarning($"[DirectedGraph] 엣지 삭제 실패: 존재하지 않는 노드 ID입니다. FromID: {fromId}, ToID: {toId}");
                return;
            }

            Node<TNodeData, TEdgeData> fromNode = AllNodesMap[fromId];
            Node<TNodeData, TEdgeData> toNode = AllNodesMap[toId];

            fromNode.OutgoingEdges.RemoveAll(edge => edge.To == toNode);
        }
        
        /// <summary>
        /// 그래프의 모든 노드와 엣지를 삭제합니다.
        /// </summary>
        public void Clear()
        {
            foreach (var nodePair in AllNodesMap)
            {
                Node<TNodeData, TEdgeData> node = nodePair.Value;
                node.OutgoingEdges.Clear();
            }

            AllNodesMap.Clear();
        }
    }
}
