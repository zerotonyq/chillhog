using System;
using Cysharp.Threading.Tasks;

namespace App.Scripts.Common.Services
{
    public interface IGameService : IDisposable
    {
        UniTask InitializeAsync();

        void IDisposable.Dispose()
        {
            
        }
    }
}