#region

using Runtime.Configs.Entities;
using Runtime.Configs.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Levels
{
    [CreateAssetMenu(fileName = "MinePlacementConfig", menuName = "Configs/Levels/MinePlacementConfig", order = 0)]
    public class MinePlacementConfig : ScriptableObject
    {
        [field: SerializeField] public MineConfig MineConfig { get; private set; }
        [field: SerializeField] public CurrencyData Currency { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}