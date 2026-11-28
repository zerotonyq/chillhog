using App.Scripts.Common.Services;
using App.Scripts.DI;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Scripts.Features
{
    public class SimpleService2 : IGameService
    {
        public void Dispose()
        {
            Debug.Log("Disposed" + GetType().Name);
        }

        public UniTask InitializeAsync()
        {
            Debug.Log("Initialized" + GetType().Name);
            var other = ServiceContainer.Instance.Resolve<SimpleService>();
            var config = ConfigContainer.Instance.Resolve<SimpleConfig>();
            
            if(config != null)
                Debug.Log("Injected" + config.GetType().Name);
                
            
            if(other != null)
                Debug.Log("Injected" + other.GetType().Name);
            return UniTask.CompletedTask;
        }
    }
}