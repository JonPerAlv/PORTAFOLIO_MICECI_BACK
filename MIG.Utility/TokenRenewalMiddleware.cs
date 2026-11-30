using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MIG.Utility
{
    /// <summary>
    /// Middleware para renovación automática de tokens JWT (sesión deslizante)
    /// </summary>
    public class TokenRenewalMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly int _renewalThresholdMinutes;

        public TokenRenewalMiddleware(
            RequestDelegate next,
            IConfiguration configuration)
        {
            _next = next;
            _config = configuration;
            // Renovar si expira en menos de 15 minutos (o según configuración)
            _renewalThresholdMinutes = configuration.GetValue<int>("settings:tokenRenewalThresholdMinutes", 15);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
            var token = authHeader?.Split(" ").Last();

            if (!string.IsNullOrEmpty(token) && authHeader?.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase) == true)
            {
                try
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var jwtKey = _config["Jwt:Key"];
                    var jwtIssuer = _config["Jwt:Issuer"];
                    var jwtAudience = _config["Jwt:Audience"];

                    if (!string.IsNullOrEmpty(jwtKey))
                    {
                        var key = Encoding.UTF8.GetBytes(jwtKey);

                        tokenHandler.ValidateToken(token, new TokenValidationParameters
                        {
                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = new SymmetricSecurityKey(key),
                            ValidateIssuer = !string.IsNullOrEmpty(jwtIssuer),
                            ValidIssuer = jwtIssuer,
                            ValidateAudience = !string.IsNullOrEmpty(jwtAudience),
                            ValidAudience = jwtAudience ?? jwtIssuer,
                            ClockSkew = TimeSpan.Zero
                        }, out SecurityToken validatedToken);

                        var jwtToken = (JwtSecurityToken)validatedToken;
                        var expirationTime = jwtToken.ValidTo;
                        var now = DateTime.UtcNow;
                        var timeUntilExpiration = expirationTime - now;

                        // Si el token está por expirar en menos del umbral, renovarlo
                        if (timeUntilExpiration.TotalMinutes > 0 && timeUntilExpiration.TotalMinutes < _renewalThresholdMinutes)
                        {
                            var newToken = GenerateNewToken(jwtToken.Claims);

                            context.Response.OnStarting(() =>
                            {
                                context.Response.Headers["X-New-Token"] = newToken;
                                context.Response.Headers["X-Token-Renewed"] = "true";
                                return Task.CompletedTask;
                            });
                        }
                    }
                }
                catch (SecurityTokenExpiredException)
                {
                    context.Response.OnStarting(() =>
                    {
                        context.Response.Headers["X-Token-Expired"] = "true";
                        return Task.CompletedTask;
                    });
                }
                catch
                {
                    // Token inválido o no decodificable; el middleware de autenticación lo manejará
                }
            }

            await _next(context);
        }

        private string GenerateNewToken(IEnumerable<Claim> claims)
        {
            var jwtKey = _config["Jwt:Key"];
            var jwtIssuer = _config["Jwt:Issuer"];
            var jwtAudience = _config["Jwt:Audience"];
            var jwtExpireMinutes = _config["Jwt:ExpireMinutes"];

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(jwtKey ?? throw new InvalidOperationException("JWT Key no configurada"));

            var claimsList = claims.ToList();
            var jtiClaim = claimsList.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti);
            if (jtiClaim != null)
            {
                claimsList.Remove(jtiClaim);
            }
            claimsList.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            var expireMinutes = 120.0;
            if (double.TryParse(jwtExpireMinutes, out double parsed))
            {
                expireMinutes = parsed;
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claimsList),
                Expires = DateTime.UtcNow.AddMinutes(expireMinutes),
                Issuer = jwtIssuer,
                Audience = jwtAudience ?? jwtIssuer,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public static class TokenRenewalMiddlewareExtensions
    {
        public static IApplicationBuilder UseTokenRenewal(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TokenRenewalMiddleware>();
        }
    }
}
