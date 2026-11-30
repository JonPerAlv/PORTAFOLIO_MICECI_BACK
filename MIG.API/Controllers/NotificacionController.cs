using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Threading.Tasks;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificacionController : BaseApiController
    {
        private readonly INotificacionService _service;

        public NotificacionController(INotificacionService service)
        {
            _service = service;
        }

        [HttpGet("ObtenerActivasPorUsuario")]
        public async Task<IActionResult> ObtenerActivasPorUsuario([FromQuery] int usuarioId, [FromQuery] int rolId)
        {
            return Ok(await ResponseHelper.WrapAsync(
                () => _service.ObtenerActivasPorUsuario(usuarioId, rolId),
                "Notificacion/ObtenerActivasPorUsuario"
            ));
        }

        [HttpPost("MarcarLeida")]
        public async Task<IActionResult> MarcarLeida([FromBody] MIG_NotificacionMarcarLeidaDTO dto)
        {
            return Ok(await ResponseHelper.WrapAsync(
                () => _service.MarcarLeida(dto),
                "Notificacion/MarcarLeida"
            ));
        }

        [HttpPost("Crear")]
        public async Task<IActionResult> Crear([FromBody] MIG_NotificacionCrearDTO dto)
        {
            return Ok(await ResponseHelper.WrapAsync(
                () => _service.Crear(dto),
                "Notificacion/Crear"
            ));
        }

        [HttpGet("ObtenerHistorialAdmin")]
        public async Task<IActionResult> ObtenerHistorialAdmin()
        {
            return Ok(await ResponseHelper.WrapAsync(
                () => _service.ObtenerHistorialAdmin(),
                "Notificacion/ObtenerHistorialAdmin"
            ));
        }

        [HttpGet("ObtenerRolesActivos")]
        public async Task<IActionResult> ObtenerRolesActivos()
        {
            return Ok(await ResponseHelper.WrapAsync(
                () => _service.ObtenerRolesActivos(),
                "Notificacion/ObtenerRolesActivos"
            ));
        }

        [HttpPost("Desactivar")]
        public async Task<IActionResult> Desactivar([FromQuery] int id)
        {
            return Ok(await ResponseHelper.WrapAsync(
                () => _service.Desactivar(id),
                "Notificacion/Desactivar"
            ));
        }
    }
}
