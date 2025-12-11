using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace FormulaDuel
{
    public class ParticleSystem
    {
        private List<Particle> _particles = new List<Particle>();
        private Random _random = new Random();
        private Texture2D _pixel;

        public int ParticleCount => _particles.Count;

        public ParticleSystem(Texture2D pixel)
        {
            _pixel = pixel;
        }

        public void EmitSmoke(Vector2 position, Vector2 carVelocity, Color baseColor, int count = 2)
        {
            for (int i = 0; i < count; i++)
            {
                // Add random spread and inverse car velocity for trailing effect
                Vector2 velocity = new Vector2(
                    _random.Next(-30, 30) - carVelocity.X * 0.3f,
                    _random.Next(-30, 30) - carVelocity.Y * 0.3f
                );

                float life = 0.5f + (float)_random.NextDouble() * 0.3f;
                float size = 4f + (float)_random.NextDouble() * 4f;

                _particles.Add(new Particle(position, velocity, baseColor, life, size));
            }
        }

        // Updates all particles and removes dead ones
        public void Update(float dt)
        {
            for (int i = _particles.Count - 1; i >= 0; i--)
            {
                _particles[i].Update(dt);
                if (!_particles[i].IsAlive)
                {
                    _particles.RemoveAt(i);
                }
            }
        }

        // Draws all active particles with fade out effect
        public void Draw(SpriteBatch sb)
        {
            foreach (var particle in _particles)
            {
                Color fadeColor = particle.Color * particle.Alpha;
                Rectangle rect = new Rectangle(
                    (int)(particle.Position.X - particle.Size / 2),
                    (int)(particle.Position.Y - particle.Size / 2),
                    (int)particle.Size,
                    (int)particle.Size
                );
                sb.Draw(_pixel, rect, fadeColor);
            }
        }

        // Removes all particles from the system
        public void Clear()
        {
            _particles.Clear();
        }
    }
}