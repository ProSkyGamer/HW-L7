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
        private readonly PreparationTriggerService _preparationTriggerService;
        private readonly DefensiveBuildingFactory _defensiveBuildingFactory;
        private readonly DefensiveBuildingConfig _defensiveBuildingConfig;

        public WaitingForGameStartState(PreparationTriggerService preparationTriggerService, DefensiveBuildingFactory defensiveBuildingFactory,
            DefensiveBuildingConfig defensiveBuildingConfig)
        {
            _preparationTriggerService = preparationTriggerService;
            _defensiveBuildingFactory = defensiveBuildingFactory;
            _defensiveBuildingConfig = defensiveBuildingConfig;
        }

        public override void Enter()
        {
            base.Enter();

            _defensiveBuildingFactory.CreateAt(_defensiveBuildingConfig);
            _preparationTriggerService.StartPreparationState();
        }

        public void Update(float deltaTime)
        {
        }

        public override void Exit()
        {
            base.Exit();

            _preparationTriggerService.Reset();
        }
    }
}