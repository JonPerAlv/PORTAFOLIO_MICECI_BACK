using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using MIG.API.Helpers;
using System.Threading.Tasks;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GENController : BaseApiController
    {
        private readonly IGENService _service;

        public GENController(IGENService service)
        {
            _service = service;
        }

        [HttpPost("GEN_NinoUnidad_Eliminar")]
        public async Task<IActionResult> GEN_NinoUnidad_Eliminar([FromBody] GEN_NinoUnidad_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_NinoUnidad_Eliminar(item), "GEN/GEN_NinoUnidad_Eliminar"));
    }

        [HttpPost("GEN_NinoUnidad_Crear")]
        public async Task<IActionResult> GEN_NinoUnidad_Crear([FromBody] GEN_NinoUnidad_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_NinoUnidad_Crear(item), "GEN/GEN_NinoUnidad_Crear"));
    }

        [HttpPost("GEN_Unidad_Crear")]
        public async Task<IActionResult> GEN_Unidad_Crear([FromBody] GEN_Unidad_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Unidad_Crear(item), "GEN/GEN_Unidad_Crear"));
    }

        [HttpPost("GEN_Persona_Actualizar")]
        public async Task<IActionResult> GEN_Persona_Actualizar([FromBody] GEN_Persona_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Persona_Actualizar(item), "GEN/GEN_Persona_Actualizar"));
    }

        [AllowAnonymous]
        [HttpPost("GEN_Usuario_Verificar2FA")]
        public async Task<IActionResult> GEN_Usuario_Verificar2FA([FromBody] GEN_Usuario_Verificar2FA_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Usuario_Verificar2FA(item), "GEN/GEN_Usuario_Verificar2FA"));
    }

        [Authorize(Roles = "0")]
        [HttpPost("GEN_Usuario_ResetPasswordAdmin")]
        public async Task<IActionResult> GEN_Usuario_ResetPasswordAdmin([FromBody] GEN_Usuario_ResetPasswordAdmin_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Usuario_ResetPasswordAdmin(item), "GEN/GEN_Usuario_ResetPasswordAdmin"));
    }

        [Authorize(Roles = "0")]
        [HttpPost("GEN_RolOperacion_Crear")]
        public async Task<IActionResult> GEN_RolOperacion_Crear([FromBody] GEN_RolOperacion_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_RolOperacion_Crear(item), "GEN/GEN_RolOperacion_Crear"));
    }

        [HttpPost("GEN_Unidad_Leer")]
        public async Task<IActionResult> GEN_Unidad_Leer([FromBody] GEN_Unidad_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Unidad_Leer(item), "GEN/GEN_Unidad_Leer"));
    }

        [HttpPost("GEN_UsuarioAcceso_Registrar")]
        public async Task<IActionResult> GEN_UsuarioAcceso_Registrar([FromBody] GEN_UsuarioAcceso_Registrar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_UsuarioAcceso_Registrar(item), "GEN/GEN_UsuarioAcceso_Registrar"));
    }

        [HttpPost("GEN_PersonalUnidad_Leer")]
        public async Task<IActionResult> GEN_PersonalUnidad_Leer([FromBody] GEN_PersonalUnidad_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_PersonalUnidad_Leer(item), "GEN/GEN_PersonalUnidad_Leer"));
    }

        [HttpPost("GEN_UnidadDomicilio_Actualizar")]
        public async Task<IActionResult> GEN_UnidadDomicilio_Actualizar([FromBody] GEN_UnidadDomicilio_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_UnidadDomicilio_Actualizar(item), "GEN/GEN_UnidadDomicilio_Actualizar"));
    }

        [HttpPost("GEN_Persona_LeerPorCURP")]
        public async Task<IActionResult> GEN_Persona_LeerPorCURP([FromBody] GEN_Persona_LeerPorCURP_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Persona_LeerPorCURP(item), "GEN/GEN_Persona_LeerPorCURP"));
    }

        [HttpPost("GEN_Persona_Eliminar")]
        public async Task<IActionResult> GEN_Persona_Eliminar([FromBody] GEN_Persona_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Persona_Eliminar(item), "GEN/GEN_Persona_Eliminar"));
    }

        [HttpPost("GEN_Unidad_Actualizar")]
        public async Task<IActionResult> GEN_Unidad_Actualizar([FromBody] GEN_Unidad_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Unidad_Actualizar(item), "GEN/GEN_Unidad_Actualizar"));
    }

        [HttpPost("GEN_Usuario_ListarPorDelegacion")]
        public async Task<IActionResult> GEN_Usuario_ListarPorDelegacion([FromBody] GEN_Usuario_ListarPorDelegacion_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Usuario_ListarPorDelegacion(item), "GEN/GEN_Usuario_ListarPorDelegacion"));
    }

        [HttpPost("GEN_PersonalUnidad_Crear")]
        public async Task<IActionResult> GEN_PersonalUnidad_Crear([FromBody] GEN_PersonalUnidad_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_PersonalUnidad_Crear(item), "GEN/GEN_PersonalUnidad_Crear"));
    }

        [HttpPost("GEN_PersonalUnidad_Eliminar")]
        public async Task<IActionResult> GEN_PersonalUnidad_Eliminar([FromBody] GEN_PersonalUnidad_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_PersonalUnidad_Eliminar(item), "GEN/GEN_PersonalUnidad_Eliminar"));
    }

        [HttpPost("GEN_Persona_Crear")]
        public async Task<IActionResult> GEN_Persona_Crear([FromBody] GEN_Persona_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Persona_Crear(item), "GEN/GEN_Persona_Crear"));
    }

        [HttpPost("GEN_NinoUnidad_Leer")]
        public async Task<IActionResult> GEN_NinoUnidad_Leer([FromBody] GEN_NinoUnidad_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_NinoUnidad_Leer(item), "GEN/GEN_NinoUnidad_Leer"));
    }

        [HttpPost("GEN_AuditoriaNombreSP")]
        public async Task<IActionResult> GEN_AuditoriaNombreSP()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_AuditoriaNombreSP(), "GEN/GEN_AuditoriaNombreSP"));
    }

        [HttpPost("GEN_PersonalUnidad_Actualizar")]
        public async Task<IActionResult> GEN_PersonalUnidad_Actualizar([FromBody] GEN_PersonalUnidad_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_PersonalUnidad_Actualizar(item), "GEN/GEN_PersonalUnidad_Actualizar"));
    }

        [AllowAnonymous]
        [HttpPost("GEN_Usuario_Login")]
        public async Task<IActionResult> GEN_Usuario_Login([FromBody] GEN_Usuario_Login_DTO item)
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            if (!Helpers.LoginRateLimiter.IsAllowed(item.cUsuario, clientIp, out int retryAfter))
            {
                return StatusCode(429, new MIG.Utility.Response<object>
                {
                    status = false,
                    msg = $"Demasiados intentos de inicio de sesión para este usuario o red. Por favor espere {retryAfter} segundo(s) antes de reintentar."
                });
            }

            var response = await ResponseHelper.WrapAsync(() => _service.GEN_Usuario_Login(item), "GEN/GEN_Usuario_Login");
            if (response.status == true && response.value != null)
            {
                Helpers.LoginRateLimiter.ResetUserAttempts(item.cUsuario);
            }
            return Ok(response);
        }

        [HttpPost("GEN_Persona_Leer")]
        public async Task<IActionResult> GEN_Persona_Leer([FromBody] GEN_Persona_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Persona_Leer(item), "GEN/GEN_Persona_Leer"));
    }

        [HttpPost("GEN_PasswordMigrar")]
        public async Task<IActionResult> GEN_PasswordMigrar([FromBody] GEN_PasswordMigrar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_PasswordMigrar(item), "GEN/GEN_PasswordMigrar"));
    }

        [HttpPost("GEN_UnidadDomicilio_Leer")]
        public async Task<IActionResult> GEN_UnidadDomicilio_Leer([FromBody] GEN_UnidadDomicilio_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_UnidadDomicilio_Leer(item), "GEN/GEN_UnidadDomicilio_Leer"));
    }

        [Authorize(Roles = "0")]
        [HttpPost("GEN_RolOperacion_Actualizar")]
        public async Task<IActionResult> GEN_RolOperacion_Actualizar([FromBody] GEN_RolOperacion_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_RolOperacion_Actualizar(item), "GEN/GEN_RolOperacion_Actualizar"));
    }

        [HttpPost("GEN_AuditoriaLogin")]
        public async Task<IActionResult> GEN_AuditoriaLogin([FromBody] GEN_AuditoriaLogin_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_AuditoriaLogin(item), "GEN/GEN_AuditoriaLogin"));
    }

        [HttpPost("GEN_Unidad_Eliminar")]
        public async Task<IActionResult> GEN_Unidad_Eliminar([FromBody] GEN_Unidad_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Unidad_Eliminar(item), "GEN/GEN_Unidad_Eliminar"));
    }

        [HttpPost("GEN_UnidadDomicilio_Crear")]
        public async Task<IActionResult> GEN_UnidadDomicilio_Crear([FromBody] GEN_UnidadDomicilio_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_UnidadDomicilio_Crear(item), "GEN/GEN_UnidadDomicilio_Crear"));
    }

        [HttpPost("GEN_UsuarioGuarderia_Reactivar")]
        public async Task<IActionResult> GEN_UsuarioGuarderia_Reactivar([FromBody] GEN_UsuarioGuarderia_Reactivar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_UsuarioGuarderia_Reactivar(item), "GEN/GEN_UsuarioGuarderia_Reactivar"));
    }

        [HttpPost("GEN_Usuario_Leer")]
        public async Task<IActionResult> GEN_Usuario_Leer([FromBody] GEN_Usuario_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Usuario_Leer(item), "GEN/GEN_Usuario_Leer"));
    }

        [Authorize(Roles = "0")]
        [HttpPost("GEN_RolOperacion_Eliminar")]
        public async Task<IActionResult> GEN_RolOperacion_Eliminar([FromBody] GEN_RolOperacion_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_RolOperacion_Eliminar(item), "GEN/GEN_RolOperacion_Eliminar"));
    }

        [HttpPost("GEN_NinoUnidad_Actualizar")]
        public async Task<IActionResult> GEN_NinoUnidad_Actualizar([FromBody] GEN_NinoUnidad_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_NinoUnidad_Actualizar(item), "GEN/GEN_NinoUnidad_Actualizar"));
    }

        [HttpPost("GEN_UnidadDomicilio_Eliminar")]
        public async Task<IActionResult> GEN_UnidadDomicilio_Eliminar([FromBody] GEN_UnidadDomicilio_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_UnidadDomicilio_Eliminar(item), "GEN/GEN_UnidadDomicilio_Eliminar"));
    }

        [HttpPost("GEN_Usuario_CambiarPassword")]
        public async Task<IActionResult> GEN_Usuario_CambiarPassword([FromBody] GEN_Usuario_CambiarPassword_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_Usuario_CambiarPassword(item), "GEN/GEN_Usuario_CambiarPassword"));
        }

        [HttpPost("GEN_CatPuesto_Leer")]
        [HttpGet("GEN_CatPuesto_Leer")]
        public async Task<IActionResult> GEN_CatPuesto_Leer([FromBody] GEN_CatPuesto_Leer_DTO? item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_CatPuesto_Leer(item ?? new GEN_CatPuesto_Leer_DTO()), "GEN/GEN_CatPuesto_Leer"));
        }

        [HttpPost("GEN_CatPuesto_Crear")]
        public async Task<IActionResult> GEN_CatPuesto_Crear([FromBody] GEN_CatPuesto_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_CatPuesto_Crear(item), "GEN/GEN_CatPuesto_Crear"));
        }

        [HttpPost("GEN_CatPuesto_Actualizar")]
        public async Task<IActionResult> GEN_CatPuesto_Actualizar([FromBody] GEN_CatPuesto_Actualizar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.GEN_CatPuesto_Actualizar(item), "GEN/GEN_CatPuesto_Actualizar"));
        }
    }
}

