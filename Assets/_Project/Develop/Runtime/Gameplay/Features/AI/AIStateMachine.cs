#region

using System;
using System.Collections.Generic;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI
{
    public class AIStateMachine : StateMachine<IUpdatableState>
    {
        public AIStateMachine() : base(new List<IDisposable>())
        {
        }

        public AIStateMachine(List<IDisposable> disposables) : base(disposables)
        {
        }

        protected override void UpdateInternal(float deltaTime)
        {
            base.UpdateInternal(deltaTime);

            CurrentState?.Update(deltaTime);
        }
    }
}