#region

using System;
using System.Collections;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI;
using Runtime.Gameplay.States;
using Runtime.Infrastructure.DI;
using Runtime.Utility.SceneManagement;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Infrastracture
{
    public class GameplayBootstrap : SceneBootstrap
    {
        private DIContainer _container;
        private EntitiesLiveContext _entitiesLiveContext;
        private GameplayStatesContext _gameplayStatesContext;

        private AIBrainsContext _aiBrainsContext;

        private GameplaySceneArgs _gameplaySceneArgs;

        private Entity _defensiveBuildingEntity;

        public override void ProcessRegistrations(DIContainer c, ISceneArgs args = null)
        {
            _container = c;

            if (args is GameplaySceneArgs gameplaySceneArgs == false)
                throw new ArgumentException("Trying to launch gameplay scene with no/wrong args");

            _gameplaySceneArgs = gameplaySceneArgs;

            GameplaySceneRegistrations.HandleRegistrationsFor(_container, gameplaySceneArgs);
        }

        public override IEnumerator Initialize()
        {
            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _aiBrainsContext = _container.Resolve<AIBrainsContext>();
            _gameplayStatesContext = _container.Resolve<GameplayStatesContext>();

            yield break;
        }

        public override void Run()
        {
            _gameplayStatesContext.Run();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            _entitiesLiveContext?.Update(deltaTime);
            _aiBrainsContext?.Update(deltaTime);

            _gameplayStatesContext?.Update(deltaTime);

            if (Input.GetKeyDown(KeyCode.Space))
                _defensiveBuildingEntity.DamageRequest?.Invoke(100);
        }
    }
}