#region

using UnityEngine;

#endregion

namespace Runtime.Utility.Input
{
    public interface IInput
    {
        public bool IsInteracted { get; }
        public Vector3 InteractedPosition { get; }
    }
}