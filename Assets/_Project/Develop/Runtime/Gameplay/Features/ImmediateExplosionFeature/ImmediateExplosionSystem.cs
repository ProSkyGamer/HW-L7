#region

using Runtime.Utility.Input;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ImmediateExplosionFeature
{
    public class ImmediateExplosionSystem
    {
        private readonly IInput _input;
        private readonly ImmediateExplosionsFactory _explosionsFactory;

        public ImmediateExplosionSystem(IInput input, ImmediateExplosionsFactory explosionsFactory)
        {
            _input = input;
            _explosionsFactory = explosionsFactory;
        }

        public void Update(float deltaTime)
        {
            if (_input.IsInteracted)
            {
                Ray ray = Camera.main.ScreenPointToRay(_input.InteractedPosition);

                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    Vector3 worldPos = hit.point;
                    _explosionsFactory.CreateExplosionAt(worldPos);
                }
            }
        }
    }
}