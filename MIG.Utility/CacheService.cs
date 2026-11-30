using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;

namespace MIG.Utility
{
    /// <summary>
    /// Implementación thread-safe y de ultra alto desempeño de ICacheService.
    /// Utiliza IMemoryCache, control anti-stampede con semáforos por clave
    /// y registro de claves para invalidación por prefijo.
    /// </summary>
    public class CacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();
        private readonly ConcurrentDictionary<string, byte> _trackedKeys = new();
        private static readonly TimeSpan DefaultTtl = TimeSpan.FromMinutes(60);

        public CacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        }

        public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("La clave de caché no puede ser nula ni vacía.", nameof(key));

            // 1. Intento de lectura rápido sin bloqueo (Fast Path en RAM)
            if (_memoryCache.TryGetValue(key, out T? cachedValue) && cachedValue != null)
            {
                return cachedValue;
            }

            // 2. Control de concurrencia por clave (Anti Cache Stampede / Thundering Herd)
            var myLock = _locks.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
            await myLock.WaitAsync();

            try
            {
                // Doble chequeo después de adquirir el lock
                if (_memoryCache.TryGetValue(key, out cachedValue) && cachedValue != null)
                {
                    return cachedValue;
                }

                // Invocar la carga real de base de datos
                var value = await factory();

                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = expiration ?? DefaultTtl,
                    Priority = CacheItemPriority.Normal
                };

                // Registrar callback para remover clave rastreada cuando expire
                options.RegisterPostEvictionCallback((k, _, _, _) =>
                {
                    _trackedKeys.TryRemove(k.ToString()!, out _);
                });

                _memoryCache.Set(key, value, options);
                _trackedKeys.TryAdd(key, 0);

                return value;
            }
            finally
            {
                myLock.Release();
            }
        }

        public void Remove(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return;

            _memoryCache.Remove(key);
            _trackedKeys.TryRemove(key, out _);
            _locks.TryRemove(key, out _);
        }

        public void RemoveByPrefix(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix)) return;

            var matchingKeys = _trackedKeys.Keys
                .Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .ToList();

            foreach (var key in matchingKeys)
            {
                Remove(key);
            }
        }
    }
}
