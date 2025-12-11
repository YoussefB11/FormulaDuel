using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace MGLibrary
{
    public class FleeBehaviour : SteeringBehaviour
    {
        private ITargetable _target;

        public FleeBehaviour(ITargetable target)
        {
            _target = target;
        }

        public override Vector2 CalculateSteeringForce(Agent agent)
        {
            Vector2 desiredVelocity = agent.Position - _target.TargetPosition;
            desiredVelocity.Normalize();
            desiredVelocity *= agent.MaxSpeed;

            return desiredVelocity - agent.Velocity;
        }
    }

}
