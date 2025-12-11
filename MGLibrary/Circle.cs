using Microsoft.Xna.Framework;

namespace MGLibrary
{
    public class Circle : Shape
    {
        public Vector2 Centre => Position;
        public float Radius { get; }

        public Circle(Vector2 pos, float radius) : base(pos) { Radius = radius; }

        public override bool IsInside(Point p) =>
            Vector2.DistanceSquared(new Vector2(p.X, p.Y), Centre) <= Radius * Radius;

        public override bool Intersects(Shape other) => other.IntersectsCircle(this);

        public override bool IntersectsCircle(Circle c) => Shape.Intersects(this, c);

        public override bool Intersects(Shape other, ref Vector2 collisionNormal)
            => other.IntersectsCircle(this, ref collisionNormal);

        public override bool IntersectsCircle(Circle c, ref Vector2 collisionNormal)
        {
            bool hit = Shape.Intersects(this, c);
            if (hit)
                collisionNormal = Vector2.Normalize(this.Centre - c.Centre);
            return hit;
        }
    }
}
