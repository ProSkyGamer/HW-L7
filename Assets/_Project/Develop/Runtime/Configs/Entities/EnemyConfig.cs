#region

using UnityEngine;

#endregion

namespace Runtime.Configs.Entities
{
    [CreateAssetMenu(fileName = "EnemyConfig", menuName = "Configs/Gameplay/Enemies/EnemyConfig", order = 0)]
    public class EnemyConfig : EntityConfig
    {
        [field: SerializeField] public int MaxHealth { get; private set; }
        [field: SerializeField] public int ExplosionDamage { get; private set; }
        [field: SerializeField] public float ExplosionRadius { get; private set; }
        [field: SerializeField] public float MoveSpeed { get; private set; }
    }
}