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
    public class VACController : BaseApiController
    {
        private readonly IVACService _service;

        public VACController(IVACService service)
        {
            _service = service;
        }

        [HttpPost("VAC_VacunaAplicada_Eliminar")]
        public async Task<IActionResult> VAC_VacunaAplicada_Eliminar([FromBody] VAC_VacunaAplicada_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_VacunaAplicada_Eliminar(item), "VAC/VAC_VacunaAplicada_Eliminar"));
    }

        [HttpPost("VAC_VacunaAplicada_Leer")]
        public async Task<IActionResult> VAC_VacunaAplicada_Leer([FromBody] VAC_VacunaAplicada_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_VacunaAplicada_Leer(item), "VAC/VAC_VacunaAplicada_Leer"));
    }

        [HttpPost("VAC_VacunaAplicada_Crear")]
        public async Task<IActionResult> VAC_VacunaAplicada_Crear([FromBody] VAC_VacunaAplicada_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_VacunaAplicada_Crear(item), "VAC/VAC_VacunaAplicada_Crear"));
    }

        [HttpPost("VAC_VacunaAplicada_Actualizar")]
        public async Task<IActionResult> VAC_VacunaAplicada_Actualizar([FromBody] VAC_VacunaAplicada_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_VacunaAplicada_Actualizar(item), "VAC/VAC_VacunaAplicada_Actualizar"));
    }

        [HttpPost("VAC_JustificacionNoVacuna_Eliminar")]
        public async Task<IActionResult> VAC_JustificacionNoVacuna_Eliminar([FromBody] VAC_JustificacionNoVacuna_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_JustificacionNoVacuna_Eliminar(item), "VAC/VAC_JustificacionNoVacuna_Eliminar"));
    }

        [HttpPost("VAC_JustificacionNoVacuna_Actualizar")]
        public async Task<IActionResult> VAC_JustificacionNoVacuna_Actualizar([FromBody] VAC_JustificacionNoVacuna_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_JustificacionNoVacuna_Actualizar(item), "VAC/VAC_JustificacionNoVacuna_Actualizar"));
    }

        [HttpPost("VAC_JustificacionNoVacuna_Crear")]
        public async Task<IActionResult> VAC_JustificacionNoVacuna_Crear([FromBody] VAC_JustificacionNoVacuna_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_JustificacionNoVacuna_Crear(item), "VAC/VAC_JustificacionNoVacuna_Crear"));
    }

        [HttpPost("VAC_JustificacionNoVacuna_Leer")]
        public async Task<IActionResult> VAC_JustificacionNoVacuna_Leer([FromBody] VAC_JustificacionNoVacuna_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.VAC_JustificacionNoVacuna_Leer(item), "VAC/VAC_JustificacionNoVacuna_Leer"));
    }

    }
}

