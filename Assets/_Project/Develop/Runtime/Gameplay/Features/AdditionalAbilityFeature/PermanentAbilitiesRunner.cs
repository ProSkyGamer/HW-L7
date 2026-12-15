#region

using System;
using System.Collections.Generic;
using Runtime.Configs.Abilities;
using Runtime.Meta.Abilities;

#endregion

namespace Runtime.Gameplay.Features.AbilitiesFeature
{
    public class PermanentAbilitiesRunner : IDisposable
    {
        private readonly AbilitiesService _abilitiesService;
        private readonly AbilityEffectsFactory _abilityEffectsFactory;

        private readonly List<IAbilityEffect> _activeEffects = new();

        public PermanentAbilitiesRunner(AbilitiesService abilitiesService, AbilityEffectsFactory abilityEffectsFactory)
        {
            _abilitiesService = abilitiesService;
            _abilityEffectsFactory = abilityEffectsFactory;
        }

        public void Start()
        {
            Stop();

            foreach (AbilityConfig ability in _abilitiesService.AllAbilities)
            {
                int level = _abilitiesService.GetLevel(ability).Value;

                if (level <= 0)
                    continue;

                IAbilityEffect effect = _abilityEffectsFactory.CreateEffect(ability, level);
                effect.Activate();

                _activeEffects.Add(effect);
            }
        }

        public void Stop()
        {
            foreach (IAbilityEffect effect in _activeEffects)
            {
                effect.Dispose();
            }

            _activeEffects.Clear();
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
