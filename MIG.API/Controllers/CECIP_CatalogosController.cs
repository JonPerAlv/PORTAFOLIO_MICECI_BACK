using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

using MIG.API.Helpers;
using System.Collections.Generic;

using System.Threading.Tasks;

using MIG.BLL.Servicios.Contrato;
using MIG.DTO;
namespace MIG.API.Controllers
{
    [Route("api/CECIP_Catalogos")]
    [ApiController]
    [Authorize]
    public class CECIP_CatalogosController : BaseApiController
    {
        private readonly ICECIP_CatalogosService _service;
        public CECIP_CatalogosController(ICECIP_CatalogosService service) { _service = service; }
        [HttpPut("Editar_CECIP_CatDireccionResponsable")]
        public async Task<IActionResult> Editar_CECIP_CatDireccionResponsable([FromBody] CECIP_CatDireccionResponsableDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatDireccionResponsable(item), "CECIP_Catalogos/Editar_CECIP_CatDireccionResponsable"));
    }
        [HttpGet("Leer_CECIP_CatDireccionResponsable")]
        public async Task<IActionResult> Leer_CECIP_CatDireccionResponsable()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatDireccionResponsable(), "CECIP_Catalogos/Leer_CECIP_CatDireccionResponsable"));
    }
        [HttpGet("Leer_CECIP_CatDireccionResponsable_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatDireccionResponsable_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatDireccionResponsable_Activo(), "CECIP_Catalogos/Leer_CECIP_CatDireccionResponsable_Activo"));
    }
        [HttpPost("Registro_CECIP_CatDireccionResponsable")]
        public async Task<IActionResult> Registro_CECIP_CatDireccionResponsable([FromBody] CECIP_CatDireccionResponsableDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatDireccionResponsable(item), "CECIP_Catalogos/Registro_CECIP_CatDireccionResponsable"));
    }
        [HttpPut("Editar_CECIP_CatDonTipoDonante")]
        public async Task<IActionResult> Editar_CECIP_CatDonTipoDonante([FromBody] CECIP_CatDonTipoDonanteDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatDonTipoDonante(item), "CECIP_Catalogos/Editar_CECIP_CatDonTipoDonante"));
    }
        [HttpGet("Leer_CECIP_CatDonTipoDonante")]
        public async Task<IActionResult> Leer_CECIP_CatDonTipoDonante()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatDonTipoDonante(), "CECIP_Catalogos/Leer_CECIP_CatDonTipoDonante"));
    }
        [HttpGet("Leer_CECIP_CatDonTipoDonante_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatDonTipoDonante_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatDonTipoDonante_Activo(), "CECIP_Catalogos/Leer_CECIP_CatDonTipoDonante_Activo"));
    }
        [HttpPost("Registro_CECIP_CatDonTipoDonante")]
        public async Task<IActionResult> Registro_CECIP_CatDonTipoDonante([FromBody] CECIP_CatDonTipoDonanteDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatDonTipoDonante(item), "CECIP_Catalogos/Registro_CECIP_CatDonTipoDonante"));
    }
        [HttpPut("Editar_CECIP_CatEstatusObservacion")]
        public async Task<IActionResult> Editar_CECIP_CatEstatusObservacion([FromBody] CECIP_CatEstatusObservacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatEstatusObservacion(item), "CECIP_Catalogos/Editar_CECIP_CatEstatusObservacion"));
    }
        [HttpGet("Leer_CECIP_CatEstatusObservacion")]
        public async Task<IActionResult> Leer_CECIP_CatEstatusObservacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatEstatusObservacion(), "CECIP_Catalogos/Leer_CECIP_CatEstatusObservacion"));
    }
        [HttpGet("Leer_CECIP_CatEstatusObservacion_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatEstatusObservacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatEstatusObservacion_Activo(), "CECIP_Catalogos/Leer_CECIP_CatEstatusObservacion_Activo"));
    }
        [HttpPost("Registro_CECIP_CatEstatusObservacion")]
        public async Task<IActionResult> Registro_CECIP_CatEstatusObservacion([FromBody] CECIP_CatEstatusObservacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatEstatusObservacion(item), "CECIP_Catalogos/Registro_CECIP_CatEstatusObservacion"));
    }
        [HttpPut("Editar_CECIP_CatEstatusProyecto")]
        public async Task<IActionResult> Editar_CECIP_CatEstatusProyecto([FromBody] CECIP_CatEstatusProyectoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatEstatusProyecto(item), "CECIP_Catalogos/Editar_CECIP_CatEstatusProyecto"));
    }
        [HttpGet("Leer_CECIP_CatEstatusProyecto")]
        public async Task<IActionResult> Leer_CECIP_CatEstatusProyecto()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatEstatusProyecto(), "CECIP_Catalogos/Leer_CECIP_CatEstatusProyecto"));
    }
        [HttpGet("Leer_CECIP_CatEstatusProyecto_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatEstatusProyecto_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatEstatusProyecto_Activo(), "CECIP_Catalogos/Leer_CECIP_CatEstatusProyecto_Activo"));
    }
        [HttpPost("Registro_CECIP_CatEstatusProyecto")]
        public async Task<IActionResult> Registro_CECIP_CatEstatusProyecto([FromBody] CECIP_CatEstatusProyectoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatEstatusProyecto(item), "CECIP_Catalogos/Registro_CECIP_CatEstatusProyecto"));
    }
        [HttpPut("Editar_CECIP_CatEstatusTransicion")]
        public async Task<IActionResult> Editar_CECIP_CatEstatusTransicion([FromBody] CECIP_CatEstatusTransicionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatEstatusTransicion(item), "CECIP_Catalogos/Editar_CECIP_CatEstatusTransicion"));
    }
        [HttpGet("Leer_CECIP_CatEstatusTransicion")]
        public async Task<IActionResult> Leer_CECIP_CatEstatusTransicion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatEstatusTransicion(), "CECIP_Catalogos/Leer_CECIP_CatEstatusTransicion"));
    }
        [HttpGet("Leer_CECIP_CatEstatusTransicion_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatEstatusTransicion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatEstatusTransicion_Activo(), "CECIP_Catalogos/Leer_CECIP_CatEstatusTransicion_Activo"));
    }
        [HttpPost("Registro_CECIP_CatEstatusTransicion")]
        public async Task<IActionResult> Registro_CECIP_CatEstatusTransicion([FromBody] CECIP_CatEstatusTransicionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatEstatusTransicion(item), "CECIP_Catalogos/Registro_CECIP_CatEstatusTransicion"));
    }
        [HttpPut("Editar_CECIP_CatFase")]
        public async Task<IActionResult> Editar_CECIP_CatFase([FromBody] CECIP_CatFaseDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatFase(item), "CECIP_Catalogos/Editar_CECIP_CatFase"));
    }
        [HttpGet("Leer_CECIP_CatFase")]
        public async Task<IActionResult> Leer_CECIP_CatFase()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatFase(), "CECIP_Catalogos/Leer_CECIP_CatFase"));
    }
        [HttpGet("Leer_CECIP_CatFase_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatFase_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatFase_Activo(), "CECIP_Catalogos/Leer_CECIP_CatFase_Activo"));
    }
        [HttpPost("Registro_CECIP_CatFase")]
        public async Task<IActionResult> Registro_CECIP_CatFase([FromBody] CECIP_CatFaseDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatFase(item), "CECIP_Catalogos/Registro_CECIP_CatFase"));
    }
        [HttpPut("Editar_CECIP_CatMeta")]
        public async Task<IActionResult> Editar_CECIP_CatMeta([FromBody] CECIP_CatMetaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatMeta(item), "CECIP_Catalogos/Editar_CECIP_CatMeta"));
    }
        [HttpGet("Leer_CECIP_CatMeta")]
        public async Task<IActionResult> Leer_CECIP_CatMeta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatMeta(), "CECIP_Catalogos/Leer_CECIP_CatMeta"));
    }
        [HttpGet("Leer_CECIP_CatMeta_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatMeta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatMeta_Activo(), "CECIP_Catalogos/Leer_CECIP_CatMeta_Activo"));
    }
        [HttpPost("Registro_CECIP_CatMeta")]
        public async Task<IActionResult> Registro_CECIP_CatMeta([FromBody] CECIP_CatMetaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatMeta(item), "CECIP_Catalogos/Registro_CECIP_CatMeta"));
    }
        [HttpPut("Editar_CECIP_CatMetaAnual")]
        public async Task<IActionResult> Editar_CECIP_CatMetaAnual([FromBody] CECIP_CatMetaAnualDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatMetaAnual(item), "CECIP_Catalogos/Editar_CECIP_CatMetaAnual"));
    }
        [HttpGet("Leer_CECIP_CatMetaAnual")]
        public async Task<IActionResult> Leer_CECIP_CatMetaAnual()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatMetaAnual(), "CECIP_Catalogos/Leer_CECIP_CatMetaAnual"));
    }
        [HttpGet("Leer_CECIP_CatMetaAnual_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatMetaAnual_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatMetaAnual_Activo(), "CECIP_Catalogos/Leer_CECIP_CatMetaAnual_Activo"));
    }
        [HttpPost("Registro_CECIP_CatMetaAnual")]
        public async Task<IActionResult> Registro_CECIP_CatMetaAnual([FromBody] CECIP_CatMetaAnualDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatMetaAnual(item), "CECIP_Catalogos/Registro_CECIP_CatMetaAnual"));
    }
        [HttpPut("Editar_CECIP_CatOpcionesRespuesta")]
        public async Task<IActionResult> Editar_CECIP_CatOpcionesRespuesta([FromBody] CECIP_CatOpcionesRespuestaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatOpcionesRespuesta(item), "CECIP_Catalogos/Editar_CECIP_CatOpcionesRespuesta"));
    }
        [HttpGet("Leer_CECIP_CatOpcionesRespuesta")]
        public async Task<IActionResult> Leer_CECIP_CatOpcionesRespuesta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatOpcionesRespuesta(), "CECIP_Catalogos/Leer_CECIP_CatOpcionesRespuesta"));
    }
        [HttpGet("Leer_CECIP_CatOpcionesRespuesta_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatOpcionesRespuesta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatOpcionesRespuesta_Activo(), "CECIP_Catalogos/Leer_CECIP_CatOpcionesRespuesta_Activo"));
    }
        [HttpPost("Registro_CECIP_CatOpcionesRespuesta")]
        public async Task<IActionResult> Registro_CECIP_CatOpcionesRespuesta([FromBody] CECIP_CatOpcionesRespuestaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatOpcionesRespuesta(item), "CECIP_Catalogos/Registro_CECIP_CatOpcionesRespuesta"));
    }
        [HttpPut("Editar_CECIP_CatPregunta")]
        public async Task<IActionResult> Editar_CECIP_CatPregunta([FromBody] CECIP_CatPreguntaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatPregunta(item), "CECIP_Catalogos/Editar_CECIP_CatPregunta"));
    }
        [HttpGet("Leer_CECIP_CatPregunta")]
        public async Task<IActionResult> Leer_CECIP_CatPregunta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatPregunta(), "CECIP_Catalogos/Leer_CECIP_CatPregunta"));
    }
        [HttpGet("Leer_CECIP_CatPregunta_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatPregunta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatPregunta_Activo(), "CECIP_Catalogos/Leer_CECIP_CatPregunta_Activo"));
    }
        [HttpPost("Registro_CECIP_CatPregunta")]
        public async Task<IActionResult> Registro_CECIP_CatPregunta([FromBody] CECIP_CatPreguntaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatPregunta(item), "CECIP_Catalogos/Registro_CECIP_CatPregunta"));
    }
        [HttpPut("Editar_CECIP_CatPrioridad")]
        public async Task<IActionResult> Editar_CECIP_CatPrioridad([FromBody] CECIP_CatPrioridadDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatPrioridad(item), "CECIP_Catalogos/Editar_CECIP_CatPrioridad"));
    }
        [HttpGet("Leer_CECIP_CatPrioridad")]
        public async Task<IActionResult> Leer_CECIP_CatPrioridad()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatPrioridad(), "CECIP_Catalogos/Leer_CECIP_CatPrioridad"));
    }
        [HttpGet("Leer_CECIP_CatPrioridad_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatPrioridad_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatPrioridad_Activo(), "CECIP_Catalogos/Leer_CECIP_CatPrioridad_Activo"));
    }
        [HttpPost("Registro_CECIP_CatPrioridad")]
        public async Task<IActionResult> Registro_CECIP_CatPrioridad([FromBody] CECIP_CatPrioridadDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatPrioridad(item), "CECIP_Catalogos/Registro_CECIP_CatPrioridad"));
    }
        [HttpPut("Editar_CECIP_CatSeccion")]
        public async Task<IActionResult> Editar_CECIP_CatSeccion([FromBody] CECIP_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatSeccion(item), "CECIP_Catalogos/Editar_CECIP_CatSeccion"));
    }
        [HttpGet("Leer_CECIP_CatSeccion")]
        public async Task<IActionResult> Leer_CECIP_CatSeccion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatSeccion(), "CECIP_Catalogos/Leer_CECIP_CatSeccion"));
    }
        [HttpGet("Leer_CECIP_CatSeccion_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatSeccion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatSeccion_Activo(), "CECIP_Catalogos/Leer_CECIP_CatSeccion_Activo"));
    }
        [HttpPost("Registro_CECIP_CatSeccion")]
        public async Task<IActionResult> Registro_CECIP_CatSeccion([FromBody] CECIP_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatSeccion(item), "CECIP_Catalogos/Registro_CECIP_CatSeccion"));
    }
        [HttpPut("Editar_CECIP_CatTipoCECI")]
        public async Task<IActionResult> Editar_CECIP_CatTipoCECI([FromBody] CECIP_CatTipoCECIDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatTipoCECI(item), "CECIP_Catalogos/Editar_CECIP_CatTipoCECI"));
    }
        [HttpGet("Leer_CECIP_CatTipoCECI")]
        public async Task<IActionResult> Leer_CECIP_CatTipoCECI()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatTipoCECI(), "CECIP_Catalogos/Leer_CECIP_CatTipoCECI"));
    }
        [HttpGet("Leer_CECIP_CatTipoCECI_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatTipoCECI_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatTipoCECI_Activo(), "CECIP_Catalogos/Leer_CECIP_CatTipoCECI_Activo"));
    }
        [HttpPost("Registro_CECIP_CatTipoCECI")]
        public async Task<IActionResult> Registro_CECIP_CatTipoCECI([FromBody] CECIP_CatTipoCECIDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatTipoCECI(item), "CECIP_Catalogos/Registro_CECIP_CatTipoCECI"));
    }
        [HttpPut("Editar_CECIP_CatTipoPropiedad")]
        public async Task<IActionResult> Editar_CECIP_CatTipoPropiedad([FromBody] CECIP_CatTipoPropiedadDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_CECIP_CatTipoPropiedad(item), "CECIP_Catalogos/Editar_CECIP_CatTipoPropiedad"));
    }
        [HttpGet("Leer_CECIP_CatTipoPropiedad")]
        public async Task<IActionResult> Leer_CECIP_CatTipoPropiedad()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatTipoPropiedad(), "CECIP_Catalogos/Leer_CECIP_CatTipoPropiedad"));
    }
        [HttpGet("Leer_CECIP_CatTipoPropiedad_Activo")]
        public async Task<IActionResult> Leer_CECIP_CatTipoPropiedad_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_CECIP_CatTipoPropiedad_Activo(), "CECIP_Catalogos/Leer_CECIP_CatTipoPropiedad_Activo"));
    }
        [HttpPost("Registro_CECIP_CatTipoPropiedad")]
        public async Task<IActionResult> Registro_CECIP_CatTipoPropiedad([FromBody] CECIP_CatTipoPropiedadDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_CECIP_CatTipoPropiedad(item), "CECIP_Catalogos/Registro_CECIP_CatTipoPropiedad"));
    }
    }
}


