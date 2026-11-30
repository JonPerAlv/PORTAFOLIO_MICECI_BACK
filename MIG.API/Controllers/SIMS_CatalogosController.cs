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
    [Route("api/SIMS_Catalogos")]
    [ApiController]
    [Authorize]
    public class SIMS_CatalogosController : BaseApiController
    {
        private readonly ISIMS_CatalogosService _service;
        public SIMS_CatalogosController(ISIMS_CatalogosService service) { _service = service; }
        [HttpPut("Editar_SIMS_CatBrigadas")]
        public async Task<IActionResult> Editar_SIMS_CatBrigadas([FromBody] SIMS_CatBrigadasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatBrigadas(item), "SIMS_Catalogos/Editar_SIMS_CatBrigadas"));
    }
        [HttpGet("Leer_SIMS_CatBrigadas")]
        public async Task<IActionResult> Leer_SIMS_CatBrigadas()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatBrigadas(), "SIMS_Catalogos/Leer_SIMS_CatBrigadas"));
    }
        [HttpGet("Leer_SIMS_CatBrigadas_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatBrigadas_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatBrigadas_Activo(), "SIMS_Catalogos/Leer_SIMS_CatBrigadas_Activo"));
    }
        [HttpPost("Registro_SIMS_CatBrigadas")]
        public async Task<IActionResult> Registro_SIMS_CatBrigadas([FromBody] SIMS_CatBrigadasDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatBrigadas(item), "SIMS_Catalogos/Registro_SIMS_CatBrigadas"));
    }
        [HttpPut("Editar_SIMS_CatCalificacionEvaluacionGeneral")]
        public async Task<IActionResult> Editar_SIMS_CatCalificacionEvaluacionGeneral([FromBody] SIMS_CatCalificacionEvaluacionGeneralDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatCalificacionEvaluacionGeneral(item), "SIMS_Catalogos/Editar_SIMS_CatCalificacionEvaluacionGeneral"));
    }
        [HttpGet("Leer_SIMS_CatCalificacionEvaluacionGeneral")]
        public async Task<IActionResult> Leer_SIMS_CatCalificacionEvaluacionGeneral()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatCalificacionEvaluacionGeneral(), "SIMS_Catalogos/Leer_SIMS_CatCalificacionEvaluacionGeneral"));
    }
        [HttpGet("Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo(), "SIMS_Catalogos/Leer_SIMS_CatCalificacionEvaluacionGeneral_Activo"));
    }
        [HttpPost("Registro_SIMS_CatCalificacionEvaluacionGeneral")]
        public async Task<IActionResult> Registro_SIMS_CatCalificacionEvaluacionGeneral([FromBody] SIMS_CatCalificacionEvaluacionGeneralDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatCalificacionEvaluacionGeneral(item), "SIMS_Catalogos/Registro_SIMS_CatCalificacionEvaluacionGeneral"));
    }
        [HttpPut("Editar_SIMS_CatEquipoUtilizado")]
        public async Task<IActionResult> Editar_SIMS_CatEquipoUtilizado([FromBody] SIMS_CatEquipoUtilizadoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatEquipoUtilizado(item), "SIMS_Catalogos/Editar_SIMS_CatEquipoUtilizado"));
    }
        [HttpGet("Leer_SIMS_CatEquipoUtilizado")]
        public async Task<IActionResult> Leer_SIMS_CatEquipoUtilizado()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatEquipoUtilizado(), "SIMS_Catalogos/Leer_SIMS_CatEquipoUtilizado"));
    }
        [HttpGet("Leer_SIMS_CatEquipoUtilizado_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatEquipoUtilizado_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatEquipoUtilizado_Activo(), "SIMS_Catalogos/Leer_SIMS_CatEquipoUtilizado_Activo"));
    }
        [HttpPost("Registro_SIMS_CatEquipoUtilizado")]
        public async Task<IActionResult> Registro_SIMS_CatEquipoUtilizado([FromBody] SIMS_CatEquipoUtilizadoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatEquipoUtilizado(item), "SIMS_Catalogos/Registro_SIMS_CatEquipoUtilizado"));
    }
        [HttpPut("Editar_SIMS_CatEvaluacionGeneral")]
        public async Task<IActionResult> Editar_SIMS_CatEvaluacionGeneral([FromBody] SIMS_CatEvaluacionGeneralDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatEvaluacionGeneral(item), "SIMS_Catalogos/Editar_SIMS_CatEvaluacionGeneral"));
    }
        [HttpGet("Leer_SIMS_CatEvaluacionGeneral")]
        public async Task<IActionResult> Leer_SIMS_CatEvaluacionGeneral()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatEvaluacionGeneral(), "SIMS_Catalogos/Leer_SIMS_CatEvaluacionGeneral"));
    }
        [HttpGet("Leer_SIMS_CatEvaluacionGeneral_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatEvaluacionGeneral_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatEvaluacionGeneral_Activo(), "SIMS_Catalogos/Leer_SIMS_CatEvaluacionGeneral_Activo"));
    }
        [HttpPost("Registro_SIMS_CatEvaluacionGeneral")]
        public async Task<IActionResult> Registro_SIMS_CatEvaluacionGeneral([FromBody] SIMS_CatEvaluacionGeneralDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatEvaluacionGeneral(item), "SIMS_Catalogos/Registro_SIMS_CatEvaluacionGeneral"));
    }
        [HttpPut("Editar_SIMS_CatHipotesisPlanteada")]
        public async Task<IActionResult> Editar_SIMS_CatHipotesisPlanteada([FromBody] SIMS_CatHipotesisPlanteadaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatHipotesisPlanteada(item), "SIMS_Catalogos/Editar_SIMS_CatHipotesisPlanteada"));
    }
        [HttpGet("Leer_SIMS_CatHipotesisPlanteada")]
        public async Task<IActionResult> Leer_SIMS_CatHipotesisPlanteada()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatHipotesisPlanteada(), "SIMS_Catalogos/Leer_SIMS_CatHipotesisPlanteada"));
    }
        [HttpGet("Leer_SIMS_CatHipotesisPlanteada_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatHipotesisPlanteada_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatHipotesisPlanteada_Activo(), "SIMS_Catalogos/Leer_SIMS_CatHipotesisPlanteada_Activo"));
    }
        [HttpPost("Registro_SIMS_CatHipotesisPlanteada")]
        public async Task<IActionResult> Registro_SIMS_CatHipotesisPlanteada([FromBody] SIMS_CatHipotesisPlanteadaDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatHipotesisPlanteada(item), "SIMS_Catalogos/Registro_SIMS_CatHipotesisPlanteada"));
    }
        [HttpPut("Editar_SIMS_CatInstitucionApoyo")]
        public async Task<IActionResult> Editar_SIMS_CatInstitucionApoyo([FromBody] SIMS_CatInstitucionApoyoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatInstitucionApoyo(item), "SIMS_Catalogos/Editar_SIMS_CatInstitucionApoyo"));
    }
        [HttpGet("Leer_SIMS_CatInstitucionApoyo")]
        public async Task<IActionResult> Leer_SIMS_CatInstitucionApoyo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatInstitucionApoyo(), "SIMS_Catalogos/Leer_SIMS_CatInstitucionApoyo"));
    }
        [HttpGet("Leer_SIMS_CatInstitucionApoyo_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatInstitucionApoyo_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatInstitucionApoyo_Activo(), "SIMS_Catalogos/Leer_SIMS_CatInstitucionApoyo_Activo"));
    }
        [HttpPost("Registro_SIMS_CatInstitucionApoyo")]
        public async Task<IActionResult> Registro_SIMS_CatInstitucionApoyo([FromBody] SIMS_CatInstitucionApoyoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatInstitucionApoyo(item), "SIMS_Catalogos/Registro_SIMS_CatInstitucionApoyo"));
    }
        [HttpPut("Editar_SIMS_CatMotivoSinSimulacro")]
        public async Task<IActionResult> Editar_SIMS_CatMotivoSinSimulacro([FromBody] SIMS_CatMotivoSinSimulacroDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatMotivoSinSimulacro(item), "SIMS_Catalogos/Editar_SIMS_CatMotivoSinSimulacro"));
    }
        [HttpGet("Leer_SIMS_CatMotivoSinSimulacro")]
        public async Task<IActionResult> Leer_SIMS_CatMotivoSinSimulacro()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatMotivoSinSimulacro(), "SIMS_Catalogos/Leer_SIMS_CatMotivoSinSimulacro"));
    }
        [HttpGet("Leer_SIMS_CatMotivoSinSimulacro_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatMotivoSinSimulacro_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatMotivoSinSimulacro_Activo(), "SIMS_Catalogos/Leer_SIMS_CatMotivoSinSimulacro_Activo"));
    }
        [HttpPost("Registro_SIMS_CatMotivoSinSimulacro")]
        public async Task<IActionResult> Registro_SIMS_CatMotivoSinSimulacro([FromBody] SIMS_CatMotivoSinSimulacroDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatMotivoSinSimulacro(item), "SIMS_Catalogos/Registro_SIMS_CatMotivoSinSimulacro"));
    }
        [HttpPut("Editar_SIMS_CatParticipantesAutoridades")]
        public async Task<IActionResult> Editar_SIMS_CatParticipantesAutoridades([FromBody] SIMS_CatParticipantesAutoridadesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatParticipantesAutoridades(item), "SIMS_Catalogos/Editar_SIMS_CatParticipantesAutoridades"));
    }
        [HttpGet("Leer_SIMS_CatParticipantesAutoridades")]
        public async Task<IActionResult> Leer_SIMS_CatParticipantesAutoridades()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatParticipantesAutoridades(), "SIMS_Catalogos/Leer_SIMS_CatParticipantesAutoridades"));
    }
        [HttpGet("Leer_SIMS_CatParticipantesAutoridades_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatParticipantesAutoridades_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatParticipantesAutoridades_Activo(), "SIMS_Catalogos/Leer_SIMS_CatParticipantesAutoridades_Activo"));
    }
        [HttpPost("Registro_SIMS_CatParticipantesAutoridades")]
        public async Task<IActionResult> Registro_SIMS_CatParticipantesAutoridades([FromBody] SIMS_CatParticipantesAutoridadesDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatParticipantesAutoridades(item), "SIMS_Catalogos/Registro_SIMS_CatParticipantesAutoridades"));
    }
        [HttpPut("Editar_SIMS_CatPersonalEvacuado")]
        public async Task<IActionResult> Editar_SIMS_CatPersonalEvacuado([FromBody] SIMS_CatPersonalEvacuadoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatPersonalEvacuado(item), "SIMS_Catalogos/Editar_SIMS_CatPersonalEvacuado"));
    }
        [HttpGet("Leer_SIMS_CatPersonalEvacuado")]
        public async Task<IActionResult> Leer_SIMS_CatPersonalEvacuado()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatPersonalEvacuado(), "SIMS_Catalogos/Leer_SIMS_CatPersonalEvacuado"));
    }
        [HttpGet("Leer_SIMS_CatPersonalEvacuado_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatPersonalEvacuado_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatPersonalEvacuado_Activo(), "SIMS_Catalogos/Leer_SIMS_CatPersonalEvacuado_Activo"));
    }
        [HttpPost("Registro_SIMS_CatPersonalEvacuado")]
        public async Task<IActionResult> Registro_SIMS_CatPersonalEvacuado([FromBody] SIMS_CatPersonalEvacuadoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatPersonalEvacuado(item), "SIMS_Catalogos/Registro_SIMS_CatPersonalEvacuado"));
    }
        [HttpPut("Editar_SIMS_CatSIAlertamiento")]
        public async Task<IActionResult> Editar_SIMS_CatSIAlertamiento([FromBody] SIMS_CatSIAlertamientoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatSIAlertamiento(item), "SIMS_Catalogos/Editar_SIMS_CatSIAlertamiento"));
    }
        [HttpGet("Leer_SIMS_CatSIAlertamiento")]
        public async Task<IActionResult> Leer_SIMS_CatSIAlertamiento()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatSIAlertamiento(), "SIMS_Catalogos/Leer_SIMS_CatSIAlertamiento"));
    }
        [HttpGet("Leer_SIMS_CatSIAlertamiento_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatSIAlertamiento_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatSIAlertamiento_Activo(), "SIMS_Catalogos/Leer_SIMS_CatSIAlertamiento_Activo"));
    }
        [HttpPost("Registro_SIMS_CatSIAlertamiento")]
        public async Task<IActionResult> Registro_SIMS_CatSIAlertamiento([FromBody] SIMS_CatSIAlertamientoDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatSIAlertamiento(item), "SIMS_Catalogos/Registro_SIMS_CatSIAlertamiento"));
    }
        [HttpPut("Editar_SIMS_CatSimulacroGabinete")]
        public async Task<IActionResult> Editar_SIMS_CatSimulacroGabinete([FromBody] SIMS_CatSimulacroGabineteDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatSimulacroGabinete(item), "SIMS_Catalogos/Editar_SIMS_CatSimulacroGabinete"));
    }
        [HttpGet("Leer_SIMS_CatSimulacroGabinete")]
        public async Task<IActionResult> Leer_SIMS_CatSimulacroGabinete()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatSimulacroGabinete(), "SIMS_Catalogos/Leer_SIMS_CatSimulacroGabinete"));
    }
        [HttpGet("Leer_SIMS_CatSimulacroGabinete_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatSimulacroGabinete_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatSimulacroGabinete_Activo(), "SIMS_Catalogos/Leer_SIMS_CatSimulacroGabinete_Activo"));
    }
        [HttpPost("Registro_SIMS_CatSimulacroGabinete")]
        public async Task<IActionResult> Registro_SIMS_CatSimulacroGabinete([FromBody] SIMS_CatSimulacroGabineteDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatSimulacroGabinete(item), "SIMS_Catalogos/Registro_SIMS_CatSimulacroGabinete"));
    }
        [HttpPut("Editar_SIMS_CatTipoEvacuacion")]
        public async Task<IActionResult> Editar_SIMS_CatTipoEvacuacion([FromBody] SIMS_CatTipoEvacuacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatTipoEvacuacion(item), "SIMS_Catalogos/Editar_SIMS_CatTipoEvacuacion"));
    }
        [HttpGet("Leer_SIMS_CatTipoEvacuacion")]
        public async Task<IActionResult> Leer_SIMS_CatTipoEvacuacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatTipoEvacuacion(), "SIMS_Catalogos/Leer_SIMS_CatTipoEvacuacion"));
    }
        [HttpGet("Leer_SIMS_CatTipoEvacuacion_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatTipoEvacuacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatTipoEvacuacion_Activo(), "SIMS_Catalogos/Leer_SIMS_CatTipoEvacuacion_Activo"));
    }
        [HttpPost("Registro_SIMS_CatTipoEvacuacion")]
        public async Task<IActionResult> Registro_SIMS_CatTipoEvacuacion([FromBody] SIMS_CatTipoEvacuacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatTipoEvacuacion(item), "SIMS_Catalogos/Registro_SIMS_CatTipoEvacuacion"));
    }
        [HttpPut("Editar_SIMS_CatTipoParticipacion")]
        public async Task<IActionResult> Editar_SIMS_CatTipoParticipacion([FromBody] SIMS_CatTipoParticipacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Editar_SIMS_CatTipoParticipacion(item), "SIMS_Catalogos/Editar_SIMS_CatTipoParticipacion"));
    }
        [HttpGet("Leer_SIMS_CatTipoParticipacion")]
        public async Task<IActionResult> Leer_SIMS_CatTipoParticipacion()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatTipoParticipacion(), "SIMS_Catalogos/Leer_SIMS_CatTipoParticipacion"));
    }
        [HttpGet("Leer_SIMS_CatTipoParticipacion_Activo")]
        public async Task<IActionResult> Leer_SIMS_CatTipoParticipacion_Activo()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Leer_SIMS_CatTipoParticipacion_Activo(), "SIMS_Catalogos/Leer_SIMS_CatTipoParticipacion_Activo"));
    }
        [HttpPost("Registro_SIMS_CatTipoParticipacion")]
        public async Task<IActionResult> Registro_SIMS_CatTipoParticipacion([FromBody] SIMS_CatTipoParticipacionDTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.Registro_SIMS_CatTipoParticipacion(item), "SIMS_Catalogos/Registro_SIMS_CatTipoParticipacion"));
    }
    }
}


