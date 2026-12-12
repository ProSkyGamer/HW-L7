#region

using System;

#endregion

namespace Runtime.Gameplay.States
{
    public class GameplayStatesContext : IDisposable
    {
        private readonly GameplayStateMachine _gameplayStateMachine;

        public GameplayStatesContext(GameplayStateMachine gameplayStateMachine)
        {
            _gameplayStateMachine = gameplayStateMachine;
        }

        private bool _isRunning;

        public void Run()
        {
            _gameplayStateMachine.Enter();
            _isRunning = true;
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;

            _gameplayStateMachine.Update(deltaTime);
        }

        public void Dispose()
        {
            _isRunning = false;

            _gameplayStateMachine.Exit();
            _gameplayStateMachine?.Dispose();
        }
    }
}