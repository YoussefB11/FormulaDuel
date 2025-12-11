using MGLibrary;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace FormulaDuel
{
    public class BossAIBehaviour : SteeringBehaviour
    {
        private PathFollowingBehaviour _pathBehaviour;
        private SeekBehaviour _seekBehaviour;

        public BossAIMode CurrentMode { get; set; } = BossAIMode.Racing;

        public BossAIBehaviour(List<ITargetable> racingPath, ITargetable player, float arriveThreshold = 35f)
        {
            _pathBehaviour = new PathFollowingBehaviour(racingPath, arriveThreshold);
            _seekBehaviour = new SeekBehaviour(player);
        }


        public override Vector2 CalculateSteeringForce(Agent agent)
        {
            switch (CurrentMode)
            {
                case BossAIMode.Racing:
                    // Follow racing line
                    return _pathBehaviour.CalculateSteeringForce(agent);

                case BossAIMode.Aggressive:
                    // Blend seeking player with path following
                    Vector2 chaseForce = _seekBehaviour.CalculateSteeringForce(agent);
                    Vector2 pathForce = _pathBehaviour.CalculateSteeringForce(agent);
                    return (chaseForce * 0.3f) + (pathForce * 0.7f);

                case BossAIMode.Defensive:
                    // Stay on racing line
                    return _pathBehaviour.CalculateSteeringForce(agent);

                default:
                    return _pathBehaviour.CalculateSteeringForce(agent);
            }
        }
    }

    // Defines the different AI behavioral modes
    public enum BossAIMode
    {
        Racing,
        Aggressive,
        Defensive
    }
}