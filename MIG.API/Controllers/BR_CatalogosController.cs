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
    [Route("api/BR_Catalogos")]
    [ApiController]
    [Authorize]
    public class BR_CatalogosController : BaseApiController
    {
        private readonly IBR_CatalogosService _service;
        public BR_CatalogosController(IBR_CatalogosService service) { _service = service; }
        [HttpPut("Editar_BR_CatCampos")]
        public async Task<IActionResult> Editar_BR_CatCampos([FromBody] BR_CatCamposDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatCampos(item), "BR_Catalogos/Editar_BR_CatCampos"));
    }
        [HttpGet("Leer_BR_CatCampos")]
        public async Task<IActionResult> Leer_BR_CatCampos()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatCampos(), "BR_Catalogos/Leer_BR_CatCampos"));
    }
        [HttpGet("Leer_BR_CatCampos_Activo")]
        public async Task<IActionResult> Leer_BR_CatCampos_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatCampos_Activo(), "BR_Catalogos/Leer_BR_CatCampos_Activo"));
    }
        [HttpPost("Registro_BR_CatCampos")]
        public async Task<IActionResult> Registro_BR_CatCampos([FromBody] BR_CatCamposDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatCampos(item), "BR_Catalogos/Registro_BR_CatCampos"));
    }
        [HttpPut("Editar_BR_CatCensoEstatus")]
        public async Task<IActionResult> Editar_BR_CatCensoEstatus([FromBody] BR_CatCensoEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatCensoEstatus(item), "BR_Catalogos/Editar_BR_CatCensoEstatus"));
    }
        [HttpGet("Leer_BR_CatCensoEstatus")]
        public async Task<IActionResult> Leer_BR_CatCensoEstatus()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatCensoEstatus(), "BR_Catalogos/Leer_BR_CatCensoEstatus"));
    }
        [HttpGet("Leer_BR_CatCensoEstatus_Activo")]
        public async Task<IActionResult> Leer_BR_CatCensoEstatus_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatCensoEstatus_Activo(), "BR_Catalogos/Leer_BR_CatCensoEstatus_Activo"));
    }
        [HttpPost("Registro_BR_CatCensoEstatus")]
        public async Task<IActionResult> Registro_BR_CatCensoEstatus([FromBody] BR_CatCensoEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatCensoEstatus(item), "BR_Catalogos/Registro_BR_CatCensoEstatus"));
    }
        [HttpPut("Editar_BR_CatEstatus")]
        public async Task<IActionResult> Editar_BR_CatEstatus([FromBody] BR_CatEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatEstatus(item), "BR_Catalogos/Editar_BR_CatEstatus"));
    }
        [HttpGet("Leer_BR_CatEstatus")]
        public async Task<IActionResult> Leer_BR_CatEstatus()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatEstatus(), "BR_Catalogos/Leer_BR_CatEstatus"));
    }
        [HttpGet("Leer_BR_CatEstatus_Activo")]
        public async Task<IActionResult> Leer_BR_CatEstatus_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatEstatus_Activo(), "BR_Catalogos/Leer_BR_CatEstatus_Activo"));
    }
        [HttpPost("Registro_BR_CatEstatus")]
        public async Task<IActionResult> Registro_BR_CatEstatus([FromBody] BR_CatEstatusDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatEstatus(item), "BR_Catalogos/Registro_BR_CatEstatus"));
    }
        [HttpPut("Editar_BR_CatEstatusObservacion")]
        public async Task<IActionResult> Editar_BR_CatEstatusObservacion([FromBody] BR_CatEstatusObservacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatEstatusObservacion(item), "BR_Catalogos/Editar_BR_CatEstatusObservacion"));
    }
        [HttpGet("Leer_BR_CatEstatusObservacion")]
        public async Task<IActionResult> Leer_BR_CatEstatusObservacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatEstatusObservacion(), "BR_Catalogos/Leer_BR_CatEstatusObservacion"));
    }
        [HttpGet("Leer_BR_CatEstatusObservacion_Activo")]
        public async Task<IActionResult> Leer_BR_CatEstatusObservacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatEstatusObservacion_Activo(), "BR_Catalogos/Leer_BR_CatEstatusObservacion_Activo"));
    }
        [HttpPost("Registro_BR_CatEstatusObservacion")]
        public async Task<IActionResult> Registro_BR_CatEstatusObservacion([FromBody] BR_CatEstatusObservacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatEstatusObservacion(item), "BR_Catalogos/Registro_BR_CatEstatusObservacion"));
    }
        [HttpPut("Editar_BR_CatFactorRiesgo")]
        public async Task<IActionResult> Editar_BR_CatFactorRiesgo([FromBody] BR_CatFactorRiesgoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatFactorRiesgo(item), "BR_Catalogos/Editar_BR_CatFactorRiesgo"));
    }
        [HttpGet("Leer_BR_CatFactorRiesgo")]
        public async Task<IActionResult> Leer_BR_CatFactorRiesgo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatFactorRiesgo(), "BR_Catalogos/Leer_BR_CatFactorRiesgo"));
    }
        [HttpGet("Leer_BR_CatFactorRiesgo_Activo")]
        public async Task<IActionResult> Leer_BR_CatFactorRiesgo_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatFactorRiesgo_Activo(), "BR_Catalogos/Leer_BR_CatFactorRiesgo_Activo"));
    }
        [HttpPost("Registro_BR_CatFactorRiesgo")]
        public async Task<IActionResult> Registro_BR_CatFactorRiesgo([FromBody] BR_CatFactorRiesgoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatFactorRiesgo(item), "BR_Catalogos/Registro_BR_CatFactorRiesgo"));
    }
        [HttpPut("Editar_BR_CatFuenteContagio")]
        public async Task<IActionResult> Editar_BR_CatFuenteContagio([FromBody] BR_CatFuenteContagioDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatFuenteContagio(item), "BR_Catalogos/Editar_BR_CatFuenteContagio"));
    }
        [HttpGet("Leer_BR_CatFuenteContagio")]
        public async Task<IActionResult> Leer_BR_CatFuenteContagio()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatFuenteContagio(), "BR_Catalogos/Leer_BR_CatFuenteContagio"));
    }
        [HttpGet("Leer_BR_CatFuenteContagio_Activo")]
        public async Task<IActionResult> Leer_BR_CatFuenteContagio_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatFuenteContagio_Activo(), "BR_Catalogos/Leer_BR_CatFuenteContagio_Activo"));
    }
        [HttpPost("Registro_BR_CatFuenteContagio")]
        public async Task<IActionResult> Registro_BR_CatFuenteContagio([FromBody] BR_CatFuenteContagioDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatFuenteContagio(item), "BR_Catalogos/Registro_BR_CatFuenteContagio"));
    }
        [HttpPut("Editar_BR_CatHerramienta")]
        public async Task<IActionResult> Editar_BR_CatHerramienta([FromBody] BR_CatHerramientaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatHerramienta(item), "BR_Catalogos/Editar_BR_CatHerramienta"));
    }
        [HttpGet("Leer_BR_CatHerramienta")]
        public async Task<IActionResult> Leer_BR_CatHerramienta()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatHerramienta(), "BR_Catalogos/Leer_BR_CatHerramienta"));
    }
        [HttpGet("Leer_BR_CatHerramienta_Activo")]
        public async Task<IActionResult> Leer_BR_CatHerramienta_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatHerramienta_Activo(), "BR_Catalogos/Leer_BR_CatHerramienta_Activo"));
    }
        [HttpPost("Registro_BR_CatHerramienta")]
        public async Task<IActionResult> Registro_BR_CatHerramienta([FromBody] BR_CatHerramientaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatHerramienta(item), "BR_Catalogos/Registro_BR_CatHerramienta"));
    }
        [HttpPut("Editar_BR_CatMedidasAccion")]
        public async Task<IActionResult> Editar_BR_CatMedidasAccion([FromBody] BR_CatMedidasAccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatMedidasAccion(item), "BR_Catalogos/Editar_BR_CatMedidasAccion"));
    }
        [HttpGet("Leer_BR_CatMedidasAccion")]
        public async Task<IActionResult> Leer_BR_CatMedidasAccion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatMedidasAccion(), "BR_Catalogos/Leer_BR_CatMedidasAccion"));
    }
        [HttpGet("Leer_BR_CatMedidasAccion_Activo")]
        public async Task<IActionResult> Leer_BR_CatMedidasAccion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatMedidasAccion_Activo(), "BR_Catalogos/Leer_BR_CatMedidasAccion_Activo"));
    }
        [HttpPost("Registro_BR_CatMedidasAccion")]
        public async Task<IActionResult> Registro_BR_CatMedidasAccion([FromBody] BR_CatMedidasAccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatMedidasAccion(item), "BR_Catalogos/Registro_BR_CatMedidasAccion"));
    }
        [HttpPut("Editar_BR_CatMedidasInstrucciones")]
        public async Task<IActionResult> Editar_BR_CatMedidasInstrucciones([FromBody] BR_CatMedidasInstruccionesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatMedidasInstrucciones(item), "BR_Catalogos/Editar_BR_CatMedidasInstrucciones"));
    }
        [HttpGet("Leer_BR_CatMedidasInstrucciones")]
        public async Task<IActionResult> Leer_BR_CatMedidasInstrucciones()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatMedidasInstrucciones(), "BR_Catalogos/Leer_BR_CatMedidasInstrucciones"));
    }
        [HttpGet("Leer_BR_CatMedidasInstrucciones_Activo")]
        public async Task<IActionResult> Leer_BR_CatMedidasInstrucciones_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatMedidasInstrucciones_Activo(), "BR_Catalogos/Leer_BR_CatMedidasInstrucciones_Activo"));
    }
        [HttpPost("Registro_BR_CatMedidasInstrucciones")]
        public async Task<IActionResult> Registro_BR_CatMedidasInstrucciones([FromBody] BR_CatMedidasInstruccionesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatMedidasInstrucciones(item), "BR_Catalogos/Registro_BR_CatMedidasInstrucciones"));
    }
        [HttpPut("Editar_BR_CatMedioNotificacion")]
        public async Task<IActionResult> Editar_BR_CatMedioNotificacion([FromBody] BR_CatMedioNotificacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatMedioNotificacion(item), "BR_Catalogos/Editar_BR_CatMedioNotificacion"));
    }
        [HttpGet("Leer_BR_CatMedioNotificacion")]
        public async Task<IActionResult> Leer_BR_CatMedioNotificacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatMedioNotificacion(), "BR_Catalogos/Leer_BR_CatMedioNotificacion"));
    }
        [HttpGet("Leer_BR_CatMedioNotificacion_Activo")]
        public async Task<IActionResult> Leer_BR_CatMedioNotificacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatMedioNotificacion_Activo(), "BR_Catalogos/Leer_BR_CatMedioNotificacion_Activo"));
    }
        [HttpPost("Registro_BR_CatMedioNotificacion")]
        public async Task<IActionResult> Registro_BR_CatMedioNotificacion([FromBody] BR_CatMedioNotificacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatMedioNotificacion(item), "BR_Catalogos/Registro_BR_CatMedioNotificacion"));
    }
        [HttpPut("Editar_BR_CatPatologia")]
        public async Task<IActionResult> Editar_BR_CatPatologia([FromBody] BR_CatPatologiaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatPatologia(item), "BR_Catalogos/Editar_BR_CatPatologia"));
    }
        [HttpGet("Leer_BR_CatPatologia")]
        public async Task<IActionResult> Leer_BR_CatPatologia()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatPatologia(), "BR_Catalogos/Leer_BR_CatPatologia"));
    }
        [HttpGet("Leer_BR_CatPatologia_Activo")]
        public async Task<IActionResult> Leer_BR_CatPatologia_Activo()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatPatologia_Activo(), "BR_Catalogos/Leer_BR_CatPatologia_Activo"));
        }
        
        [HttpGet("Leer_BR_CatPatologia_Resumida")]
        public async Task<IActionResult> Leer_BR_CatPatologia_Resumida()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatPatologia_Resumida(), "BR_Catalogos/Leer_BR_CatPatologia_Resumida"));
        }

        
        [HttpGet("Leer_BR_CatDiagnosticoUnificado")]
        public async Task<IActionResult> Leer_BR_CatDiagnosticoUnificado()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatDiagnosticoUnificado(), "BR_Catalogos/Leer_BR_CatDiagnosticoUnificado"));
        }

        [HttpPost("Registro_BR_CatDiagnosticoUnificado")]
        public async Task<IActionResult> Registro_BR_CatDiagnosticoUnificado([FromBody] BR_CatDiagnosticoUnificadoDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatDiagnosticoUnificado(item), "BR_Catalogos/Registro_BR_CatDiagnosticoUnificado"));
        }

        [HttpPut("Editar_BR_CatDiagnosticoUnificado")]
        public async Task<IActionResult> Editar_BR_CatDiagnosticoUnificado([FromBody] BR_CatDiagnosticoUnificadoDTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatDiagnosticoUnificado(item), "BR_Catalogos/Editar_BR_CatDiagnosticoUnificado"));
        }

        [HttpGet("Leer_BR_CatDiagnosticoUnificado_Activo")]
        public async Task<IActionResult> Leer_BR_CatDiagnosticoUnificado_Activo()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatDiagnosticoUnificado_Activo(), "BR_Catalogos/Leer_BR_CatDiagnosticoUnificado_Activo"));
        }
        [HttpPost("Registro_BR_CatPatologia")]
        public async Task<IActionResult> Registro_BR_CatPatologia([FromBody] BR_CatPatologiaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatPatologia(item), "BR_Catalogos/Registro_BR_CatPatologia"));
    }
        [HttpPut("Editar_BR_CatSeccion")]
        public async Task<IActionResult> Editar_BR_CatSeccion([FromBody] BR_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatSeccion(item), "BR_Catalogos/Editar_BR_CatSeccion"));
    }
        [HttpGet("Leer_BR_CatSeccion")]
        public async Task<IActionResult> Leer_BR_CatSeccion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatSeccion(), "BR_Catalogos/Leer_BR_CatSeccion"));
    }
        [HttpGet("Leer_BR_CatSeccion_Activo")]
        public async Task<IActionResult> Leer_BR_CatSeccion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatSeccion_Activo(), "BR_Catalogos/Leer_BR_CatSeccion_Activo"));
    }
        [HttpPost("Registro_BR_CatSeccion")]
        public async Task<IActionResult> Registro_BR_CatSeccion([FromBody] BR_CatSeccionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatSeccion(item), "BR_Catalogos/Registro_BR_CatSeccion"));
    }
        [HttpPut("Editar_BR_CatTipoManejo")]
        public async Task<IActionResult> Editar_BR_CatTipoManejo([FromBody] BR_CatTipoManejoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatTipoManejo(item), "BR_Catalogos/Editar_BR_CatTipoManejo"));
    }
        [HttpGet("Leer_BR_CatTipoManejo")]
        public async Task<IActionResult> Leer_BR_CatTipoManejo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoManejo(), "BR_Catalogos/Leer_BR_CatTipoManejo"));
    }
        [HttpGet("Leer_BR_CatTipoManejo_Activo")]
        public async Task<IActionResult> Leer_BR_CatTipoManejo_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoManejo_Activo(), "BR_Catalogos/Leer_BR_CatTipoManejo_Activo"));
    }
        [HttpPost("Registro_BR_CatTipoManejo")]
        public async Task<IActionResult> Registro_BR_CatTipoManejo([FromBody] BR_CatTipoManejoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatTipoManejo(item), "BR_Catalogos/Registro_BR_CatTipoManejo"));
    }
        [HttpPut("Editar_BR_CatTipoMuestra")]
        public async Task<IActionResult> Editar_BR_CatTipoMuestra([FromBody] BR_CatTipoMuestraDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatTipoMuestra(item), "BR_Catalogos/Editar_BR_CatTipoMuestra"));
    }
        [HttpGet("Leer_BR_CatTipoMuestra")]
        public async Task<IActionResult> Leer_BR_CatTipoMuestra()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoMuestra(), "BR_Catalogos/Leer_BR_CatTipoMuestra"));
    }
        [HttpGet("Leer_BR_CatTipoMuestra_Activo")]
        public async Task<IActionResult> Leer_BR_CatTipoMuestra_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoMuestra_Activo(), "BR_Catalogos/Leer_BR_CatTipoMuestra_Activo"));
    }
        [HttpPost("Registro_BR_CatTipoMuestra")]
        public async Task<IActionResult> Registro_BR_CatTipoMuestra([FromBody] BR_CatTipoMuestraDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatTipoMuestra(item), "BR_Catalogos/Registro_BR_CatTipoMuestra"));
    }
        [HttpPut("Editar_BR_CatTipoObservador")]
        public async Task<IActionResult> Editar_BR_CatTipoObservador([FromBody] BR_CatTipoObservadorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatTipoObservador(item), "BR_Catalogos/Editar_BR_CatTipoObservador"));
    }
        [HttpGet("Leer_BR_CatTipoObservador")]
        public async Task<IActionResult> Leer_BR_CatTipoObservador()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoObservador(), "BR_Catalogos/Leer_BR_CatTipoObservador"));
    }
        [HttpGet("Leer_BR_CatTipoObservador_Activo")]
        public async Task<IActionResult> Leer_BR_CatTipoObservador_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoObservador_Activo(), "BR_Catalogos/Leer_BR_CatTipoObservador_Activo"));
    }
        [HttpPost("Registro_BR_CatTipoObservador")]
        public async Task<IActionResult> Registro_BR_CatTipoObservador([FromBody] BR_CatTipoObservadorDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatTipoObservador(item), "BR_Catalogos/Registro_BR_CatTipoObservador"));
    }
        [HttpPut("Editar_BR_CatTipoPersona")]
        public async Task<IActionResult> Editar_BR_CatTipoPersona([FromBody] BR_CatTipoPersonaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_BR_CatTipoPersona(item), "BR_Catalogos/Editar_BR_CatTipoPersona"));
    }
        [HttpGet("Leer_BR_CatTipoPersona")]
        public async Task<IActionResult> Leer_BR_CatTipoPersona()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoPersona(), "BR_Catalogos/Leer_BR_CatTipoPersona"));
    }
        [HttpGet("Leer_BR_CatTipoPersona_Activo")]
        public async Task<IActionResult> Leer_BR_CatTipoPersona_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_BR_CatTipoPersona_Activo(), "BR_Catalogos/Leer_BR_CatTipoPersona_Activo"));
    }
        [HttpPost("Registro_BR_CatTipoPersona")]
        public async Task<IActionResult> Registro_BR_CatTipoPersona([FromBody] BR_CatTipoPersonaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_BR_CatTipoPersona(item), "BR_Catalogos/Registro_BR_CatTipoPersona"));
    }
    }
}


