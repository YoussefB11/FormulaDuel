using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGLibrary
{
    public class SparseGraph<TNode, TEdge>
    {
        private Dictionary<TNode, List<(TEdge edge, TNode node)>> _adjacency = new();

        public IEnumerable<TNode> Nodes => _adjacency.Keys;

        public void AddNode(TNode node)
        {
            if (!_adjacency.ContainsKey(node))
                _adjacency[node] = new List<(TEdge, TNode)>();
        }

        public void AddEdge(TNode from, TEdge edge, TNode to)
        {
            AddNode(from);
            AddNode(to);
            _adjacency[from].Add((edge, to));
        }

        public IEnumerable<(TEdge edge, TNode target)> GetEdges(TNode node)
        {
            if (_adjacency.TryGetValue(node, out var list))
                return list;
            return Array.Empty<(TEdge, TNode)>();
        }
    }

}
