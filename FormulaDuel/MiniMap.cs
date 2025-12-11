using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace FormulaDuel
{
    public class Minimap
    {
        private Rectangle _displayArea;
        private Rectangle _worldBounds;
        private Texture2D _pixel;
        private Texture2D _trackTexture;

        public Minimap(Rectangle displayArea, Rectangle worldBounds, Texture2D pixel, Texture2D trackTexture = null)
        {
            _displayArea = displayArea;
            _worldBounds = worldBounds;
            _pixel = pixel;
            _trackTexture = trackTexture;
        }

        // Converts world coordinates to minimap screen coordinates
        private Vector2 WorldToMinimap(Vector2 worldPos)
        {
            float xPercent = (worldPos.X - _worldBounds.X) / _worldBounds.Width;
            float yPercent = (worldPos.Y - _worldBounds.Y) / _worldBounds.Height;

            return new Vector2(
                _displayArea.X + (xPercent * _displayArea.Width),
                _displayArea.Y + (yPercent * _displayArea.Height)
            );
        }

        // Draws the minimap with all objects
        public void Draw(SpriteBatch sb, List<(Vector2 position, Color color, string label)> objects, SpriteFont font)
        {
            // Draw background
            sb.Draw(_pixel, _displayArea, new Color(0, 0, 0, 180));

            // Draw track texture 
            if (_trackTexture != null)
            {
                sb.Draw(_trackTexture, _displayArea, Color.White * 0.5f);
            }

            // Draw border
            DrawBorder(sb, _displayArea, Color.White, 2);

            // Draw all objects like cars etc
            foreach (var obj in objects)
            {
                Vector2 minimapPos = WorldToMinimap(obj.position);

                // Draw position dot
                Rectangle dot = new Rectangle(
                    (int)minimapPos.X - 3,
                    (int)minimapPos.Y - 3,
                    6, 6
                );
                sb.Draw(_pixel, dot, obj.color);

                // Draw label
                if (!string.IsNullOrEmpty(obj.label) && font != null)
                {
                    Vector2 labelSize = font.MeasureString(obj.label);
                    Vector2 labelPos = new Vector2(minimapPos.X - labelSize.X / 2f, minimapPos.Y + 8);
                    sb.DrawString(font, obj.label, labelPos, obj.color, 0f, Vector2.Zero, 0.5f, SpriteEffects.None, 0f);
                }
            }
        }

        // Draws a border around a rectangle
        private void DrawBorder(SpriteBatch sb, Rectangle rect, Color color, int thickness)
        {
            sb.Draw(_pixel, new Rectangle(rect.X, rect.Y, rect.Width, thickness), color);
            sb.Draw(_pixel, new Rectangle(rect.X, rect.Bottom - thickness, rect.Width, thickness), color);
            sb.Draw(_pixel, new Rectangle(rect.X, rect.Y, thickness, rect.Height), color);
            sb.Draw(_pixel, new Rectangle(rect.Right - thickness, rect.Y, thickness, rect.Height), color);
        }
    }
}