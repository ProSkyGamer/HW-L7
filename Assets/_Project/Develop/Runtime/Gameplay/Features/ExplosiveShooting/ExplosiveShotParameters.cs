#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Teams;

#endregion

namespace Runtime.Gameplay.Features.ExplosiveShooting
{
    public readonly struct ExplosiveShotParameters
    {
        public readonly float ProjectileSpeed;
        public readonly float ContactRadius;
        public readonly float ExplosionRadius;
        public readonly float ExplosionDamage;
        public readonly IReadOnlyList<Team> DamagingTeams;

        public ExplosiveShotParameters(float projectileSpeed,
            float contactRadius,
            float explosionRadius,
            float explosionDamage,
            IReadOnlyList<Team> damagingTeams)
        {
            ProjectileSpeed = projectileSpeed;
            ContactRadius = contactRadius;
            ExplosionRadius = explosionRadius;
            ExplosionDamage = explosionDamage;
            DamagingTeams = damagingTeams;
        }
    }
}
