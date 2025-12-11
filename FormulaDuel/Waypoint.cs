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
    // Represents a fixed point along the racing line for AI pathfinding
    public class Waypoint : ITargetable
    {
        public Vector2 TargetPosition { get; }

        // Creates a waypoint at the specified position
        public Waypoint(Vector2 position)
        {
            TargetPosition = position;
        }
    }
}
