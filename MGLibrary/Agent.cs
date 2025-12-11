using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using MGLibrary;

namespace MGLibrary
{
    public class Agent : GameComponent, ITargetable
    {
        private SteeringBehaviour _behaviour;
        private PhysicsObject _physicsObject;

        public float MaxSpeed = 200f;
        public Vector2 Position => _physicsObject.Position;
        public Vector2 Velocity => _physicsObject.Velocity;

        public Vector2 TargetPosition => Position;
        public float Heading { get; set; }

        public Agent(Vector2 position, float heading, SteeringBehaviour behaviour, Game game)
            : base(game)
        {
            _behaviour = behaviour;
            _physicsObject = new PhysicsObject(1f, position, game); 
            Heading = heading;
        }

        public override void Update(GameTime gameTime)
        {
            Vector2 steeringForce = _behaviour.CalculateSteeringForce(this);
            _physicsObject.ApplyForce(steeringForce);
            _physicsObject.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

            Vector2 v = _physicsObject.Velocity;
            if (v.LengthSquared() > 0f)
            {
                v.Normalize();
                Heading = (float)System.Math.Atan2(v.Y, v.X) + MathHelper.PiOver2;
            }

            base.Update(gameTime);
        }
    }
}
