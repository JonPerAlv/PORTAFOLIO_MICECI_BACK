namespace MIG.Utility
{
    /// <summary>
    /// Clase fuertemente tipada para configuraciones de la aplicación.
    /// Mapea la sección "AppSettings" del appsettings.json
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// URL base de la API principal
        /// </summary>
        public string ApiUrl { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del entorno actual (Development, QA, Production)
        /// </summary>
        public string EnvironmentName { get; set; } = string.Empty;

        /// <summary>
        /// URLs permitidas para CORS
        /// </summary>
        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Timeout para conexiones HTTP en segundos
        /// </summary>
        public int HttpTimeoutSeconds { get; set; } = 90;

        /// <summary>
        /// Indica si se debe usar HTTPS
        /// </summary>
        public bool UseHttps { get; set; } = true;
    }
}
