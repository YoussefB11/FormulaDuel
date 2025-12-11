using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;  

namespace MGLibrary
{
    public class PathFollowingBehaviour : SteeringBehaviour
    {
        private readonly List<ITargetable> _pathPoints;
        private readonly float _arriveThreshold;
        private int _currentTargetIndex;
        private readonly SeekBehaviour _seekBehaviour;

        public PathFollowingBehaviour(List<ITargetable> pathPoints, float arriveThreshold = 40f)
        {
            _pathPoints = pathPoints;
            _arriveThreshold = arriveThreshold;
            _currentTargetIndex = 0;
            _seekBehaviour = new SeekBehaviour(_pathPoints[_currentTargetIndex]);
        }

        public override Vector2 CalculateSteeringForce(Agent agent)
        {
            float distanceToTarget = Vector2.Distance(agent.Position, _pathPoints[_currentTargetIndex].TargetPosition);
            if (distanceToTarget < _arriveThreshold)
            {
                _currentTargetIndex++;
                if (_currentTargetIndex >= _pathPoints.Count) _currentTargetIndex = 0; // loop back to start
                _seekBehaviour.TargetPosition = _pathPoints[_currentTargetIndex];
            }
            return _seekBehaviour.CalculateSteeringForce(agent);
        }
    }

}
