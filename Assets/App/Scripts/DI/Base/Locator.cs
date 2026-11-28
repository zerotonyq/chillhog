using System;
using System.Collections.Generic;
using System.Linq;

namespace App.Scripts.DI.Base
{
    public class Locator<T> : IDisposable
    {
        private readonly Dictionary<Type, T> _services = new();

        public void Add<TNew>(TNew service) where TNew : T => _services.TryAdd(typeof(TNew), service);
        public void Add(Type t, T service) => _services.TryAdd(t, service);

        public TResolvable Resolve<TResolvable>() where TResolvable : T
        {
            if (_services.TryGetValue(typeof(TResolvable), out var service))
                return (TResolvable)service;

            var candidate = _services.Values.FirstOrDefault(a => a is TResolvable);

            if (candidate != null)
                return (TResolvable)candidate;

            return default;
        }

        public void Dispose()
        {
            foreach (var service in _services
                         .Where(kvp => kvp.Value is IDisposable)
                         .Select(a => (IDisposable)a.Value))
                service.Dispose();

            _services.Clear();
        }

        public IEnumerable<TResolvable> ResolveAll<TResolvable>() where TResolvable : T =>
            _services
                .Where(kvp => kvp.Key == typeof(TResolvable) || kvp.Value is TResolvable)
                .Select(kvp => (TResolvable)kvp.Value);
    }
}