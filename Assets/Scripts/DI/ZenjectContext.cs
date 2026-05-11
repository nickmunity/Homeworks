using Coins;
using Handlers;
using InputSystem;
using Listeners;
using Listeners.Collisions;
using Listeners.EndGameCheckers;
using Listeners.NextLevel;
using Listeners.Spawned;
using Managers;
using Modules;
using SnakeGame;
using Spawner;
using UI;
using UnityEngine;
using Zenject;

namespace DI
{
    public class ZenjectContext: MonoInstaller
    {
        [SerializeField] private Transform _worldTransform;
        [SerializeField] private Snake _snake;
        [SerializeField] private WorldBounds _worldBounds;
        [SerializeField] private GameUI _gameUI;
        [SerializeField] private int _maxLevel;
        public override void InstallBindings()
        {
            BindModules(_snake, _gameUI, _maxLevel, _worldBounds);
            BindInputSystem();
            BindGameManager();
            BindGameOverHandler();
            BindEndGameListeners();
            BindCoinsSpawner(_worldTransform, _worldBounds);
            BindSpawnCoinListener();
            BindCollisionDetector();
            BindNextLevelListeners();
            BindCoinsStorage();
            BindCollisionListeners();
            BindPresenters();
        }

        private void BindCollisionDetector()
        {
            Container.BindInterfacesTo<CoinsCollisionDetector>().AsCached().NonLazy();
        }

        private void BindSpawnCoinListener()
        {
            Container.BindInterfacesTo<SpawnCoinListener_AddCoinToStorage>().AsCached();
        }

        private void BindCoinsSpawner(Transform worldTransform, WorldBounds worldBounds)
        {
            Container.Bind<ICoinsSpawner>().To<CoinsSpawner>().AsSingle().WithArguments(worldTransform, worldBounds);
        }

        private void BindGameOverHandler()
        {
            Container.BindInterfacesTo<GameOverHandler>().AsCached().NonLazy();
        }

        private void BindGameManager()
        {
            Container.BindInterfacesTo<GameManager>().AsCached();
        }

        private void BindCoinsStorage()
        {
            Container.Bind<ICoinsStorage>().To<CoinsStorage>().AsCached();
        }

        private void BindPresenters()
        {
            Container.BindInterfacesTo<ScorePresenter>().AsCached().NonLazy();
            Container.BindInterfacesTo<DifficultyPresenter>().AsCached().NonLazy();
        }

        private void BindNextLevelListeners()
        {
            Container.Bind<INextLevelListener>().To<NextLevelListener_SpawnCoins>().AsCached();
            Container.Bind<INextLevelListener>().To<NextLevelListener_SetSnakeSpeed>().AsSingle();
        }

        private void BindCollisionListeners()
        {
            Container.Bind<ICoinsCollsionListener>().To<CollisionListener_ReturnToPool>().AsCached();
            Container.Bind<ICoinsCollsionListener>().To<CollisionListener_ExpandSnake>().AsSingle();
            Container.Bind<ICoinsCollsionListener>().To<CollisionListener_AddScore>().AsSingle();
            Container.Bind<ICoinsCollsionListener>().To<CollisionListener_RemoveCoinsToStorage>().AsSingle();
        }

        private void BindEndGameListeners()
        {
            Container.BindInterfacesTo<EndGameListener_OnSelfCollided>().AsCached();
            Container.BindInterfacesTo<EndGameListener_OutWorldBounds>().AsCached();
        }

        private void BindInputSystem()
        {
            Container.BindInterfacesTo<InputListener>().AsCached();
            Container.BindInterfacesTo<InputController>().AsCached().NonLazy();
        }

        private void BindModules(Snake snake, GameUI gameUI, int maxLevel, WorldBounds bounds)
        {
            Container.Bind<ISnake>().FromInstance(snake).AsSingle();
            Container.Bind<IScore>().To<Score>().AsSingle();
            Container.Bind<IGameUI>().FromInstance(gameUI).AsSingle();
            Container.Bind<IDifficulty>().To<Difficulty>().AsSingle().WithArguments(maxLevel);
            Container.Bind<IWorldBounds>().FromInstance(bounds).AsSingle();
        }
    }
}