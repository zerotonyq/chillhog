using System;
using System.Collections.Generic;
using System.Linq;
using App.Scripts.Common.Services;

namespace App.Scripts.DI
{
    public class ServiceLocator : IDisposable
    {
        private readonly Dictionary<Type, IGameService> _services = new();

        public void Add<T>(T service) where T : IGameService => _services.TryAdd(typeof(T), service);

        public void Remove<T>() where T : IGameService
        {
            if (!_services.TryGetValue(typeof(T), out var service))
                return;

            service.Dispose();
            _services.Remove(typeof(T));
        }

        public T Resolve<T>() where T : IGameService
        {
            if (_services.TryGetValue(typeof(T), out var service))
                return (T)service;

            var candidate = _services.Values.FirstOrDefault(a => a is T);

            if (candidate != null)
                return (T)candidate;

            return default;
        }

        public void Dispose()
        {
            foreach (var service in _services)
                service.Value.Dispose();

            _services.Clear();
        }

        public IEnumerable<T> ResolveAll<T>() where T : IGameService =>
            _services
                .Where(kvp => kvp.Key == typeof(T) || kvp.Value is T)
                .Select(kvp => (T)kvp.Value);
    }
}