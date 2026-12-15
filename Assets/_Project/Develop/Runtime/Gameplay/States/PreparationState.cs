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
        private readonly PreparationTriggerService _preparationTriggerService;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly TargetsSelector _waveComponentsSelector;

        public PreparationState(PreparationTriggerService preparationTriggerService, EntitiesLiveContext entitiesLiveContext)
        {
            _preparationTriggerService = preparationTriggerService;
            _entitiesLiveContext = entitiesLiveContext;

            _waveComponentsSelector = new TargetsSelector(null,
                TargetSelectorConditions.Has<WavesLifetimeCurrentTime>());
        }

        public override void Enter()
        {
            base.Enter();

            _preparationTriggerService.StartPreparationState();

            List<Entity> waveLifetimeEntities = _waveComponentsSelector.SelectTargetsFrom(_entitiesLiveContext.Entities);

            foreach (Entity entity in waveLifetimeEntities)
            {
                entity.WavesLifetimeCurrentTime.Value += 1;
            }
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