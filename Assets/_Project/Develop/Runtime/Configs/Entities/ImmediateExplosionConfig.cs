#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Teams;
using UnityEngine;

#endregion

namespace Runtime.Configs.Entities
{
    [CreateAssetMenu(fileName = "ImmediateExplosionConfig", menuName = "Configs/Gameplay/ImmediateExplosionConfig", order = 0)]
    public class ImmediateExplosionConfig : EntityConfig
    {
        [field: SerializeField] public float Damage { get; private set; }
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField] public float Cooldown { get; private set; }
        [SerializeField] private List<Team> _damagingTeams;

        public IReadOnlyList<Team> DamagingTeams => _damagingTeams;
    }
}