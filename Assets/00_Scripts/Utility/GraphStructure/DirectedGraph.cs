using System.Collections.Generic;
using UnityEngine;

namespace TopviewMH.Utility.Graph
{
    /// <summary>
    /// 방향 그래프를 나타내는 클래스입니다.
    /// </summary>
    public class DirectedGraph<T> where T : class
    {
        public Dictionary<string, Node<T>> AllNodesMap { get; private set; }

        public DirectedGraph()
        {
            AllNodesMap = new Dictionary<string, Node<T>>();
        }

        /// <summary>
        /// 그래프에 노드를 추가합니다.
        /// </summary>
        /// <param name="id">추가하고자 하는 노드의 id</param>
        /// <param name="data">노드에 들어갈 데이터</param>
        public void AddNode(string id, T data)
        {
            if (AllNodesMap.ContainsKey(id))
            {
                Debug.LogWarning($"[DirectedGraph] 노드 추가 실패: 이미 동일한 ID를 가진 노드가 존재합니다. ID: {id}");
                return;
            }

            Node<T> newNode = new Node<T>(id, data);

            AllNodesMap.Add(id, newNode);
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

            Node<T> nodeToDelete = AllNodesMap[id];

            // 모든 노드에서 이 노드로 향하는 엣지 제거
            foreach (var nodePair in AllNodesMap)
            {
                Node<T> node = nodePair.Value;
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
        public void AddEdge(string fromId, string toId)
        {
            if (!AllNodesMap.ContainsKey(fromId) || !AllNodesMap.ContainsKey(toId))
            {
                Debug.LogWarning($"[DirectedGraph] 엣지 추가 실패: 존재하지 않는 노드 ID입니다. FromID: {fromId}, ToID: {toId}");
                return;
            }

            Node<T> fromNode = AllNodesMap[fromId];
            Node<T> toNode = AllNodesMap[toId];

            // 이미 동일한 엣지가 있다면, 엣지를 추가하지 않음.
            foreach (var edge in fromNode.OutgoingEdges)
            {
                if (edge.To == toNode)
                {
                    Debug.LogWarning($"[DirectedGraph] 엣지 추가 실패: 이미 동일한 엣지가 존재합니다. FromID: {fromId}, ToID: {toId}");
                    return;
                }
            }

            Edge<T> newEdge = new Edge<T>(fromNode, toNode);
            fromNode.OutgoingEdges.Add(newEdge);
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

            Node<T> fromNode = AllNodesMap[fromId];
            Node<T> toNode = AllNodesMap[toId];

            fromNode.OutgoingEdges.RemoveAll(edge => edge.To == toNode);
        }
        
        /// <summary>
        /// 그래프의 모든 노드와 엣지를 삭제합니다.
        /// </summary>
        public void Clear()
        {
            foreach (var nodePair in AllNodesMap)
            {
                Node<T> node = nodePair.Value;
                node.OutgoingEdges.Clear();
            }

            AllNodesMap.Clear();
        }
    }
}
