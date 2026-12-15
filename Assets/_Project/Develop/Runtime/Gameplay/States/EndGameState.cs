#region

using Runtime.Gameplay.Features.AbilitiesFeature;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class EndGameState : State
    {
        private readonly PermanentAbilitiesRunner _permanentAbilitiesRunner;

        public EndGameState(PermanentAbilitiesRunner permanentAbilitiesRunner)
        {
            _permanentAbilitiesRunner = permanentAbilitiesRunner;
        }

        public override void Enter()
        {
            _permanentAbilitiesRunner.Stop();

            base.Enter();
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}