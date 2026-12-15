#region

using Runtime.Configs.Levels;
using Runtime.Gameplay.Features.AbilitiesFeature;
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
        private readonly PermanentAbilitiesRunner _permanentAbilitiesRunner;

<<<<<<< Updated upstream
        public WaitingForGameStartState(PreparationTiggerService preparationTiggerService, DefensiveBuildingFactory defensiveBuildingFactory,
            DefensiveBuildingConfig defensiveBuildingConfig)
=======
        public WaitingForGameStartState(PreparationTriggerService preparationTriggerService, DefensiveBuildingFactory defensiveBuildingFactory,
            DefensiveBuildingConfig defensiveBuildingConfig, PermanentAbilitiesRunner permanentAbilitiesRunner)
>>>>>>> Stashed changes
        {
            _preparationTiggerService = preparationTiggerService;
            _defensiveBuildingFactory = defensiveBuildingFactory;
            _defensiveBuildingConfig = defensiveBuildingConfig;
            _permanentAbilitiesRunner = permanentAbilitiesRunner;
        }

        public override void Enter()
        {
            base.Enter();

            _defensiveBuildingFactory.CreateAt(_defensiveBuildingConfig);
<<<<<<< Updated upstream
            _preparationTiggerService.Trigger();
=======
            _preparationTriggerService.StartPreparationState();

            _permanentAbilitiesRunner.Start();
>>>>>>> Stashed changes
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