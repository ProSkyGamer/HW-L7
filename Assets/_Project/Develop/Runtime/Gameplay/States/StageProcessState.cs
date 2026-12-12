#region

using Runtime.Gameplay.Features.ImmediateExplosionFeature;
using Runtime.Gameplay.Features.StagesFeature;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class StageProcessState : State, IUpdatableState
    {
        private readonly StageProviderService _stageProvider;
        private readonly ImmediateExplosionSystem _immediateExplosionSystem;

        public StageProcessState(StageProviderService stageProvider, ImmediateExplosionSystem immediateExplosionSystem)
        {
            _stageProvider = stageProvider;
            _immediateExplosionSystem = immediateExplosionSystem;
        }

        public override void Enter()
        {
            base.Enter();

            _stageProvider.SwitchToNext();
            _stageProvider.StartCurrent();
        }

        public void Update(float deltaTime)
        {
            _stageProvider.UpdateCurrent(deltaTime);
            _immediateExplosionSystem.Update(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();

            _stageProvider.CleanupCurrent();
        }
    }
}