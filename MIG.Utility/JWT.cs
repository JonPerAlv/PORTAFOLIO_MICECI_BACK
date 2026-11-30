using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MIG.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MIG.Utility
{
    public class JWT
    {
        public static bool validarToken(string token, IConfiguration _config)
        {
            var claimsPrincipal = new ClaimsPrincipal();
            var tokenHandler = new JwtSecurityTokenHandler();

            var secretKey = _config["Jwt:Key"];
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                ValidateIssuer = true,
                ValidIssuer = _config["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _config["Jwt:Issuer"],
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                claimsPrincipal = tokenHandler.ValidateToken(token, validationParameters, out SecurityToken validatedToken);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static string generarToken(int iCveUsuario, string cUsuario, string cEmail, IConfiguration _config, int? iCveRol = null, string? cCveDelegacion = null, string? cNombrePersona = null)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claimsList = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, iCveUsuario.ToString()),
                new Claim(ClaimTypes.Name, cUsuario ?? ""),
                new Claim(ClaimTypes.Email, cEmail ?? ""),
                new Claim(JwtRegisteredClaimNames.Sub, cUsuario ?? ""),
                new Claim(JwtRegisteredClaimNames.Email, cEmail ?? ""),
                new Claim("iCveUsuario", iCveUsuario.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (iCveRol.HasValue)
            {
                claimsList.Add(new Claim(ClaimTypes.Role, iCveRol.Value.ToString()));
                claimsList.Add(new Claim("iCveRol", iCveRol.Value.ToString()));
            }

            if (!string.IsNullOrEmpty(cCveDelegacion))
            {
                claimsList.Add(new Claim("cCveDelegacion", cCveDelegacion));
            }

            if (!string.IsNullOrEmpty(cNombrePersona))
            {
                claimsList.Add(new Claim("cNombrePersona", cNombrePersona));
            }

            var expireMinutes = 120.0;
            if (double.TryParse(_config["Jwt:ExpireMinutes"], out double parsed)) expireMinutes = parsed;

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claimsList,
                expires: DateTime.UtcNow.AddMinutes(expireMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
