#region

using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class PreparationState : State, IUpdatableState
    {
        private readonly PreparationTriggerService _preparationTriggerService;
        private readonly MinesPlacementSystem _minesPlacementSystem;

        public PreparationState(PreparationTriggerService preparationTriggerService, MinesPlacementSystem minesPlacementSystem)
        {
            _preparationTriggerService = preparationTriggerService;
            _minesPlacementSystem = minesPlacementSystem;
        }

        public override void Enter()
        {
            base.Enter();

            _minesPlacementSystem.SwitchCanBeActivated(true);
            _preparationTriggerService.StartPreparationState();
        }

        public void Update(float deltaTime)
        {
            _minesPlacementSystem.Update(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();

            _preparationTriggerService.Reset();
            _minesPlacementSystem.SwitchCanBeActivated(false);
        }
    }
}