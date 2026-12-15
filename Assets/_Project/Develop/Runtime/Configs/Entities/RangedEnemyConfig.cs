#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Teams;
using UnityEngine;

#endregion

namespace Runtime.Configs.Entities
{
    [CreateAssetMenu(fileName = "RangedEnemyConfig", menuName = "Configs/Gameplay/Enemies/RangedEnemyConfig", order = 0)]
    public class RangedEnemyConfig : EntityConfig
    {
        [field: SerializeField] public int MaxHealth { get; private set; }
        [field: SerializeField] public float MoveSpeed { get; private set; }

        [field: SerializeField] public float ShootDistance { get; private set; }
        [field: SerializeField] public float ShootInterval { get; private set; }
        [field: SerializeField] public float ShootDuration { get; private set; }

        [field: SerializeField] public float ProjectileSpeed { get; private set; }
        [field: SerializeField] public float ProjectileContactRadius { get; private set; }
        [field: SerializeField] public float ExplosionRadius { get; private set; }
        [field: SerializeField] public int ExplosionDamage { get; private set; }
        [field: SerializeField] public List<Team> DamagingTeams { get; private set; }
    }
}