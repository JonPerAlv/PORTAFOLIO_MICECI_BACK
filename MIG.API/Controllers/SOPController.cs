using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using System.Linq;
using System.Threading.Tasks;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SOPController : BaseApiController
    {
        private readonly ISOPService _service;

        public SOPController(ISOPService service)
        {
            _service = service;
        }

        private int GetCurrentUserId()
        {
            return ObtenerIdUsuarioLogueado()
                ?? (int.TryParse(User.Claims.FirstOrDefault(c => c.Type == "iCveUsuario" || c.Type == "idUsuario" || c.Type == "sub" || c.Type == "nameid")?.Value, out var id) ? id : 1);
        }

        private bool EsUsuarioSoporteOCoordinador(bool requiereCoordinador = false)
        {
            var rol = ObtenerRolUsuarioLogueado();
            if (!rol.HasValue) return true;
            if (rol.Value == 0 || rol.Value == 25) return true;
            if (!requiereCoordinador && rol.Value == 24) return true;
            return false;
        }

        [HttpGet("Catalogos")]
        public async Task<IActionResult> Catalogos([FromQuery] bool incluirInactivos = false)
        {
            var userId = GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.Catalogos_Leer(userId, incluirInactivos), "SOP/Catalogos"));
        }

        [HttpGet("BuscarGuarderias")]
        public async Task<IActionResult> BuscarGuarderias(
            [FromQuery] string? busqueda,
            [FromQuery] string? cCveDelegacion,
            [FromQuery] bool soloConCasosAbiertos = false,
            [FromQuery] bool soloGuarderiasActivas = false,
            [FromQuery] bool soloEsquemaActivo = false,
            [FromQuery] string? cCveEsquema = null)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.BuscarGuarderias(busqueda, cCveDelegacion, soloConCasosAbiertos, soloGuarderiasActivas, soloEsquemaActivo, cCveEsquema), "SOP/BuscarGuarderias"));
        }

        [HttpGet("ExpedienteGuarderia/{iCveUnica:int}")]
        public async Task<IActionResult> ExpedienteGuarderia(int iCveUnica)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ExpedienteGuarderia_Leer(iCveUnica), "SOP/ExpedienteGuarderia"));
        }

        [HttpPost("Ticket/Guardar")]
        public async Task<IActionResult> GuardarTicket([FromBody] SOP_TicketGuardarRequestDTO item)
        {
            item.iCveUsuarioAtendio ??= GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.Ticket_Guardar(item), "SOP/TicketGuardar", null, "Soporte técnico registrado exitosamente."));
        }

        [HttpPost("Tickets/Consultar")]
        public async Task<IActionResult> ConsultarTickets([FromBody] SOP_TicketsFiltroDTO filtro)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Tickets_Consultar(filtro), "SOP/TicketsConsultar"));
        }

        [HttpPost("Dashboard/Resumen")]
        public async Task<IActionResult> DashboardResumen([FromBody] SOP_TicketsFiltroDTO filtro)
        {
            if (!EsUsuarioSoporteOCoordinador(requiereCoordinador: true)) return Forbid();
            return Ok(await ResponseHelper.WrapAsync(() => _service.Dashboard_Resumen(filtro), "SOP/DashboardResumen"));
        }

        [HttpPost("Catalogo/Guardar")]
        public async Task<IActionResult> GuardarCatalogo([FromBody] SOP_CatalogoGuardarRequestDTO item)
        {
            bool requiereCoord = item.TipoCatalogo != "KB";
            if (!EsUsuarioSoporteOCoordinador(requiereCoordinador: requiereCoord)) return Forbid();
            return Ok(await ResponseHelper.WrapAsync(() => _service.Catalogo_Guardar(item), "SOP/CatalogoGuardar", null, "Catálogo actualizado exitosamente."));
        }

        [HttpPost("Importar")]
        public async Task<IActionResult> Importar([FromBody] SOP_ImportacionRequestDTO item)
        {
            if (!EsUsuarioSoporteOCoordinador(requiereCoordinador: true)) return Forbid();
            item.iCveUsuario ??= GetCurrentUserId();
            return Ok(await ResponseHelper.WrapAsync(() => _service.ImportarDesdeOtraPlataforma(item), "SOP/Importar", null, "Importación procesada exitosamente."));
        }

        [HttpGet("BitacoraImportacion")]
        public async Task<IActionResult> BitacoraImportacion()
        {
            if (!EsUsuarioSoporteOCoordinador(requiereCoordinador: true)) return Forbid();
            return Ok(await ResponseHelper.WrapAsync(() => _service.BitacoraImportacion_Leer(), "SOP/BitacoraImportacion"));
        }
    }
}
