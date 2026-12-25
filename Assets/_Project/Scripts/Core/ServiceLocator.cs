using System;
using System.Collections.Generic;

namespace AyatTales.Core
{
    /// <summary>
    /// Minimal registry for game-wide services. Services are registered by interface
    /// during bootstrap so systems depend on contracts, not concrete singletons.
    /// </summary>
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> Services = new Dictionary<Type, object>();

        public static void Register<T>(T service) where T : class
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            if (Services.ContainsKey(typeof(T)))
                GameLog.Warn("Services", $"Replacing registered service {typeof(T).Name}.");
            Services[typeof(T)] = service;
        }

        public static bool TryGet<T>(out T service) where T : class
        {
            if (Services.TryGetValue(typeof(T), out var value))
            {
                service = (T)value;
                return true;
            }
            service = null;
            return false;
        }

        public static T Get<T>() where T : class
        {
            if (TryGet(out T service)) return service;
            throw new InvalidOperationException($"Service {typeof(T).Name} has not been registered.");
        }

        public static void Unregister<T>() where T : class => Services.Remove(typeof(T));

        public static void Clear() => Services.Clear();
    }
}
