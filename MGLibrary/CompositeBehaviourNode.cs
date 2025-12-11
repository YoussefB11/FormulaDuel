using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGLibrary
{
    public abstract class CompositeBehaviourNode : BehaviourNode
    {
        protected List<BehaviourNode> _children = new List<BehaviourNode>();

        public void AddChild(BehaviourNode node)
        {
            _children.Add(node);
        }

        public void RemoveChild(BehaviourNode node)
        {
            _children.Remove(node);
        }

        public void ClearChildren()
        {
            _children.Clear();
        }
    }

}
