using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGLibrary
{
    public class Timer
    {
        private readonly float _totalTime;
        public float TimeRemaining { get; private set; }

        public Timer(float time)
        {
            _totalTime = time;
            TimeRemaining = 0f;
        }

        public void Start() => TimeRemaining = _totalTime;

        public void Update(float seconds)
        {
            if (TimeRemaining > 0f)
            {
                TimeRemaining -= seconds;
                if (TimeRemaining < 0f) TimeRemaining = 0f;
            }
        }
    }
}
