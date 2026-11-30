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
    [Route("api/VAC_Catalogos")]
    [ApiController]
    [Authorize]
    public class VAC_CatalogosController : BaseApiController
    {
        private readonly IVAC_CatalogosService _service;
        public VAC_CatalogosController(IVAC_CatalogosService service) { _service = service; }
        [HttpPut("Editar_VAC_CatEnfermedades")]
        public async Task<IActionResult> Editar_VAC_CatEnfermedades([FromBody] VAC_CatEnfermedadesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_VAC_CatEnfermedades(item), "VAC_Catalogos/Editar_VAC_CatEnfermedades"));
    }
        [HttpGet("Leer_VAC_CatEnfermedades")]
        public async Task<IActionResult> Leer_VAC_CatEnfermedades()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatEnfermedades(), "VAC_Catalogos/Leer_VAC_CatEnfermedades"));
    }
        [HttpGet("Leer_VAC_CatEnfermedades_Activo")]
        public async Task<IActionResult> Leer_VAC_CatEnfermedades_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatEnfermedades_Activo(), "VAC_Catalogos/Leer_VAC_CatEnfermedades_Activo"));
    }
        [HttpPost("Registro_VAC_CatEnfermedades")]
        public async Task<IActionResult> Registro_VAC_CatEnfermedades([FromBody] VAC_CatEnfermedadesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_VAC_CatEnfermedades(item), "VAC_Catalogos/Registro_VAC_CatEnfermedades"));
    }
        [HttpPut("Editar_VAC_CatMotivosJustificaciones")]
        public async Task<IActionResult> Editar_VAC_CatMotivosJustificaciones([FromBody] VAC_CatMotivosJustificacionesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_VAC_CatMotivosJustificaciones(item), "VAC_Catalogos/Editar_VAC_CatMotivosJustificaciones"));
    }
        [HttpGet("Leer_VAC_CatMotivosJustificaciones")]
        public async Task<IActionResult> Leer_VAC_CatMotivosJustificaciones()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatMotivosJustificaciones(), "VAC_Catalogos/Leer_VAC_CatMotivosJustificaciones"));
    }
        [HttpGet("Leer_VAC_CatMotivosJustificaciones_Activo")]
        public async Task<IActionResult> Leer_VAC_CatMotivosJustificaciones_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatMotivosJustificaciones_Activo(), "VAC_Catalogos/Leer_VAC_CatMotivosJustificaciones_Activo"));
    }
        [HttpPost("Registro_VAC_CatMotivosJustificaciones")]
        public async Task<IActionResult> Registro_VAC_CatMotivosJustificaciones([FromBody] VAC_CatMotivosJustificacionesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_VAC_CatMotivosJustificaciones(item), "VAC_Catalogos/Registro_VAC_CatMotivosJustificaciones"));
    }
        [HttpPut("Editar_VAC_CatPeriodoInvernal")]
        public async Task<IActionResult> Editar_VAC_CatPeriodoInvernal([FromBody] VAC_CatPeriodoInvernalDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_VAC_CatPeriodoInvernal(item), "VAC_Catalogos/Editar_VAC_CatPeriodoInvernal"));
    }
        [HttpGet("Leer_VAC_CatPeriodoInvernal")]
        public async Task<IActionResult> Leer_VAC_CatPeriodoInvernal()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatPeriodoInvernal(), "VAC_Catalogos/Leer_VAC_CatPeriodoInvernal"));
    }
        [HttpGet("Leer_VAC_CatPeriodoInvernal_Activo")]
        public async Task<IActionResult> Leer_VAC_CatPeriodoInvernal_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatPeriodoInvernal_Activo(), "VAC_Catalogos/Leer_VAC_CatPeriodoInvernal_Activo"));
    }
        [HttpPost("Registro_VAC_CatPeriodoInvernal")]
        public async Task<IActionResult> Registro_VAC_CatPeriodoInvernal([FromBody] VAC_CatPeriodoInvernalDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_VAC_CatPeriodoInvernal(item), "VAC_Catalogos/Registro_VAC_CatPeriodoInvernal"));
    }
        [HttpPut("Editar_VAC_CatReactivo")]
        public async Task<IActionResult> Editar_VAC_CatReactivo([FromBody] VAC_CatReactivoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_VAC_CatReactivo(item), "VAC_Catalogos/Editar_VAC_CatReactivo"));
    }
        [HttpGet("Leer_VAC_CatReactivo")]
        public async Task<IActionResult> Leer_VAC_CatReactivo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatReactivo(), "VAC_Catalogos/Leer_VAC_CatReactivo"));
    }
        [HttpGet("Leer_VAC_CatReactivo_Activo")]
        public async Task<IActionResult> Leer_VAC_CatReactivo_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_VAC_CatReactivo_Activo(), "VAC_Catalogos/Leer_VAC_CatReactivo_Activo"));
    }
        [HttpPost("Registro_VAC_CatReactivo")]
        public async Task<IActionResult> Registro_VAC_CatReactivo([FromBody] VAC_CatReactivoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_VAC_CatReactivo(item), "VAC_Catalogos/Registro_VAC_CatReactivo"));
    }
    }
}


