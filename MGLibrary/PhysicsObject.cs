using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace MGLibrary
{
    // reusable physics object
    public class PhysicsObject : GameComponent
    {
        protected float _mass;
        protected Vector2 _position;
        protected Vector2 _previousPosition;
        protected Vector2 _velocity;
        protected Vector2 _force;
        const float GRAVITY = 250f;

        public Vector2 Position
        {
            get => _position;
            protected set => _position = value;
        }

        public Vector2 Velocity
        {
            get => _velocity;
            set => _velocity = value;
        }

        public PhysicsObject(float mass, Vector2 position, Game game) : base(game)
        {
            _mass = mass;
            _position = position;
            _previousPosition = position;
            _velocity = Vector2.Zero;
            _force = Vector2.Zero;
        }

        public void ApplyImpulse(Vector2 changeInVelocity, float deltaTime)
        {
            // F = m * dv / dt
            Vector2 force = _mass * changeInVelocity / deltaTime;
            ApplyForce(force);
        }
        public void ApplyForce(Vector2 force)
        {
            _force += force;
        }

        public void ApplyGravity()
        {
            const float GRAVITY = 250f; 
            _force += new Vector2(0, GRAVITY * _mass);
        }

        public virtual void Update(float deltaTime)
        {
            _previousPosition = _position;
            // a = F/m
            Vector2 acceleration = _force / _mass;
            // v = v0 + at
            _velocity += acceleration * deltaTime;
            // s = s0 + vt
            _position += _velocity * deltaTime;
            // Reset force for next frame
            _force = Vector2.Zero;
        }

        public void RevertToPreviousPosition()
        {
            _position = _previousPosition;
        }
    }
}
