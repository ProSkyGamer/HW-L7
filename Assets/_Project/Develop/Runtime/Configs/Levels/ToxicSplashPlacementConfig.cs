#region

using Runtime.Configs.Entities;
using Runtime.Configs.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Levels
{
    [CreateAssetMenu(fileName = "ToxicSplashPlacementConfig", menuName = "Configs/Levels/ToxicSplashPlacementConfig", order = 0)]
    public class ToxicSplashPlacementConfig : ScriptableObject
    {
        [field: SerializeField] public ToxicSplashConfig ToxicSplashConfig { get; private set; }
        [field: SerializeField] public CurrencyData Currency { get; private set; }
        [field: SerializeField] public Sprite Icon { get; private set; }
    }
}