using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MIG.API.Helpers;
using MIG.BLL.Servicios.Contrato;
using MIG.DTO;

namespace MIG.API.Controllers
{
    [Route("api/MPS_Catalogos")]
    [ApiController]
    [Authorize]
    public class MPS_CatalogosController : BaseApiController
    {
        private readonly IMPS_CatalogosService _service;
        public MPS_CatalogosController(IMPS_CatalogosService service) { _service = service; }
        [HttpPut("Editar_MPS_CatEstatusVisita")]
        public async Task<IActionResult> Editar_MPS_CatEstatusVisita([FromBody] MPS_CatEstatusVisitaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_MPS_CatEstatusVisita(item), "MPS_Catalogos/Editar_MPS_CatEstatusVisita"));
    }
        [HttpGet("Leer_MPS_CatEstatusVisita")]
        public async Task<IActionResult> Leer_MPS_CatEstatusVisita()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatEstatusVisita(), "MPS_Catalogos/Leer_MPS_CatEstatusVisita"));
    }
        [HttpGet("Leer_MPS_CatEstatusVisita_Activo")]
        public async Task<IActionResult> Leer_MPS_CatEstatusVisita_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatEstatusVisita_Activo(), "MPS_Catalogos/Leer_MPS_CatEstatusVisita_Activo"));
    }
        [HttpPost("Registro_MPS_CatEstatusVisita")]
        public async Task<IActionResult> Registro_MPS_CatEstatusVisita([FromBody] MPS_CatEstatusVisitaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_MPS_CatEstatusVisita(item), "MPS_Catalogos/Registro_MPS_CatEstatusVisita"));
    }
        [HttpPut("Editar_MPS_CatPregunta")]
        public async Task<IActionResult> Editar_MPS_CatPregunta([FromBody] MPS_CatPreguntaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_MPS_CatPregunta(item), "MPS_Catalogos/Editar_MPS_CatPregunta"));
    }
        [HttpGet("Leer_MPS_CatPregunta")]
        public async Task<IActionResult> Leer_MPS_CatPregunta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatPregunta(), "MPS_Catalogos/Leer_MPS_CatPregunta"));
    }
        [HttpGet("Leer_MPS_CatPregunta_Activo")]
        public async Task<IActionResult> Leer_MPS_CatPregunta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatPregunta_Activo(), "MPS_Catalogos/Leer_MPS_CatPregunta_Activo"));
    }
        [HttpPost("Registro_MPS_CatPregunta")]
        public async Task<IActionResult> Registro_MPS_CatPregunta([FromBody] MPS_CatPreguntaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_MPS_CatPregunta(item), "MPS_Catalogos/Registro_MPS_CatPregunta"));
    }
        [HttpPut("Editar_MPS_CatPreguntaActivas")]
        public async Task<IActionResult> Editar_MPS_CatPreguntaActivas([FromBody] MPS_CatPreguntaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_MPS_CatPreguntaActivas(item), "MPS_Catalogos/Editar_MPS_CatPreguntaActivas"));
    }
        [HttpGet("Leer_MPS_CatPreguntaActivas")]
        public async Task<IActionResult> Leer_MPS_CatPreguntaActivas()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatPreguntaActivas(), "MPS_Catalogos/Leer_MPS_CatPreguntaActivas"));
    }
        [HttpGet("Leer_MPS_CatPreguntaActivas_Activo")]
        public async Task<IActionResult> Leer_MPS_CatPreguntaActivas_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatPreguntaActivas_Activo(), "MPS_Catalogos/Leer_MPS_CatPreguntaActivas_Activo"));
    }
        [HttpPost("Registro_MPS_CatPreguntaActivas")]
        public async Task<IActionResult> Registro_MPS_CatPreguntaActivas([FromBody] MPS_CatPreguntaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_MPS_CatPreguntaActivas(item), "MPS_Catalogos/Registro_MPS_CatPreguntaActivas"));
    }
        [HttpPut("Editar_MPS_CatSeccion")]
        public async Task<IActionResult> Editar_MPS_CatSeccion([FromBody] MPS_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_MPS_CatSeccion(item), "MPS_Catalogos/Editar_MPS_CatSeccion"));
    }
        [HttpGet("Leer_MPS_CatSeccion")]
        public async Task<IActionResult> Leer_MPS_CatSeccion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatSeccion(), "MPS_Catalogos/Leer_MPS_CatSeccion"));
    }
        [HttpGet("Leer_MPS_CatSeccion_Activo")]
        public async Task<IActionResult> Leer_MPS_CatSeccion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatSeccion_Activo(), "MPS_Catalogos/Leer_MPS_CatSeccion_Activo"));
    }
        [HttpPost("Registro_MPS_CatSeccion")]
        public async Task<IActionResult> Registro_MPS_CatSeccion([FromBody] MPS_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_MPS_CatSeccion(item), "MPS_Catalogos/Registro_MPS_CatSeccion"));
    }
        [HttpPut("Editar_MPS_CatTipoRespuesta")]
        public async Task<IActionResult> Editar_MPS_CatTipoRespuesta([FromBody] MPS_CatTipoRespuestaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_MPS_CatTipoRespuesta(item), "MPS_Catalogos/Editar_MPS_CatTipoRespuesta"));
    }
        [HttpGet("Leer_MPS_CatTipoRespuesta")]
        public async Task<IActionResult> Leer_MPS_CatTipoRespuesta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatTipoRespuesta(), "MPS_Catalogos/Leer_MPS_CatTipoRespuesta"));
    }
        [HttpGet("Leer_MPS_CatTipoRespuesta_Activo")]
        public async Task<IActionResult> Leer_MPS_CatTipoRespuesta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatTipoRespuesta_Activo(), "MPS_Catalogos/Leer_MPS_CatTipoRespuesta_Activo"));
    }
        [HttpPost("Registro_MPS_CatTipoRespuesta")]
        public async Task<IActionResult> Registro_MPS_CatTipoRespuesta([FromBody] MPS_CatTipoRespuestaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_MPS_CatTipoRespuesta(item), "MPS_Catalogos/Registro_MPS_CatTipoRespuesta"));
    }
        [HttpPut("Editar_MPS_CatTipoRespuestaActivas")]
        public async Task<IActionResult> Editar_MPS_CatTipoRespuestaActivas([FromBody] MPS_CatTipoRespuestaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_MPS_CatTipoRespuestaActivas(item), "MPS_Catalogos/Editar_MPS_CatTipoRespuestaActivas"));
    }
        [HttpGet("Leer_MPS_CatTipoRespuestaActivas")]
        public async Task<IActionResult> Leer_MPS_CatTipoRespuestaActivas()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatTipoRespuestaActivas(), "MPS_Catalogos/Leer_MPS_CatTipoRespuestaActivas"));
    }
        [HttpGet("Leer_MPS_CatTipoRespuestaActivas_Activo")]
        public async Task<IActionResult> Leer_MPS_CatTipoRespuestaActivas_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_MPS_CatTipoRespuestaActivas_Activo(), "MPS_Catalogos/Leer_MPS_CatTipoRespuestaActivas_Activo"));
    }
        [HttpPost("Registro_MPS_CatTipoRespuestaActivas")]
        public async Task<IActionResult> Registro_MPS_CatTipoRespuestaActivas([FromBody] MPS_CatTipoRespuestaActivasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_MPS_CatTipoRespuestaActivas(item), "MPS_Catalogos/Registro_MPS_CatTipoRespuestaActivas"));
    }
    }
}


