using Microsoft.Xna.Framework;
using System.Collections.Generic;
using MGLibrary;

namespace MGLibrary
{
    public class AvoidCollidableWithWhiskersBehaviour : SteeringBehaviour
    {
        private readonly IList<ICollidable> _collidables;
        private readonly List<Vector2> _whiskers;

        public AvoidCollidableWithWhiskersBehaviour(IList<ICollidable> collidables, List<Vector2> whiskers)
        {
            _collidables = collidables;
            _whiskers = whiskers;
        }

        public override Vector2 CalculateSteeringForce(Agent agent)
        {
            Vector2 force = Vector2.Zero;

            foreach (var c in _collidables)
            {
                if (c.Shape is Circle circle)
                {
                    foreach (var w in _whiskers)
                    {
                        // rotate whisker to world space
                        Vector2 rw = Vector2.Transform(w, Matrix.CreateRotationZ(agent.Heading));
                        var seg = new LineSegment(agent.Position, agent.Position + rw);

                        if (Shape.Intersects(seg, circle))
                        {
                            // for now just flee from the circle centre
                            // a better approach would be to calculate a point on the circle perimeter
                            Vector2 desired = agent.Position - circle.Centre;
                            if (desired.LengthSquared() > 0f)
                            {
                                desired.Normalize();
                                desired *= agent.MaxSpeed;
                                force += desired - agent.Velocity;
                            }
                        }
                    }
                }
            }

            return force;
        }
    }
}
