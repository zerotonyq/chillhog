using App.Scripts.Common.Services;
using App.Scripts.Features;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace App.Scripts.DI
{
    public class Startup
    {
        private static ServiceContainer _serviceContainer;
        private static ConfigContainer _configContainer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Initialize()
        {
            RegisterServices();
            InitializeAsync().Forget();
        }

        private static void RegisterServices()
        {
            _serviceContainer = Object.FindFirstObjectByType<ServiceContainer>();
            _serviceContainer.Initialize();
            _serviceContainer.Register();
            
            _configContainer = Object.FindFirstObjectByType<ConfigContainer>();
            _configContainer.Initialize();
            _configContainer.Register();

        }

        private static async UniTaskVoid InitializeAsync()
        {
            foreach (var service in _serviceContainer.ResolveAll<IGameService>()) 
                await service.InitializeAsync();
        }
    }
}