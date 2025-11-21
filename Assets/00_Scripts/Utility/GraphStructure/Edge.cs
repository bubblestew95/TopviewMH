using UnityEngine;

namespace TopviewMH.Utility.Graph
{
    public class Edge <TNodeData, TEdgeData> where TNodeData : class
    {
        public Node<TNodeData, TEdgeData> From { get; private set; }
        public Node<TNodeData, TEdgeData> To { get; private set; }
        public TEdgeData Data { get; private set; }

        public Edge(Node<TNodeData, TEdgeData> from, Node<TNodeData, TEdgeData> to, TEdgeData data)
        {
            From = from;
            To = to;
            Data = data;
        }
    }
}
