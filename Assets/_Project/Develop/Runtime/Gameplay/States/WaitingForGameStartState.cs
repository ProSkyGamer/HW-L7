#region

using Runtime.Configs.Levels;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class WaitingForGameStartState : State, IUpdatableState
    {
        private readonly PreparationTiggerService _preparationTiggerService;
        private readonly DefensiveBuildingFactory _defensiveBuildingFactory;
        private readonly DefensiveBuildingConfig _defensiveBuildingConfig;

        public WaitingForGameStartState(PreparationTiggerService preparationTiggerService, DefensiveBuildingFactory defensiveBuildingFactory,
            DefensiveBuildingConfig defensiveBuildingConfig)
        {
            _preparationTiggerService = preparationTiggerService;
            _defensiveBuildingFactory = defensiveBuildingFactory;
            _defensiveBuildingConfig = defensiveBuildingConfig;
        }

        public override void Enter()
        {
            base.Enter();

            _defensiveBuildingFactory.CreateAt(_defensiveBuildingConfig);
            _preparationTiggerService.Trigger();
        }

        public void Update(float deltaTime)
        {
            _preparationTiggerService.Update(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();

            _preparationTiggerService.Reset();
        }
    }
}