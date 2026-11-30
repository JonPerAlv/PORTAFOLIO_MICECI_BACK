using Microsoft.AspNetCore.Mvc;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MIG.API.Controllers
{
    /// <summary>
    /// Controlador base que proporciona acceso centralizado y confiable a la identidad y claims del usuario autenticado vía JWT.
    /// Evita la manipulación o suplantación de identidad mediante parámetros no confiables enviados por clientes externos.
    /// </summary>
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        /// <summary>
        /// Indica si la solicitud actual proviene de un usuario autenticado válidamente.
        /// </summary>
        protected bool EstaAutenticado => User?.Identity?.IsAuthenticated == true;

        /// <summary>
        /// Obtiene el identificador primario del usuario autenticado (iCveUsuario) a partir de los claims del JWT.
        /// </summary>
        protected int? ObtenerIdUsuarioLogueado()
        {
            if (User?.Identity?.IsAuthenticated != true)
                return null;

            var claimVal = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                        ?? User.FindFirst("iCveUsuario")?.Value
                        ?? User.FindFirst("id")?.Value;

            if (int.TryParse(claimVal, out int idUsuario))
                return idUsuario;

            return null;
        }

        /// <summary>
        /// Obtiene el nombre de usuario (cUsuario / cuenta) a partir de los claims del JWT.
        /// </summary>
        protected string? ObtenerNombreUsuarioLogueado()
        {
            if (User?.Identity?.IsAuthenticated != true)
                return null;

            return User.FindFirst(ClaimTypes.Name)?.Value
                ?? User.FindFirst("cUsuario")?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
        }

        /// <summary>
        /// Obtiene la dirección de correo electrónico a partir de los claims del JWT.
        /// </summary>
        protected string? ObtenerEmailUsuarioLogueado()
        {
            if (User?.Identity?.IsAuthenticated != true)
                return null;

            return User.FindFirst(ClaimTypes.Email)?.Value
                ?? User.FindFirst(JwtRegisteredClaimNames.Email)?.Value
                ?? User.FindFirst("email")?.Value;
        }

        /// <summary>
        /// Obtiene la clave de rol del usuario autenticado a partir de los claims del JWT.
        /// </summary>
        protected int? ObtenerRolUsuarioLogueado()
        {
            if (User?.Identity?.IsAuthenticated != true)
                return null;

            var claimVal = User.FindFirst(ClaimTypes.Role)?.Value
                        ?? User.FindFirst("iCveRol")?.Value;

            if (int.TryParse(claimVal, out int rolId))
                return rolId;

            return null;
        }

        /// <summary>
        /// Obtiene la clave de delegación a partir de los claims del JWT.
        /// </summary>
        protected string? ObtenerDelegacionUsuarioLogueado()
        {
            if (User?.Identity?.IsAuthenticated != true)
                return null;

            return User.FindFirst("cCveDelegacion")?.Value;
        }

        /// <summary>
        /// Obtiene el valor de cualquier claim personalizado presente en el token JWT.
        /// </summary>
        protected string? ObtenerClaim(string claimType)
        {
            if (User?.Identity?.IsAuthenticated != true || string.IsNullOrEmpty(claimType))
                return null;

            return User.FindFirst(claimType)?.Value;
        }

        /// <summary>
        /// Obtiene el identificador de la guardería asignada al usuario (iCveUnica) a partir de los claims del JWT.
        /// </summary>
        protected int? ObtenerIdGuarderiaUsuarioLogueado()
        {
            if (User?.Identity?.IsAuthenticated != true)
                return null;

            var claimVal = ObtenerClaim("iCveUnica") ?? ObtenerClaim("idUnica");
            if (int.TryParse(claimVal, out int idUnica) && idUnica > 0)
                return idUnica;

            return null;
        }

        /// <summary>
        /// Valida y sanitiza el ámbito de guardería para prevenir vulnerabilidades de referencia directa insegura (IDOR).
        /// Si el usuario es de ámbito operativo de Guardería (Rol != 0 y iCveUnica asignada), fuerza iCveUnica al claim del token.
        /// Si el usuario es de Nivel Central (Rol 0 o Delegaciones 00/09), respeta el parámetro solicitado.
        /// </summary>
        protected int? ResolverAmbitoGuarderia(int? iCveUnicaSolicitada)
        {
            var rol = ObtenerRolUsuarioLogueado();
            var del = ObtenerDelegacionUsuarioLogueado() ?? "";
            var guarderiaToken = ObtenerIdGuarderiaUsuarioLogueado();

            // Nivel Central (Rol 0 o delegación nacional "00"/"09")
            if (rol == 0 || del == "00" || del == "09")
                return iCveUnicaSolicitada;

            // Usuario con guardería asignada en su token: siempre forzar su propio ámbito
            if (guarderiaToken.HasValue && guarderiaToken.Value > 0)
                return guarderiaToken.Value;

            return iCveUnicaSolicitada;
        }

        /// <summary>
        /// Valida y sanitiza el ámbito de delegación para prevenir IDOR.
        /// Si el usuario es de ámbito Delegacional (OOAD) y no de Nivel Central, fuerza la delegación del token.
        /// </summary>
        protected string? ResolverAmbitoDelegacion(string? cCveDelegacionSolicitada)
        {
            var rol = ObtenerRolUsuarioLogueado();
            var delToken = ObtenerDelegacionUsuarioLogueado();

            // Nivel Central puede consultar cualquier delegación
            if (rol == 0 || delToken == "00" || delToken == "09")
                return cCveDelegacionSolicitada;

            // Si es usuario de OOAD, forzar su delegación del token
            if (!string.IsNullOrEmpty(delToken))
                return delToken;

            return cCveDelegacionSolicitada;
        }
    }
}
