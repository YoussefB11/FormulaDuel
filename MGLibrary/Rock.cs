using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MGLibrary;
using Microsoft.Xna.Framework;

namespace MGLibrary
{
    public class Rock : ICollidable
    {
        public Circle Circle { get; set; }

        public Rock(Circle circle)
        {
            Circle = circle;
        }

        public Shape Shape => Circle;

        public bool CollidesWith(ICollidable other) => Shape.Intersects(other.Shape);
        public bool CollidesWith(ICollidable other, ref Vector2 n) => Shape.Intersects(other.Shape, ref n);
    }

}
