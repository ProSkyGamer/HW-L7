#region

using System.Collections.Generic;
using Runtime.Gameplay.Features.Teams;
using UnityEngine;

#endregion

namespace Runtime.Configs.Entities
{
    [CreateAssetMenu(fileName = "ToxicSplashConfig", menuName = "Configs/Gameplay/Placables/ToxicSplashConfig", order = 0)]
    public class ToxicSplashConfig : EntityConfig
    {
        [field: SerializeField] public float Radius { get; private set; }
        [field: SerializeField] public int DamagePerTick { get; private set; }
        [field: SerializeField] public float TickInterval { get; private set; }

        [field: SerializeField] public int WavesDuration { get; private set; }

        [field: SerializeField] public List<Team> DamagingTeams { get; private set; }
    }
}