using Microsoft.Xna.Framework;

namespace FormulaDuel
{
    // This bit represents a single particle with position, velocity, color, and lifetime
    public class Particle
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public Color Color;
        public float Life;
        public float MaxLife;
        public float Size;

        public Particle(Vector2 position, Vector2 velocity, Color color, float life, float size)
        {
            Position = position;
            Velocity = velocity;
            Color = color;
            Life = life;
            MaxLife = life;
            Size = size;
        }

        // Updates particle position and applies physics
        public void Update(float dt)
        {
            Position += Velocity * dt;
            Life -= dt;
            Velocity *= 0.95f; // Apply friction
        }

        // Returns whether the particle is still alive
        public bool IsAlive => Life > 0;

        // Returns the alpha value for a faed out effect
        public float Alpha => Life / MaxLife;
    }
}