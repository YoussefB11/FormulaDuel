using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace MGLibrary
{
    public class SeekBehaviour : SteeringBehaviour
    {
        private ITargetable _target;

        public SeekBehaviour(ITargetable target)
        {
            _target = target;
        }

        public override Vector2 CalculateSteeringForce(Agent agent)
        {
            Vector2 desiredVelocity = _target.TargetPosition - agent.Position;
            desiredVelocity.Normalize();
            desiredVelocity *= agent.MaxSpeed;
            return desiredVelocity - agent.Velocity;
        }

        public ITargetable TargetPosition
        {
            get => _target;
            set => _target = value;
        }
    }
}
