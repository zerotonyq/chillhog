using System.Collections.Generic;
using App.Scripts.Common.Services;
using UnityEngine;

namespace App.Scripts.DI
{
    public class DiContainer : MonoBehaviour
    {
        public static DiContainer Instance { get; private set; }
        private ServiceLocator _serviceLocator;

        private void Awake() => DontDestroyOnLoad(this);

        public void Initialize()
        {
            Instance = this;

            _serviceLocator = new ServiceLocator();
        }

        public void Bind<T>(T obj) where T : IGameService => _serviceLocator.Add(obj);

        public T Resolve<T>() where T : IGameService => _serviceLocator.Resolve<T>();
        public IEnumerable<T> ResolveAll<T>() where T : IGameService => _serviceLocator.ResolveAll<T>();

        private void OnDestroy() => _serviceLocator.Dispose();
    }
}