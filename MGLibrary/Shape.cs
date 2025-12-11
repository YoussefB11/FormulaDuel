using System;
using Microsoft.Xna.Framework;

namespace MGLibrary
{
    public abstract class Shape
    {
        public Vector2 Position { get; set; }
        protected Shape(Vector2 pos) { Position = pos; }

        public abstract bool IsInside(Point p);
        public abstract bool Intersects(Shape other);
        public abstract bool IntersectsCircle(Circle circle);

        public virtual bool Intersects(Shape other, ref Vector2 collisionNormal)
            => other.IntersectsCircle((this as Circle)!, ref collisionNormal);

        public virtual bool IntersectsCircle(Circle circle, ref Vector2 collisionNormal)
            => throw new NotImplementedException();

        public static bool Intersects(Circle c1, Circle c2)
        {
            float d2 = Vector2.DistanceSquared(c1.Centre, c2.Centre);
            float r = c1.Radius + c2.Radius;
            return d2 <= r * r;
        }

        public static bool Intersects(LineSegment line, Circle circle)
        {
            Vector2 lineDir = line.End - line.Start;
            Vector2 toCircle = circle.Centre - line.Start;

            float t = Vector2.Dot(toCircle, lineDir) / Vector2.Dot(lineDir, lineDir);
            t = MathHelper.Clamp(t, 0f, 1f);

            Vector2 closestPoint = line.Start + t * lineDir;
            float distanceSquared = Vector2.DistanceSquared(closestPoint, circle.Centre);

            return distanceSquared <= circle.Radius * circle.Radius;
        }

    }
}

