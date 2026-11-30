using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
using MIG.API.Helpers;

namespace MIG.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UnidadesController : BaseApiController
    {
        private readonly IUnidadesService _service;

        public UnidadesController(IUnidadesService service)
        {
            _service = service;
        }

        [HttpGet("Unidades_LeerSalas")]
        public async Task<IActionResult> Unidades_LeerSalas()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Unidades_LeerSalas(), "Unidades/Unidadess_LeerSalas"));
        }

        [HttpGet("Unidades_LeerSalasOperacion")]
        public async Task<IActionResult> Unidades_LeerSalasOperacion()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Unidades_LeerSalasOperacion(), "Unidades/Unidadess_LeerSalasOperacion"));
        }

        [HttpGet("LeerDatosGuarderiaDomicilioTelefono/{iCveUnica}")]
        [HttpGet("LeerDatosGuarderia/{iCveUnica}")]
        public async Task<IActionResult> LeerDatosGuarderiaDomicilioTelefono(int iCveUnica)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.LeerDatosGuarderiaDomicilioTelefono(iCveUnica), "Unidades/LeerDatosGuarderiaDomicilioTelefono"));
        }

        [HttpGet("ListaDelegaciones")]
        public async Task<IActionResult> ListaDelegaciones()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ListaDelegaciones(), "Unidades/ListaDelegaciones"));
        }

        [HttpGet("ListaLocalidades/{cCveDelegacion}")]
        public async Task<IActionResult> ListaLocalidades(string cCveDelegacion)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ListaLocalidades(cCveDelegacion), "Unidades/ListaLocalidades"));
        }

        [HttpGet("ListaEsquemas")]
        public async Task<IActionResult> ListaEsquemas()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ListaEsquemas(), "Unidades/ListaEsquemas"));
        }

        [HttpGet("LeerUnidadesDomicilio")]
        public async Task<IActionResult> LeerUnidadesDomicilio([FromQuery] string? cCveDelegacion, [FromQuery] bool incluirInactivas = false)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.LeerUnidadesDomicilio(cCveDelegacion, incluirInactivas), "Unidades/LeerUnidadesDomicilio"));
        }

        [HttpPost("Unidades_Admin_Listar_Filtrado")]
        public async Task<IActionResult> Unidades_Admin_Listar_Filtrado([FromBody] MIG.DTO.Unidades_Admin_Listar_Filtrado_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Unidades_Admin_Listar_Filtrado(item), "Unidades/Unidades_Admin_Listar_Filtrado"));
        }

        [HttpPost("Unidades_Admin_Crear")]
        public async Task<IActionResult> Unidades_Admin_Crear([FromBody] MIG.DTO.Unidades_Admin_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Unidades_Admin_Crear(item), "Unidades/Unidades_Admin_Crear"));
        }

        [HttpPost("Unidades_Admin_Actualizar")]
        public async Task<IActionResult> Unidades_Admin_Actualizar([FromBody] MIG.DTO.Unidades_Admin_Actualizar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Unidades_Admin_Actualizar(item), "Unidades/Unidades_Admin_Actualizar"));
        }

        [HttpPost("CatDelegaciones_Admin_Guardar")]
        public async Task<IActionResult> CatDelegaciones_Admin_Guardar([FromBody] MIG.DTO.CatDelegaciones_Admin_Guardar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CatDelegaciones_Admin_Guardar(item), "Unidades/CatDelegaciones_Admin_Guardar"));
        }

        [HttpPost("CatLocalidades_Admin_Guardar")]
        public async Task<IActionResult> CatLocalidades_Admin_Guardar([FromBody] MIG.DTO.CatLocalidades_Admin_Guardar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CatLocalidades_Admin_Guardar(item), "Unidades/CatLocalidades_Admin_Guardar"));
        }

        [HttpPost("CatEsquema_Admin_Guardar")]
        public async Task<IActionResult> CatEsquema_Admin_Guardar([FromBody] MIG.DTO.CatEsquema_Admin_Guardar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CatEsquema_Admin_Guardar(item), "Unidades/CatEsquema_Admin_Guardar"));
        }

        [HttpPost("ValidarCargaMasiva")]
        public async Task<IActionResult> ValidarCargaMasiva([FromBody] List<UnidadExcelItemDTO> items)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.ValidarCargaMasiva(items), "Unidades/ValidarCargaMasiva"));
        }

        [HttpPost("AplicarConciliacionMasiva")]
        public async Task<IActionResult> AplicarConciliacionMasiva([FromBody] UnidadesAplicarConciliacionDTO request)
        {
            int idUsuario = ObtenerIdUsuarioLogueado() ?? 1;
            return Ok(await ResponseHelper.WrapAsync(() => _service.AplicarConciliacionMasiva(request, idUsuario), "Unidades/AplicarConciliacionMasiva"));
        }
    }
}
