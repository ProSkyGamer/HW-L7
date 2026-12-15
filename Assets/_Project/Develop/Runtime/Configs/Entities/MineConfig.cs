#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Teams;
using UnityEngine;

#endregion

namespace Runtime.Configs.Entities
{
    [CreateAssetMenu(fileName = "MineConfig", menuName = "Configs/Gameplay/Placables/MineConfig", order = 0)]
    public class MineConfig : EntityConfig
    {
        [field: SerializeField] public float ExplosionRadius { get; private set; }
        [field: SerializeField] public float ActivationRadius { get; private set; }
        [field: SerializeField] public float ExplosionDamage { get; private set; }
        [SerializeField] private List<Team> _damagingTeams;
        public IReadOnlyList<Team> DamagingTeams => _damagingTeams;
    }
}