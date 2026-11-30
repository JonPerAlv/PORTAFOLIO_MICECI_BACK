using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MIG.Utility
{
    public class ConnectionUtils
    {
        private static IConfiguration? _configuration;

        /// <summary>
        /// Configura la instancia de IConfiguration para usar en la clase estática
        /// Este método debe ser llamado desde Program.cs durante la inicialización
        /// </summary>
        public static void ConfigureConfiguration(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// Obtiene la cadena de conexión desde la configuración.
        /// Lanza excepción si no está configurada correctamente.
        /// </summary>
        public static string ObtenerCadenaConexion()
        {
            if (_configuration == null)
            {
                throw new InvalidOperationException(
                    "ConnectionUtils no ha sido configurado. " +
                    "Debe llamar ConnectionUtils.ConfigureConfiguration(IConfiguration) en Program.cs antes de usar esta clase.");
            }

            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "La cadena de conexión 'DefaultConnection' no está configurada en appsettings.json. " +
                    "Verifique que exista la sección 'ConnectionStrings:DefaultConnection'.");
            }

            return connectionString;
        }

        public static async Task<SqlConnection> ObtenerConexion()
        {
            var connection = new SqlConnection(ObtenerCadenaConexion());
            await connection.OpenAsync();
            return connection;
        }

        public static DynamicParameters GetDefaultParameters()
        {
            return new DynamicParameters();
        }
    }
}