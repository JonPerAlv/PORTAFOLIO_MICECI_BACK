using System;
using System.Collections.Concurrent;

namespace MIG.API.Helpers
{
    /// <summary>
    /// Rate Limiter híbrido y en memoria para endpoints de Login.
    /// Evita bloquear redes institucionales completas (múltiples usuarios bajo una misma IP pública / NAT)
    /// aplicando una ventana deslizante basada en:
    /// 1. Cuota por cuenta de usuario específica (máx 5 intentos erróneos/consecutivos por minuto por usuario).
    /// 2. Cuota amplia por dirección IP (máx 60 peticiones de login por minuto por IP global).
    /// Incluye depuración periódica de registros obsoletos para prevenir fugas de memoria en el proceso.
    /// </summary>
    public static class LoginRateLimiter
    {
        private class AttemptRecord
        {
            public int Count { get; set; }
            public DateTime WindowStart { get; set; }
        }

        private static readonly ConcurrentDictionary<string, AttemptRecord> _userAttempts = new(StringComparer.OrdinalIgnoreCase);
        private static readonly ConcurrentDictionary<string, AttemptRecord> _ipAttempts = new(StringComparer.OrdinalIgnoreCase);

        private static readonly TimeSpan WindowDuration = TimeSpan.FromMinutes(1);
        private const int MaxAttemptsPerUserPerMinute = 5;
        private const int MaxAttemptsPerIpPerMinute = 60;
        private static DateTime _lastPrune = DateTime.UtcNow;

        private static void MaybePrune(DateTime now)
        {
            if (now - _lastPrune < TimeSpan.FromMinutes(5)) return;
            _lastPrune = now;

            var threshold = now - (WindowDuration * 2);
            foreach (var kv in _ipAttempts)
            {
                if (kv.Value.WindowStart < threshold)
                {
                    _ipAttempts.TryRemove(kv.Key, out _);
                }
            }
            foreach (var kv in _userAttempts)
            {
                if (kv.Value.WindowStart < threshold)
                {
                    _userAttempts.TryRemove(kv.Key, out _);
                }
            }
        }

        /// <summary>
        /// Valida si el intento de login está permitido bajo las políticas híbridas.
        /// </summary>
        public static bool IsAllowed(string? username, string? clientIp, out int retryAfterSeconds)
        {
            retryAfterSeconds = 0;
            var now = DateTime.UtcNow;
            MaybePrune(now);

            // 1. Limpieza y validación por IP (tolerante a NAT corporativo)
            if (!string.IsNullOrWhiteSpace(clientIp))
            {
                var ipRecord = _ipAttempts.AddOrUpdate(
                    clientIp,
                    _ => new AttemptRecord { Count = 1, WindowStart = now },
                    (_, rec) =>
                    {
                        if (now - rec.WindowStart > WindowDuration)
                        {
                            rec.Count = 1;
                            rec.WindowStart = now;
                        }
                        else
                        {
                            rec.Count++;
                        }
                        return rec;
                    });

                if (ipRecord.Count > MaxAttemptsPerIpPerMinute)
                {
                    var elapsed = now - ipRecord.WindowStart;
                    retryAfterSeconds = Math.Max(1, (int)(WindowDuration - elapsed).TotalSeconds);
                    return false;
                }
            }

            // 2. Validación estricta por Usuario (protege contra fuerza bruta de cuentas específicas)
            if (!string.IsNullOrWhiteSpace(username))
            {
                var userKey = username.Trim().ToLowerInvariant();
                var userRecord = _userAttempts.AddOrUpdate(
                    userKey,
                    _ => new AttemptRecord { Count = 1, WindowStart = now },
                    (_, rec) =>
                    {
                        if (now - rec.WindowStart > WindowDuration)
                        {
                            rec.Count = 1;
                            rec.WindowStart = now;
                        }
                        else
                        {
                            rec.Count++;
                        }
                        return rec;
                    });

                if (userRecord.Count > MaxAttemptsPerUserPerMinute)
                {
                    var elapsed = now - userRecord.WindowStart;
                    retryAfterSeconds = Math.Max(1, (int)(WindowDuration - elapsed).TotalSeconds);
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Restablece el contador del usuario cuando el login es exitoso.
        /// </summary>
        public static void ResetUserAttempts(string? username)
        {
            if (!string.IsNullOrWhiteSpace(username))
            {
                _userAttempts.TryRemove(username.Trim().ToLowerInvariant(), out _);
            }
        }
    }
}
