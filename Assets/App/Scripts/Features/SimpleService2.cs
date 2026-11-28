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
            var other = DiContainer.Instance.Resolve<SimpleService>();
            
            if(other != null)
                Debug.Log("Injected" + other.GetType().Name);
            return UniTask.CompletedTask;
        }
    }
}