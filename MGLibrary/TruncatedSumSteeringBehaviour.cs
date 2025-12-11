using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using System.Collections.Generic;


namespace MGLibrary
{
    public class TruncatedSumSteeringBehaviour : SteeringBehaviour
    {
        private readonly List<SteeringBehaviour> _behaviours;
        private readonly float _maxForce;

        public TruncatedSumSteeringBehaviour(List<SteeringBehaviour> behaviours, float maxForce)
        {
            _behaviours = behaviours;
            _maxForce = maxForce;
        }

        public override Vector2 CalculateSteeringForce(Agent agent)
        {
            Vector2 totalForce = Vector2.Zero;
            foreach (SteeringBehaviour behaviour in _behaviours)
            {
                totalForce += behaviour.CalculateSteeringForce(agent);
            }

            if (totalForce.LengthSquared() > _maxForce)
            {
                totalForce = Vector2.Normalize(totalForce) * _maxForce;
            }

            return totalForce;
        }
    }
}
