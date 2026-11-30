using System;
using System.Security.Cryptography;

namespace MIG.Utility
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100000;

        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return string.Empty;

            using (var algorithm = new Rfc2898DeriveBytes(password, SaltSize, Iterations, HashAlgorithmName.SHA256))
            {
                var key = Convert.ToBase64String(algorithm.GetBytes(KeySize));
                var salt = Convert.ToBase64String(algorithm.Salt);
                return $"{Iterations}.{salt}.{key}";
            }
        }

        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword) || string.IsNullOrEmpty(password)) return false;

            var parts = hashedPassword.Split('.', 3);
            if (parts.Length != 3)
            {
                // 1. Revisar si coincide con hash legacy SHA-256
                try
                {
                    string sha256Calculado = Encrypt.GetSHA256(password);
                    if (string.Equals(sha256Calculado, hashedPassword, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
                catch
                {
                    // Fallo en cálculo de hash legacy
                }

                // Si no tiene formato de 3 partes (PBKDF2) ni coincide con SHA-256 legacy, es inválido
                return false;
            }

            try
            {
                var iterations = Convert.ToInt32(parts[0]);
                var salt = Convert.FromBase64String(parts[1]);
                var key = Convert.FromBase64String(parts[2]);

                using (var algorithm = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                {
                    var keyToCheck = algorithm.GetBytes(KeySize);
                    return CryptographicOperations.FixedTimeEquals(keyToCheck, key);
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool IsLegacyPlainText(string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword)) return true;
            var parts = hashedPassword.Split('.', 3);
            return parts.Length != 3;
        }
    }
}
