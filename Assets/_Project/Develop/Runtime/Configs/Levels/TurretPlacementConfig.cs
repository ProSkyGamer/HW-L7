#region

using Runtime.Configs.Entities;
using Runtime.Configs.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Levels
{
    [CreateAssetMenu(fileName = "TurretPlacementConfig", menuName = "Configs/Levels/TurretPlacementConfig", order = 0)]
    public class TurretPlacementConfig : ScriptableObject
    {
        [field: SerializeField] public TurretConfig TurretConfig { get; private set; }
        [field: SerializeField] public CurrencyData Currency { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}