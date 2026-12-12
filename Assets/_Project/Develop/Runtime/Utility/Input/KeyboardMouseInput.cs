#region

using UnityEngine;

#endregion

namespace Runtime.Utility.Input
{
    public class KeyboardMouseInput : IInput
    {
        public bool IsInteracted => UnityEngine.Input.GetKeyDown(KeyCode.Mouse0);
        public Vector3 InteractedPosition => UnityEngine.Input.mousePosition;
    }
}