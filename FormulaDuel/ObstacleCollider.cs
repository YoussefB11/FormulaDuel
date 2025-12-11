using MGLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace FormulaDuel
{
    // Wraps a rectangle obstacle as a circular collider for the AI avoidance system
    public class ObstacleCollider : ICollidable
    {
        public Shape Shape { get; }

        // Creates a circular collider from a rectangular obstacle
        public ObstacleCollider(Rectangle rect)
        {
            var centre = new Vector2(rect.Center.X, rect.Center.Y);

            float halfW = rect.Width / 2f;
            float halfH = rect.Height / 2f;
            float radius = MathF.Sqrt(halfW * halfW + halfH * halfH);

            Shape = new Circle(centre, radius);
        }

        public bool CollidesWith(ICollidable other)
        {
            Vector2 normal = Vector2.Zero;
            return CollidesWith(other, ref normal);
        }

        public bool CollidesWith(ICollidable other, ref Vector2 collisionNormal)
        {
            if (Shape is Circle c1 && other.Shape is Circle c2)
            {
                bool hit = Shape.Intersects(c1, c2);
                if (hit)
                {
                    collisionNormal = Vector2.Normalize(c2.Centre - c1.Centre);
                }
                return hit;
            }

            return Shape.Intersects(other.Shape, ref collisionNormal);
        }
    }
}
