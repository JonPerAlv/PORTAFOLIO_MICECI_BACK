using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Collections.Generic;

using MIG.API.Helpers;
using System.Threading.Tasks;


using MIG.API.Helpers;
namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsuarioController : BaseApiController
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpPost("Usuarios_CambiarPassword")]
        public async Task<IActionResult> Usuarios_CambiarPassword([FromBody] Usuarios_CambiarPassword_DTO item)
        {
            // Seguridad: Si el usuario está autenticado vía JWT, utilizar su ID del token
            var idToken = ObtenerIdUsuarioLogueado();
            if (idToken.HasValue && idToken.Value > 0)
            {
                item.iCveUsuario = idToken.Value;
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.Usuarios_CambiarPassword(item), "Usuario/Usuarios_CambiarPassword"));
        }

        [HttpPost("Usuarios_ResetPasswordAdmin")]
        public async Task<IActionResult> Usuarios_ResetPasswordAdmin([FromBody] Usuarios_ResetPasswordAdmin_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Usuarios_ResetPasswordAdmin(item), "Usuario/Usuarios_ResetPasswordAdmin"));
    }

    }
}

