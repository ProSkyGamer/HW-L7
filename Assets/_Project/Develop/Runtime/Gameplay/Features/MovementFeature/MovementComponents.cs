#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class MovementSpeed : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class MovementDirection : IEntityComponent
    {
        public ReactiveVariable<Vector3> Value;
    }

    public class IsMovementEnabled : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class IsMoving : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class IsRotationEnabled : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class CanMove : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class RotationSpeed : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class RotationDirection : IEntityComponent
    {
        public ReactiveVariable<Vector3> Value;
    }

    public class CanRotate : IEntityComponent
    {
        public ICompositeCondition Value;
    }
}