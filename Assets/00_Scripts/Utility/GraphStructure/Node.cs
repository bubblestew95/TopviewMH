using System.Collections;
using System.Collections.Generic;

using UnityEngine;

namespace TopviewMH.Utility.Graph
{
    /// <summary>
    /// 노드를 표현하는 제네릭 클래스입니다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Node<T> where T : class
    {
        public string Id { get; private set; }

        /// <summary>
        /// 노드의 데이터입니다.
        /// </summary>
        public T Data { get; private set; }

        /// <summary>
        /// 노드에 연결된 이웃 노드들의 리스트입니다.
        /// </summary>
        public List<Edge<T>> OutgoingEdges { get; private set; }

        /// <summary>
        /// Node 클래스의 생성자입니다.
        /// </summary>
        /// <param name="data">노드의 데이터</param>
        public Node(string id, T data)
        {
            Id = id;
            Data = data;
            OutgoingEdges = new List<Edge<T>>();
        }
    }
}
