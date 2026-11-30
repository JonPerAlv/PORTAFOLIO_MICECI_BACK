using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace MIG.Utility
{
    /// <summary>
    /// Middleware para inyección de cabeceras de seguridad HTTP
    /// (X-Content-Type-Options, X-Frame-Options, HSTS, CSP, etc.)
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                var headers = context.Response.Headers;

                // 0. Hardening SOC 2 CC6.1 / ISO 27001 A.8.26: Ocultamiento de cabeceras de servidor e infraestructura
                headers.Remove("Server");
                headers.Remove("X-Powered-By");
                headers.Remove("X-AspNet-Version");
                headers.Remove("X-AspNetMvc-Version");

                // 1. Evitar MIME-sniffing
                if (!headers.ContainsKey("X-Content-Type-Options"))
                {
                    headers["X-Content-Type-Options"] = "nosniff";
                }

                // 2. Mitigar Clickjacking: SAMEORIGIN
                if (!headers.ContainsKey("X-Frame-Options"))
                {
                    headers["X-Frame-Options"] = "SAMEORIGIN";
                }

                // 3. Protección contra XSS reflejado en navegadores
                if (!headers.ContainsKey("X-XSS-Protection"))
                {
                    headers["X-XSS-Protection"] = "1; mode=block";
                }

                // 4. Política de Referrer estricta para evitar fugas de tokens o rutas internas
                if (!headers.ContainsKey("Referrer-Policy"))
                {
                    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
                }

                // 5. HSTS (HTTP Strict Transport Security): forzar HTTPS estricto con preload (1 año)
                if (!headers.ContainsKey("Strict-Transport-Security"))
                {
                    headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains; preload";
                }

                // 6. Permissions-Policy: restringir APIs del navegador no utilizadas
                if (!headers.ContainsKey("Permissions-Policy"))
                {
                    headers["Permissions-Policy"] = "accelerometer=(), camera=(), geolocation=(), gyroscope=(), magnetometer=(), microphone=(), payment=(), usb=()";
                }

                // 7. Aislamiento de origen cruzado (COOP, CORP) y directivas de dominio
                if (!headers.ContainsKey("Cross-Origin-Opener-Policy"))
                {
                    headers["Cross-Origin-Opener-Policy"] = "same-origin";
                }
                if (!headers.ContainsKey("Cross-Origin-Resource-Policy"))
                {
                    headers["Cross-Origin-Resource-Policy"] = "same-origin";
                }
                if (!headers.ContainsKey("X-Permitted-Cross-Domain-Policies"))
                {
                    headers["X-Permitted-Cross-Domain-Policies"] = "none";
                }

                // 8. Content-Security-Policy-Report-Only: Monitoreo seguro de directivas sin bloquear Angular ni mapas Leaflet
                if (!headers.ContainsKey("Content-Security-Policy-Report-Only") && !headers.ContainsKey("Content-Security-Policy"))
                {
                    headers["Content-Security-Policy-Report-Only"] = 
                        "default-src 'self'; " +
                        "script-src 'self' 'unsafe-inline' 'unsafe-eval'; " +
                        "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com; " +
                        "img-src 'self' data: blob: https://*.tile.openstreetmap.org https://*.openstreetmap.org; " +
                        "font-src 'self' data: https://fonts.gstatic.com; " +
                        "connect-src 'self' https: http: ws: wss:; " +
                        "frame-ancestors 'self';";
                }

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }

    public static class SecurityHeadersMiddlewareExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SecurityHeadersMiddleware>();
        }
    }
}
