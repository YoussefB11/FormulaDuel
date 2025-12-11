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
    public class Car
    {
        public Vector2 Position;
        public Vector2 Size;
        public Color Color;
        public float Rotation = 0f;
        public float MoveSpeed = 150f;

        // Smooth movement properties
        public float CurrentSpeed = 0f;
        public float Acceleration = 300f;
        public float Deceleration = 400f;
        public float RotationSpeed = 5f;

        public Car(Vector2 position, Color color)
        {
            Position = position;
            Color = color;
            Size = new Vector2(40, 20);
        }

        // Updates car position based on keyboard input with smooth acceleration/deceleration
        public void Update(GameTime gameTime, KeyboardState keyboard, Rectangle trackBounds)
        {
            Vector2 input = Vector2.Zero;
            if (keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A)) input.X -= 1f;
            if (keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D)) input.X += 1f;
            if (keyboard.IsKeyDown(Keys.Up) || keyboard.IsKeyDown(Keys.W)) input.Y -= 1f;
            if (keyboard.IsKeyDown(Keys.Down) || keyboard.IsKeyDown(Keys.S)) input.Y += 1f;

            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (input.LengthSquared() > 0f)
            {
                input.Normalize();

                // Accelerate toward target speed
                if (CurrentSpeed < MoveSpeed)
                {
                    CurrentSpeed += Acceleration * dt;
                    if (CurrentSpeed > MoveSpeed) CurrentSpeed = MoveSpeed;
                }
                // Decelerate when going too fast for example when going from the track to the grass
                else if (CurrentSpeed > MoveSpeed)
                {
                    CurrentSpeed -= Deceleration * dt;
                    if (CurrentSpeed < MoveSpeed) CurrentSpeed = MoveSpeed;
                }

                Position += input * CurrentSpeed * dt;
            }
            else
            {
                // Deaccellerate when user has no input going
                CurrentSpeed -= Deceleration * dt;
                if (CurrentSpeed < 0f) CurrentSpeed = 0f;
            }

            // Keep car within track bounds
            float halfW = Size.X / 2f;
            float halfH = Size.Y / 2f;
            float minX = trackBounds.Left + halfW;
            float maxX = trackBounds.Right - halfW;
            float minY = trackBounds.Top + halfH;
            float maxY = trackBounds.Bottom - halfH;
            Position = new Vector2(
                MathHelper.Clamp(Position.X, minX, maxX),
                MathHelper.Clamp(Position.Y, minY, maxY)
            );
        }

        // Returns the bounding rectangle for collision detection
        public Rectangle GetBounds()
        {
            return new Rectangle(
                (int)(Position.X - Size.X / 2f),
                (int)(Position.Y - Size.Y / 2f),
                (int)Size.X,
                (int)Size.Y
            );
        }

        // Draws the car using either a sprite or a colored rectangle, it only draws them using sprites now but during the code I didn't have sprites for all cars
        public void Draw(SpriteBatch spriteBatch, Texture2D pixel, Texture2D sprite = null)
        {
            if (sprite != null)
            {
                Vector2 origin = new Vector2(sprite.Width / 2f, sprite.Height / 2f);
                spriteBatch.Draw(
                    sprite,
                    Position,
                    null,
                    Color.White,
                    Rotation,
                    origin,
                    0.6f,
                    SpriteEffects.None,
                    0f
                );
            }
            else
            {
                Rectangle sourceRect = new Rectangle(0, 0, 1, 1);
                Vector2 origin = new Vector2(0.5f, 0.5f);
                spriteBatch.Draw(
                    pixel,
                    Position,
                    sourceRect,
                    Color,
                    Rotation,
                    origin,
                    Size,
                    SpriteEffects.None,
                    0f
                );
            }
        }
    }
}