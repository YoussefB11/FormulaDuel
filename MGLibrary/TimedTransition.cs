using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MGLibrary
{
    public class TimedTransition : IStateTransition
    {
        private readonly Timer _timer;

        public TimedTransition(Timer timer)
        {
            _timer = timer;
        }

        public bool ToTransition()
        {
            return _timer.TimeRemaining <= 0f;
        }
    }
}
