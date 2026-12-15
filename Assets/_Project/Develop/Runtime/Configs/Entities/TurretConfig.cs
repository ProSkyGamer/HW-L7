#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Teams;
using UnityEngine;

#endregion

namespace Runtime.Configs.Entities
{
    [CreateAssetMenu(fileName = "TurretConfig", menuName = "Configs/Gameplay/Placables/TurretConfig", order = 0)]
    public class TurretConfig : EntityConfig
    {
        [field: SerializeField] public float DetectionRadius { get; private set; }
        [field: SerializeField] public float RotationSpeed { get; private set; }
        [field: SerializeField] public float AimAngleTolerance { get; private set; }

        [field: SerializeField] public float ShootInterval { get; private set; }
        [field: SerializeField] public float ShootDuration { get; private set; }

        [field: SerializeField] public float ProjectileSpeed { get; private set; }
        [field: SerializeField] public float ProjectileContactRadius { get; private set; }

        [field: SerializeField] public float ExplosionRadius { get; private set; }
        [field: SerializeField] public int ExplosionDamage { get; private set; }
        [field: SerializeField] public List<Team> DamagingTeams { get; private set; }
    }
}