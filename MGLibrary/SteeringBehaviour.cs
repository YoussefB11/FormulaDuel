using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
namespace MGLibrary
{
    public abstract class SteeringBehaviour
    {
        public abstract Vector2 CalculateSteeringForce(Agent agent);
    }
}
