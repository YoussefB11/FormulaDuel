using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MGLibrary;
using Microsoft.Xna.Framework;

namespace MGLibrary
{
    public class EvadeBehaviour : SteeringBehaviour
    {
        private readonly ITargetable _threat;
        private readonly float _maxPrediction;

        public EvadeBehaviour(ITargetable threat, float maxPrediction = 0.9f)
        {
            _threat = threat;
            _maxPrediction = maxPrediction;
        }

        public override Vector2 CalculateSteeringForce(Agent agent)
        {
            Vector2 threatPoint = _threat.TargetPosition;

            if (_threat is Agent ta)
            {
                float speed = agent.Velocity.Length();
                float distance = Vector2.Distance(agent.Position, ta.Position);
                float prediction = (speed <= 1e-3f) ? _maxPrediction : MathHelper.Clamp(distance / (speed + ta.Velocity.Length()), 0f, _maxPrediction);
                threatPoint = ta.Position + ta.Velocity * prediction;
            }

            Vector2 desired = agent.Position - threatPoint;
            if (desired.LengthSquared() > 0f)
            {
                desired.Normalize();
                desired *= agent.MaxSpeed;
            }
            return desired - agent.Velocity;
        }
    }
}
