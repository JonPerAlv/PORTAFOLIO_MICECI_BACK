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
    [Route("api/CVMS_Catalogos")]
    [ApiController]
    [Authorize]
    public class CVMS_CatalogosController : BaseApiController
    {
        private readonly ICVMS_CatalogosService _service;
        public CVMS_CatalogosController(ICVMS_CatalogosService service) { _service = service; }
        [HttpPut("Editar_CVMS_CatDocumentos")]
        public async Task<IActionResult> Editar_CVMS_CatDocumentos([FromBody] CVMS_CatDocumentosDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatDocumentos(item), "CVMS_Catalogos/Editar_CVMS_CatDocumentos"));
    }
        [HttpGet("Leer_CVMS_CatDocumentos")]
        public async Task<IActionResult> Leer_CVMS_CatDocumentos()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatDocumentos(), "CVMS_Catalogos/Leer_CVMS_CatDocumentos"));
    }
        [HttpGet("Leer_CVMS_CatDocumentos_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatDocumentos_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatDocumentos_Activo(), "CVMS_Catalogos/Leer_CVMS_CatDocumentos_Activo"));
    }
        [HttpPost("Registro_CVMS_CatDocumentos")]
        public async Task<IActionResult> Registro_CVMS_CatDocumentos([FromBody] CVMS_CatDocumentosDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatDocumentos(item), "CVMS_Catalogos/Registro_CVMS_CatDocumentos"));
    }
        [HttpPut("Editar_CVMS_CatEstatus")]
        public async Task<IActionResult> Editar_CVMS_CatEstatus([FromBody] CVMS_CatEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatEstatus(item), "CVMS_Catalogos/Editar_CVMS_CatEstatus"));
    }
        [HttpGet("Leer_CVMS_CatEstatus")]
        public async Task<IActionResult> Leer_CVMS_CatEstatus()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatEstatus(), "CVMS_Catalogos/Leer_CVMS_CatEstatus"));
    }
        [HttpGet("Leer_CVMS_CatEstatus_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatEstatus_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatEstatus_Activo(), "CVMS_Catalogos/Leer_CVMS_CatEstatus_Activo"));
    }
        [HttpPost("Registro_CVMS_CatEstatus")]
        public async Task<IActionResult> Registro_CVMS_CatEstatus([FromBody] CVMS_CatEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatEstatus(item), "CVMS_Catalogos/Registro_CVMS_CatEstatus"));
    }
        [HttpPut("Editar_CVMS_CatInstalacionGAS")]
        public async Task<IActionResult> Editar_CVMS_CatInstalacionGAS([FromBody] CVMS_CatInstalacionGASDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatInstalacionGAS(item), "CVMS_Catalogos/Editar_CVMS_CatInstalacionGAS"));
    }
        [HttpGet("Leer_CVMS_CatInstalacionGAS")]
        public async Task<IActionResult> Leer_CVMS_CatInstalacionGAS()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatInstalacionGAS(), "CVMS_Catalogos/Leer_CVMS_CatInstalacionGAS"));
    }
        [HttpGet("Leer_CVMS_CatInstalacionGAS_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatInstalacionGAS_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatInstalacionGAS_Activo(), "CVMS_Catalogos/Leer_CVMS_CatInstalacionGAS_Activo"));
    }
        [HttpPost("Registro_CVMS_CatInstalacionGAS")]
        public async Task<IActionResult> Registro_CVMS_CatInstalacionGAS([FromBody] CVMS_CatInstalacionGASDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatInstalacionGAS(item), "CVMS_Catalogos/Registro_CVMS_CatInstalacionGAS"));
    }
        [HttpPut("Editar_CVMS_CatPregunta")]
        public async Task<IActionResult> Editar_CVMS_CatPregunta([FromBody] CVMS_CatPreguntaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatPregunta(item), "CVMS_Catalogos/Editar_CVMS_CatPregunta"));
    }
        [HttpGet("Leer_CVMS_CatPregunta")]
        public async Task<IActionResult> Leer_CVMS_CatPregunta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatPregunta(), "CVMS_Catalogos/Leer_CVMS_CatPregunta"));
    }
        [HttpGet("Leer_CVMS_CatPregunta_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatPregunta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatPregunta_Activo(), "CVMS_Catalogos/Leer_CVMS_CatPregunta_Activo"));
    }
        [HttpPost("Registro_CVMS_CatPregunta")]
        public async Task<IActionResult> Registro_CVMS_CatPregunta([FromBody] CVMS_CatPreguntaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatPregunta(item), "CVMS_Catalogos/Registro_CVMS_CatPregunta"));
    }
        [HttpPut("Editar_CVMS_CatPreguntaActivas")]
        public async Task<IActionResult> Editar_CVMS_CatPreguntaActivas([FromBody] CVMS_CatPreguntaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatPreguntaActivas(item), "CVMS_Catalogos/Editar_CVMS_CatPreguntaActivas"));
    }
        [HttpGet("Leer_CVMS_CatPreguntaActivas")]
        public async Task<IActionResult> Leer_CVMS_CatPreguntaActivas()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatPreguntaActivas(), "CVMS_Catalogos/Leer_CVMS_CatPreguntaActivas"));
    }
        [HttpGet("Leer_CVMS_CatPreguntaActivas_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatPreguntaActivas_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatPreguntaActivas_Activo(), "CVMS_Catalogos/Leer_CVMS_CatPreguntaActivas_Activo"));
    }
        [HttpPost("Registro_CVMS_CatPreguntaActivas")]
        public async Task<IActionResult> Registro_CVMS_CatPreguntaActivas([FromBody] CVMS_CatPreguntaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatPreguntaActivas(item), "CVMS_Catalogos/Registro_CVMS_CatPreguntaActivas"));
    }
        [HttpPut("Editar_CVMS_CatSeccion")]
        public async Task<IActionResult> Editar_CVMS_CatSeccion([FromBody] CVMS_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatSeccion(item), "CVMS_Catalogos/Editar_CVMS_CatSeccion"));
    }
        [HttpGet("Leer_CVMS_CatSeccion")]
        public async Task<IActionResult> Leer_CVMS_CatSeccion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatSeccion(), "CVMS_Catalogos/Leer_CVMS_CatSeccion"));
    }
        [HttpGet("Leer_CVMS_CatSeccion_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatSeccion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatSeccion_Activo(), "CVMS_Catalogos/Leer_CVMS_CatSeccion_Activo"));
    }
        [HttpPost("Registro_CVMS_CatSeccion")]
        public async Task<IActionResult> Registro_CVMS_CatSeccion([FromBody] CVMS_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatSeccion(item), "CVMS_Catalogos/Registro_CVMS_CatSeccion"));
    }
        [HttpPut("Editar_CVMS_CatSubSeccion")]
        public async Task<IActionResult> Editar_CVMS_CatSubSeccion([FromBody] CVMS_CatSubSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatSubSeccion(item), "CVMS_Catalogos/Editar_CVMS_CatSubSeccion"));
    }
        [HttpGet("Leer_CVMS_CatSubSeccion")]
        public async Task<IActionResult> Leer_CVMS_CatSubSeccion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatSubSeccion(), "CVMS_Catalogos/Leer_CVMS_CatSubSeccion"));
    }
        [HttpGet("Leer_CVMS_CatSubSeccion_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatSubSeccion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatSubSeccion_Activo(), "CVMS_Catalogos/Leer_CVMS_CatSubSeccion_Activo"));
    }
        [HttpPost("Registro_CVMS_CatSubSeccion")]
        public async Task<IActionResult> Registro_CVMS_CatSubSeccion([FromBody] CVMS_CatSubSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatSubSeccion(item), "CVMS_Catalogos/Registro_CVMS_CatSubSeccion"));
    }
        [HttpPut("Editar_CVMS_CatTipoDocumento")]
        public async Task<IActionResult> Editar_CVMS_CatTipoDocumento([FromBody] CVMS_CatTipoDocumentoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatTipoDocumento(item), "CVMS_Catalogos/Editar_CVMS_CatTipoDocumento"));
    }
        [HttpGet("Leer_CVMS_CatTipoDocumento")]
        public async Task<IActionResult> Leer_CVMS_CatTipoDocumento()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatTipoDocumento(), "CVMS_Catalogos/Leer_CVMS_CatTipoDocumento"));
    }
        [HttpGet("Leer_CVMS_CatTipoDocumento_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatTipoDocumento_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatTipoDocumento_Activo(), "CVMS_Catalogos/Leer_CVMS_CatTipoDocumento_Activo"));
    }
        [HttpPost("Registro_CVMS_CatTipoDocumento")]
        public async Task<IActionResult> Registro_CVMS_CatTipoDocumento([FromBody] CVMS_CatTipoDocumentoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatTipoDocumento(item), "CVMS_Catalogos/Registro_CVMS_CatTipoDocumento"));
    }
        [HttpPut("Editar_CVMS_CatTipoRespuesta")]
        public async Task<IActionResult> Editar_CVMS_CatTipoRespuesta([FromBody] CVMS_CatTipoRespuestaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatTipoRespuesta(item), "CVMS_Catalogos/Editar_CVMS_CatTipoRespuesta"));
    }
        [HttpGet("Leer_CVMS_CatTipoRespuesta")]
        public async Task<IActionResult> Leer_CVMS_CatTipoRespuesta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatTipoRespuesta(), "CVMS_Catalogos/Leer_CVMS_CatTipoRespuesta"));
    }
        [HttpGet("Leer_CVMS_CatTipoRespuesta_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatTipoRespuesta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatTipoRespuesta_Activo(), "CVMS_Catalogos/Leer_CVMS_CatTipoRespuesta_Activo"));
    }
        [HttpPost("Registro_CVMS_CatTipoRespuesta")]
        public async Task<IActionResult> Registro_CVMS_CatTipoRespuesta([FromBody] CVMS_CatTipoRespuestaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatTipoRespuesta(item), "CVMS_Catalogos/Registro_CVMS_CatTipoRespuesta"));
    }
        [HttpPut("Editar_CVMS_CatTipoRespuestaActivas")]
        public async Task<IActionResult> Editar_CVMS_CatTipoRespuestaActivas([FromBody] CVMS_CatTipoRespuestaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CVMS_CatTipoRespuestaActivas(item), "CVMS_Catalogos/Editar_CVMS_CatTipoRespuestaActivas"));
    }
        [HttpGet("Leer_CVMS_CatTipoRespuestaActivas")]
        public async Task<IActionResult> Leer_CVMS_CatTipoRespuestaActivas()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatTipoRespuestaActivas(), "CVMS_Catalogos/Leer_CVMS_CatTipoRespuestaActivas"));
    }
        [HttpGet("Leer_CVMS_CatTipoRespuestaActivas_Activo")]
        public async Task<IActionResult> Leer_CVMS_CatTipoRespuestaActivas_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CVMS_CatTipoRespuestaActivas_Activo(), "CVMS_Catalogos/Leer_CVMS_CatTipoRespuestaActivas_Activo"));
    }
        [HttpPost("Registro_CVMS_CatTipoRespuestaActivas")]
        public async Task<IActionResult> Registro_CVMS_CatTipoRespuestaActivas([FromBody] CVMS_CatTipoRespuestaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CVMS_CatTipoRespuestaActivas(item), "CVMS_Catalogos/Registro_CVMS_CatTipoRespuestaActivas"));
    }
    }
}


