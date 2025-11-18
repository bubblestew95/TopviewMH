using UnityEngine;

namespace TopviewMH.Utility.Graph
{
    public class Edge <T> where T : class
    {
        public Node<T> From { get; private set; }
        public Node<T> To { get; private set; }

        public Edge(Node<T> from, Node<T> to)
        {
            From = from;
            To = to;
        }
    }
}
