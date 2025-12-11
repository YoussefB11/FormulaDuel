using MGLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace FormulaDuel
{
    // Wrapper class that makes the player car targetable by AI behaviors
    public class PlayerTarget : ITargetable
    {
        private Car _player;

        public PlayerTarget(Car player)
        {
            _player = player;
        }

        // Returns the current position of the player car
        public Vector2 TargetPosition => _player.Position;
    }
}
