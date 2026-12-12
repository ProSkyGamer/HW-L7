#region

using System;
using Runtime.Configs.Stages;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.Enemy;
using Runtime.Infrastructure.DI;
using Runtime.Utility.CoroutinesPerformer;

#endregion

namespace Runtime.Gameplay.Features.StagesFeature
{
    public class StagesFactory
    {
        private readonly DIContainer _container;

        public StagesFactory(DIContainer container)
        {
            _container = container;
        }

        public IStage CreateStage(StageConfig stageConfig)
        {
            switch (stageConfig)
            {
                case ClearAllEnemiesStageConfig clearAllEnemiesStageConfig:
                    return new ClearAllEnemiesStage(clearAllEnemiesStageConfig,
                        _container.Resolve<ICoroutinesPerformer>(),
                        _container.Resolve<EnemiesFactory>(),
                        _container.Resolve<EntitiesLiveContext>(),
                        _container.Resolve<DefensiveBuildingHolder>());

                default:
                    throw new ArgumentException($"No realization for {stageConfig.GetType()}");
            }
        }
    }
}