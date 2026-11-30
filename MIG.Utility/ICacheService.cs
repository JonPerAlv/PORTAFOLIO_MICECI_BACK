using System;
using System.Threading.Tasks;

namespace MIG.Utility
{
    /// <summary>
    /// Contrato para el servicio de caché en memoria RAM de alto rendimiento con invalidación atómica.
    /// </summary>
    public interface ICacheService
    {
        /// <summary>
        /// Obtiene un valor desde la memoria RAM. Si no existe, invoca la fábrica de datos,
        /// almacena el resultado en caché con el TTL configurado y lo retorna.
        /// Previene Cache Stampede mediante sincronización atómica.
        /// </summary>
        Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null);

        /// <summary>
        /// Remueve una clave específica de la memoria caché.
        /// </summary>
        void Remove(string key);

        /// <summary>
        /// Invalida todas las claves que comiencen con el prefijo indicado.
        /// </summary>
        void RemoveByPrefix(string prefix);
    }
}
