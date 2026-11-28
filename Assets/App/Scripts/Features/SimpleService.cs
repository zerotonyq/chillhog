using App.Scripts.Common.Services;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace App.Scripts.Features
{
    public class SimpleService : IGameService
    {
        public UniTask InitializeAsync()
        {
            Debug.Log("Initialized" + GetType().Name);
            return UniTask.CompletedTask;
        }

        public void Dispose()
        {
            Debug.Log("Disposed" + GetType().Name);
        }
    }
}