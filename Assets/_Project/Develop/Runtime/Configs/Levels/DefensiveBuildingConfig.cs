#region

using UnityEngine;

#endregion

namespace Runtime.Configs.Levels
{
    [CreateAssetMenu(fileName = "DefensiveBuildingConfig", menuName = "Configs/Levels/DefensiveBuildingConfig", order = 0)]
    public class DefensiveBuildingConfig : ScriptableObject
    {
        [field: SerializeField] public float DefaultHealth { get; private set; } = 100f;
        [field: SerializeField] public Vector3 SpawnPosition { get; private set; }
    }
}