#region

using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class PreparationState : State, IUpdatableState
    {
        private readonly PreparationTiggerService _preparationTiggerService;
        private readonly MinesPlacementSystem _minesPlacementSystem;

        public PreparationState(PreparationTiggerService preparationTiggerService, MinesPlacementSystem minesPlacementSystem)
        {
            _preparationTiggerService = preparationTiggerService;
            _minesPlacementSystem = minesPlacementSystem;
        }

        public override void Enter()
        {
            base.Enter();

            _preparationTiggerService.Trigger();
        }

        public void Update(float deltaTime)
        {
            _preparationTiggerService.Update(deltaTime);
            _minesPlacementSystem.Update(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();

            _preparationTiggerService.Reset();
        }
    }
}