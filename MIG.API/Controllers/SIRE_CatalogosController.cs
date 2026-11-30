using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

using MIG.API.Helpers;
using System.Collections.Generic;

using MIG.API.Helpers;
using System.Threading.Tasks;

using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;

namespace MIG.API.Controllers
{
    [Route("api/SIRE_Catalogos")]
    [ApiController]
    [Authorize]
    public class SIRE_CatalogosController : BaseApiController
    {
        private readonly ISIRE_CatalogosService _service;
        public SIRE_CatalogosController(ISIRE_CatalogosService service) { _service = service; }
        [HttpPut("Editar_SIRE_CatEstatusFirma")]
        public async Task<IActionResult> Editar_SIRE_CatEstatusFirma([FromBody] SIRE_CatEstatusFirmaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIRE_CatEstatusFirma(item), "SIRE_Catalogos/Editar_SIRE_CatEstatusFirma"));
    }
        [HttpGet("Leer_SIRE_CatEstatusFirma")]
        public async Task<IActionResult> Leer_SIRE_CatEstatusFirma()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatEstatusFirma(), "SIRE_Catalogos/Leer_SIRE_CatEstatusFirma"));
    }
        [HttpGet("Leer_SIRE_CatEstatusFirma_Activo")]
        public async Task<IActionResult> Leer_SIRE_CatEstatusFirma_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatEstatusFirma_Activo(), "SIRE_Catalogos/Leer_SIRE_CatEstatusFirma_Activo"));
    }
        [HttpPost("Registro_SIRE_CatEstatusFirma")]
        public async Task<IActionResult> Registro_SIRE_CatEstatusFirma([FromBody] SIRE_CatEstatusFirmaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIRE_CatEstatusFirma(item), "SIRE_Catalogos/Registro_SIRE_CatEstatusFirma"));
    }
        [HttpPut("Editar_SIRE_CatEstatusGeneral")]
        public async Task<IActionResult> Editar_SIRE_CatEstatusGeneral([FromBody] SIRE_CatEstatusGeneralDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIRE_CatEstatusGeneral(item), "SIRE_Catalogos/Editar_SIRE_CatEstatusGeneral"));
    }
        [HttpGet("Leer_SIRE_CatEstatusGeneral")]
        public async Task<IActionResult> Leer_SIRE_CatEstatusGeneral()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatEstatusGeneral(), "SIRE_Catalogos/Leer_SIRE_CatEstatusGeneral"));
    }
        [HttpGet("Leer_SIRE_CatEstatusGeneral_Activo")]
        public async Task<IActionResult> Leer_SIRE_CatEstatusGeneral_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatEstatusGeneral_Activo(), "SIRE_Catalogos/Leer_SIRE_CatEstatusGeneral_Activo"));
    }
        [HttpPost("Registro_SIRE_CatEstatusGeneral")]
        public async Task<IActionResult> Registro_SIRE_CatEstatusGeneral([FromBody] SIRE_CatEstatusGeneralDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIRE_CatEstatusGeneral(item), "SIRE_Catalogos/Registro_SIRE_CatEstatusGeneral"));
    }
        [HttpPut("Editar_SIRE_CatEstatusRegistro")]
        public async Task<IActionResult> Editar_SIRE_CatEstatusRegistro([FromBody] SIRE_CatEstatusRegistroDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIRE_CatEstatusRegistro(item), "SIRE_Catalogos/Editar_SIRE_CatEstatusRegistro"));
    }
        [HttpGet("Leer_SIRE_CatEstatusRegistro")]
        public async Task<IActionResult> Leer_SIRE_CatEstatusRegistro()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatEstatusRegistro(), "SIRE_Catalogos/Leer_SIRE_CatEstatusRegistro"));
    }
        [HttpGet("Leer_SIRE_CatEstatusRegistro_Activo")]
        public async Task<IActionResult> Leer_SIRE_CatEstatusRegistro_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatEstatusRegistro_Activo(), "SIRE_Catalogos/Leer_SIRE_CatEstatusRegistro_Activo"));
    }
        [HttpPost("Registro_SIRE_CatEstatusRegistro")]
        public async Task<IActionResult> Registro_SIRE_CatEstatusRegistro([FromBody] SIRE_CatEstatusRegistroDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIRE_CatEstatusRegistro(item), "SIRE_Catalogos/Registro_SIRE_CatEstatusRegistro"));
    }
        [HttpPut("Editar_SIRE_CatPeriodosProgramacion")]
        public async Task<IActionResult> Editar_SIRE_CatPeriodosProgramacion([FromBody] SIRE_CatPeriodosProgramacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIRE_CatPeriodosProgramacion(item), "SIRE_Catalogos/Editar_SIRE_CatPeriodosProgramacion"));
    }
        [HttpGet("Leer_SIRE_CatPeriodosProgramacion")]
        public async Task<IActionResult> Leer_SIRE_CatPeriodosProgramacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatPeriodosProgramacion(), "SIRE_Catalogos/Leer_SIRE_CatPeriodosProgramacion"));
    }
        [HttpGet("Leer_SIRE_CatPeriodosProgramacion_Activo")]
        public async Task<IActionResult> Leer_SIRE_CatPeriodosProgramacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatPeriodosProgramacion_Activo(), "SIRE_Catalogos/Leer_SIRE_CatPeriodosProgramacion_Activo"));
    }
        [HttpPost("Registro_SIRE_CatPeriodosProgramacion")]
        public async Task<IActionResult> Registro_SIRE_CatPeriodosProgramacion([FromBody] SIRE_CatPeriodosProgramacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIRE_CatPeriodosProgramacion(item), "SIRE_Catalogos/Registro_SIRE_CatPeriodosProgramacion"));
    }
        [HttpPut("Editar_SIRE_CatTipoObservador")]
        public async Task<IActionResult> Editar_SIRE_CatTipoObservador([FromBody] SIRE_CatTipoObservadorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIRE_CatTipoObservador(item), "SIRE_Catalogos/Editar_SIRE_CatTipoObservador"));
    }
        [HttpGet("Leer_SIRE_CatTipoObservador")]
        public async Task<IActionResult> Leer_SIRE_CatTipoObservador()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatTipoObservador(), "SIRE_Catalogos/Leer_SIRE_CatTipoObservador"));
    }
        [HttpGet("Leer_SIRE_CatTipoObservador_Activo")]
        public async Task<IActionResult> Leer_SIRE_CatTipoObservador_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatTipoObservador_Activo(), "SIRE_Catalogos/Leer_SIRE_CatTipoObservador_Activo"));
    }
        [HttpPost("Registro_SIRE_CatTipoObservador")]
        public async Task<IActionResult> Registro_SIRE_CatTipoObservador([FromBody] SIRE_CatTipoObservadorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIRE_CatTipoObservador(item), "SIRE_Catalogos/Registro_SIRE_CatTipoObservador"));
    }
        [HttpPut("Editar_SIRE_CatTipoRegistroRiesgo")]
        public async Task<IActionResult> Editar_SIRE_CatTipoRegistroRiesgo([FromBody] SIRE_CatTipoRegistroRiesgoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIRE_CatTipoRegistroRiesgo(item), "SIRE_Catalogos/Editar_SIRE_CatTipoRegistroRiesgo"));
    }
        [HttpGet("Leer_SIRE_CatTipoRegistroRiesgo")]
        public async Task<IActionResult> Leer_SIRE_CatTipoRegistroRiesgo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatTipoRegistroRiesgo(), "SIRE_Catalogos/Leer_SIRE_CatTipoRegistroRiesgo"));
    }
        [HttpGet("Leer_SIRE_CatTipoRegistroRiesgo_Activo")]
        public async Task<IActionResult> Leer_SIRE_CatTipoRegistroRiesgo_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatTipoRegistroRiesgo_Activo(), "SIRE_Catalogos/Leer_SIRE_CatTipoRegistroRiesgo_Activo"));
    }
        [HttpPost("Registro_SIRE_CatTipoRegistroRiesgo")]
        public async Task<IActionResult> Registro_SIRE_CatTipoRegistroRiesgo([FromBody] SIRE_CatTipoRegistroRiesgoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIRE_CatTipoRegistroRiesgo(item), "SIRE_Catalogos/Registro_SIRE_CatTipoRegistroRiesgo"));
    }
        [HttpPut("Editar_SIRE_CatTipoRiesgo")]
        public async Task<IActionResult> Editar_SIRE_CatTipoRiesgo([FromBody] SIRE_CatTipoRiesgoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIRE_CatTipoRiesgo(item), "SIRE_Catalogos/Editar_SIRE_CatTipoRiesgo"));
    }
        [HttpGet("Leer_SIRE_CatTipoRiesgo")]
        public async Task<IActionResult> Leer_SIRE_CatTipoRiesgo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatTipoRiesgo(), "SIRE_Catalogos/Leer_SIRE_CatTipoRiesgo"));
    }
        [HttpGet("Leer_SIRE_CatTipoRiesgo_Activo")]
        public async Task<IActionResult> Leer_SIRE_CatTipoRiesgo_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIRE_CatTipoRiesgo_Activo(), "SIRE_Catalogos/Leer_SIRE_CatTipoRiesgo_Activo"));
    }
        [HttpPost("Registro_SIRE_CatTipoRiesgo")]
        public async Task<IActionResult> Registro_SIRE_CatTipoRiesgo([FromBody] SIRE_CatTipoRiesgoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIRE_CatTipoRiesgo(item), "SIRE_Catalogos/Registro_SIRE_CatTipoRiesgo"));
    }
    }
}


