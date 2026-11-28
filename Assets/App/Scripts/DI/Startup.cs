using App.Scripts.Common.Services;
using App.Scripts.Features;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace App.Scripts.DI
{
    public class Startup
    {
        private static DiContainer _container;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Initialize()
        {
            RegisterServices();
            InitializeAsync().Forget();
        }

        private static void RegisterServices()
        {
            _container = Object.FindFirstObjectByType<DiContainer>();

            _container.Initialize();

            BindServices();
        }

        private static async UniTaskVoid InitializeAsync()
        {
            foreach (var service in _container.ResolveAll<IGameService>()) 
                await service.InitializeAsync();
        }

        private static void BindServices()
        {
            _container.Bind(new SimpleService());
            _container.Bind(new SimpleService2());
        }
    }
}