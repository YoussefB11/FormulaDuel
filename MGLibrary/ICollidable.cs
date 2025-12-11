using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace MGLibrary
{
    public interface ICollidable
    {
        Shape Shape { get; }
        bool CollidesWith(ICollidable other);
        bool CollidesWith(ICollidable other, ref Vector2 collisionNormal);
    }
}

