#region

using System;
using System.Collections.Generic;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class GameplayStateMachine : StateMachine<IUpdatableState>
    {
        public GameplayStateMachine() : base(new List<IDisposable>())
        {
        }

        public GameplayStateMachine(List<IDisposable> disposables) : base(disposables)
        {
        }

        protected override void UpdateInternal(float deltaTime)
        {
            base.UpdateInternal(deltaTime);

            CurrentState?.Update(deltaTime);
        }
    }
}