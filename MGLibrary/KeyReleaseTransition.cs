using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Input;

namespace MGLibrary
{
    public class KeyReleaseTransition : IStateTransition
    {
        private bool _oldKeyState;
        public Keys Key { get; private set; }

        public KeyReleaseTransition(Keys key)
        {
            Key = key;
            _oldKeyState = Keyboard.GetState().IsKeyDown(Key);
        }

        public bool ToTransition()
        {
            if (_oldKeyState && !Keyboard.GetState().IsKeyDown(Key))
            {
                _oldKeyState = false;
                return true;
            }

            _oldKeyState = Keyboard.GetState().IsKeyDown(Key);
            return false;
        }
    }
}
