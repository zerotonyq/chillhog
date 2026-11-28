using System.Collections.Generic;
using UnityEngine;

namespace App.Scripts.DI.Base
{
    public abstract class DiContainer<T> : MonoBehaviour
    {
        protected Locator<T> locator;

        private void Awake() => DontDestroyOnLoad(this);

        public virtual void Initialize() => locator = new Locator<T>();

        public abstract void Register();

        public void Bind<TBindable>(TBindable obj) where TBindable : T => locator.Add(obj);

        public TResolvable Resolve<TResolvable>() where TResolvable : T => locator.Resolve<TResolvable>();

        public IEnumerable<TResolvable> ResolveAll<TResolvable>() where TResolvable : T =>
            locator.ResolveAll<TResolvable>();

        protected virtual void OnDestroy() => locator.Dispose();
    }
}