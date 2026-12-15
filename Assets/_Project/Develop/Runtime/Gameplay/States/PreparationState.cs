#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Gameplay.Features.ToxicSplashFeature;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class PreparationState : State, IUpdatableState
    {
<<<<<<< Updated upstream
        private readonly PreparationTiggerService _preparationTiggerService;
        private readonly MinesPlacementSystem _minesPlacementSystem;

        public PreparationState(PreparationTiggerService preparationTiggerService, MinesPlacementSystem minesPlacementSystem)
        {
            _preparationTiggerService = preparationTiggerService;
            _minesPlacementSystem = minesPlacementSystem;
=======
        private readonly PreparationTriggerService _preparationTriggerService;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly TargetsSelector _waveComponentsSelector;

        public PreparationState(PreparationTriggerService preparationTriggerService, EntitiesLiveContext entitiesLiveContext)
        {
            _preparationTriggerService = preparationTriggerService;
            _entitiesLiveContext = entitiesLiveContext;

            _waveComponentsSelector = new TargetsSelector(null,
                TargetSelectorConditions.Has<WavesLifetimeCurrentTime>());
>>>>>>> Stashed changes
        }

        public override void Enter()
        {
            base.Enter();

<<<<<<< Updated upstream
            _preparationTiggerService.Trigger();
=======
            _preparationTriggerService.StartPreparationState();

            List<Entity> waveLifetimeEntities = _waveComponentsSelector.SelectTargetsFrom(_entitiesLiveContext.Entities);

            foreach (Entity entity in waveLifetimeEntities)
            {
                entity.WavesLifetimeCurrentTime.Value += 1;
            }
>>>>>>> Stashed changes
        }

        public void Update(float deltaTime)
        {
<<<<<<< Updated upstream
            _preparationTiggerService.Update(deltaTime);
            _minesPlacementSystem.Update(deltaTime);
=======
>>>>>>> Stashed changes
        }

        public override void Exit()
        {
            base.Exit();

<<<<<<< Updated upstream
            _preparationTiggerService.Reset();
=======
            _preparationTriggerService.Reset();
>>>>>>> Stashed changes
        }
    }
}