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
    public class SIMSController : BaseApiController
    {
        private readonly ISIMSService _service;

        public SIMSController(ISIMSService service)
        {
            _service = service;
        }

        [HttpPost("SIMS_AlarmasGuard_Actualizar")]
        public async Task<IActionResult> SIMS_AlarmasGuard_Actualizar([FromBody] SIMS_AlarmasGuard_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasGuard_Actualizar(item), "SIMS/SIMS_AlarmasGuard_Actualizar"));
    }

        [HttpPost("SIMS_EjecucionBrigadasParticiparon_Eliminar")]
        public async Task<IActionResult> SIMS_EjecucionBrigadasParticiparon_Eliminar([FromBody] SIMS_EjecucionBrigadasParticiparon_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionBrigadasParticiparon_Eliminar(item), "SIMS/SIMS_EjecucionBrigadasParticiparon_Eliminar"));
    }

        [HttpPost("SIMS_EjecucionEquipoUsado_Eliminar")]
        public async Task<IActionResult> SIMS_EjecucionEquipoUsado_Eliminar([FromBody] SIMS_EjecucionEquipoUsado_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoUsado_Eliminar(item), "SIMS/SIMS_EjecucionEquipoUsado_Eliminar"));
    }

        [HttpPost("SIMS_ListaEventosGeneralOOAD_Leer")]
        public async Task<IActionResult> SIMS_ListaEventosGeneralOOAD_Leer([FromBody] SIMS_ListaEventosGeneralOOAD_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_ListaEventosGeneralOOAD_Leer(item), "SIMS/SIMS_ListaEventosGeneralOOAD_Leer"));
    }

        [HttpPost("SIMS_AlarmasGuard_Crear")]
        public async Task<IActionResult> SIMS_AlarmasGuard_Crear([FromBody] SIMS_AlarmasGuard_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasGuard_Crear(item), "SIMS/SIMS_AlarmasGuard_Crear"));
    }

        [HttpPost("SIMS_DatosSimulacro_Leer")]
        public async Task<IActionResult> SIMS_DatosSimulacro_Leer([FromBody] SIMS_DatosSimulacro_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacro_Leer(item), "SIMS/SIMS_DatosSimulacro_Leer"));
    }

        [HttpPost("SIMS_DatosSimulacroGabinete_Crear")]
        public async Task<IActionResult> SIMS_DatosSimulacroGabinete_Crear([FromBody] SIMS_DatosSimulacroGabinete_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacroGabinete_Crear(item), "SIMS/SIMS_DatosSimulacroGabinete_Crear"));
    }

        [HttpPost("SIMS_EjecucionInstitucionApoyo_Eliminar")]
        public async Task<IActionResult> SIMS_EjecucionInstitucionApoyo_Eliminar([FromBody] SIMS_EjecucionInstitucionApoyo_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionInstitucionApoyo_Eliminar(item), "SIMS/SIMS_EjecucionInstitucionApoyo_Eliminar"));
    }

        [HttpPost("SIMS_DatosSimulacroGabinete_Leer")]
        public async Task<IActionResult> SIMS_DatosSimulacroGabinete_Leer([FromBody] SIMS_DatosSimulacroGabinete_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacroGabinete_Leer(item), "SIMS/SIMS_DatosSimulacroGabinete_Leer"));
    }

        [HttpPost("SIMS_General_Leer")]
        public async Task<IActionResult> SIMS_General_Leer([FromBody] SIMS_General_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_General_Leer(item), "SIMS/SIMS_General_Leer"));
    }

        [HttpPost("SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar")]
        public async Task<IActionResult> SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar([FromBody] SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar(item), "SIMS/SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar"));
    }

        [HttpPost("SIMS_EjecucionPersonalEvacuado_Actualizar")]
        public async Task<IActionResult> SIMS_EjecucionPersonalEvacuado_Actualizar([FromBody] SIMS_EjecucionPersonalEvacuado_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionPersonalEvacuado_Actualizar(item), "SIMS/SIMS_EjecucionPersonalEvacuado_Actualizar"));
    }

        [HttpPost("SIMS_EjecucionInstitucionApoyo_Actualizar")]
        public async Task<IActionResult> SIMS_EjecucionInstitucionApoyo_Actualizar([FromBody] SIMS_EjecucionInstitucionApoyo_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionInstitucionApoyo_Actualizar(item), "SIMS/SIMS_EjecucionInstitucionApoyo_Actualizar"));
    }

        [HttpPost("SIMS_EjecucionInstitucionApoyo_Leer")]
        public async Task<IActionResult> SIMS_EjecucionInstitucionApoyo_Leer([FromBody] SIMS_EjecucionInstitucionApoyo_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionInstitucionApoyo_Leer(item), "SIMS/SIMS_EjecucionInstitucionApoyo_Leer"));
    }

        [HttpPost("SIMS_DatosSimulacro_Eliminar")]
        public async Task<IActionResult> SIMS_DatosSimulacro_Eliminar([FromBody] SIMS_DatosSimulacro_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacro_Eliminar(item), "SIMS/SIMS_DatosSimulacro_Eliminar"));
    }

        [HttpPost("SIMS_AlarmasOOAD_Verificacion")]
        public async Task<IActionResult> SIMS_AlarmasOOAD_Verificacion([FromBody] SIMS_AlarmasOOAD_Verificacion_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasOOAD_Verificacion(item), "SIMS/SIMS_AlarmasOOAD_Verificacion"));
    }

        [HttpPost("SIMS_EjecucionParticipantesAutoridades_Crear")]
        public async Task<IActionResult> SIMS_EjecucionParticipantesAutoridades_Crear([FromBody] SIMS_EjecucionParticipantesAutoridades_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionParticipantesAutoridades_Crear(item), "SIMS/SIMS_EjecucionParticipantesAutoridades_Crear"));
    }

        [HttpPost("SIMS_sp_GetSimulacrosByDelegacion")]
        public async Task<IActionResult> SIMS_sp_GetSimulacrosByDelegacion([FromBody] SIMS_sp_GetSimulacrosByDelegacion_DTO item)
        {
            if (item != null)
            {
                item.cCveDelegacion = ResolverAmbitoDelegacion(item.cCveDelegacion);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_sp_GetSimulacrosByDelegacion(item), "SIMS/SIMS_sp_GetSimulacrosByDelegacion"));
        }

        [HttpPost("SIMS_EjecucionBrigadasParticiparon_Leer")]
        public async Task<IActionResult> SIMS_EjecucionBrigadasParticiparon_Leer([FromBody] SIMS_EjecucionBrigadasParticiparon_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionBrigadasParticiparon_Leer(item), "SIMS/SIMS_EjecucionBrigadasParticiparon_Leer"));
    }

        [HttpPost("SIMS_sp_GetPorcentajeCumplimientoByDelegacion")]
        public async Task<IActionResult> SIMS_sp_GetPorcentajeCumplimientoByDelegacion([FromBody] SIMS_sp_GetPorcentajeCumplimientoByDelegacion_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_sp_GetPorcentajeCumplimientoByDelegacion(item), "SIMS/SIMS_sp_GetPorcentajeCumplimientoByDelegacion"));
    }

        [HttpPost("SIMS_AlarmasGuard_Eliminar")]
        public async Task<IActionResult> SIMS_AlarmasGuard_Eliminar([FromBody] SIMS_AlarmasGuard_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasGuard_Eliminar(item), "SIMS/SIMS_AlarmasGuard_Eliminar"));
    }

        [HttpPost("SIMS_DatosSimulacroGabinete_Eliminar")]
        public async Task<IActionResult> SIMS_DatosSimulacroGabinete_Eliminar([FromBody] SIMS_DatosSimulacroGabinete_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacroGabinete_Eliminar(item), "SIMS/SIMS_DatosSimulacroGabinete_Eliminar"));
    }

        [HttpPost("SIMS_EvaluacionGeneral_Eliminar")]
        public async Task<IActionResult> SIMS_EvaluacionGeneral_Eliminar([FromBody] SIMS_EvaluacionGeneral_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EvaluacionGeneral_Eliminar(item), "SIMS/SIMS_EvaluacionGeneral_Eliminar"));
    }

        [HttpPost("SIMS_DatosSimulacroGabinete_Actualizar")]
        public async Task<IActionResult> SIMS_DatosSimulacroGabinete_Actualizar([FromBody] SIMS_DatosSimulacroGabinete_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacroGabinete_Actualizar(item), "SIMS/SIMS_DatosSimulacroGabinete_Actualizar"));
    }

        [HttpPost("SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar")]
        public async Task<IActionResult> SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar([FromBody] SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar(item), "SIMS/SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar"));
    }

        [HttpPost("SIMS_sp_GetEstadisticasSimulacros")]
        public async Task<IActionResult> SIMS_sp_GetEstadisticasSimulacros()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_sp_GetEstadisticasSimulacros(), "SIMS/SIMS_sp_GetEstadisticasSimulacros"));
    }

        [HttpPost("SIMS_ListaEventosAnual_Leer")]
        public async Task<IActionResult> SIMS_ListaEventosAnual_Leer([FromBody] SIMS_ListaEventosAnual_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_ListaEventosAnual_Leer(item), "SIMS/SIMS_ListaEventosAnual_Leer"));
    }

        [HttpPost("SIMS_EjecucionPersonalEvacuado_Eliminar")]
        public async Task<IActionResult> SIMS_EjecucionPersonalEvacuado_Eliminar([FromBody] SIMS_EjecucionPersonalEvacuado_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionPersonalEvacuado_Eliminar(item), "SIMS/SIMS_EjecucionPersonalEvacuado_Eliminar"));
    }

        [HttpPost("SIMS_EvaluacionGeneral_Actualizar")]
        public async Task<IActionResult> SIMS_EvaluacionGeneral_Actualizar([FromBody] SIMS_EvaluacionGeneral_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EvaluacionGeneral_Actualizar(item), "SIMS/SIMS_EvaluacionGeneral_Actualizar"));
    }

        [HttpPost("SIMS_EjecucionParticipantesAutoridades_Leer")]
        public async Task<IActionResult> SIMS_EjecucionParticipantesAutoridades_Leer([FromBody] SIMS_EjecucionParticipantesAutoridades_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionParticipantesAutoridades_Leer(item), "SIMS/SIMS_EjecucionParticipantesAutoridades_Leer"));
    }

        [HttpPost("SIMS_EjecucionEquipoUsado_Crear")]
        public async Task<IActionResult> SIMS_EjecucionEquipoUsado_Crear([FromBody] SIMS_EjecucionEquipoUsado_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoUsado_Crear(item), "SIMS/SIMS_EjecucionEquipoUsado_Crear"));
    }

        [HttpPost("SIMS_ListaEventosOOAD_Leer")]
        public async Task<IActionResult> SIMS_ListaEventosOOAD_Leer([FromBody] SIMS_ListaEventosOOAD_Leer_DTO item)
        {
            if (item != null)
            {
                item.cCveDelegacion = ResolverAmbitoDelegacion(item.cCveDelegacion);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_ListaEventosOOAD_Leer(item), "SIMS/SIMS_ListaEventosOOAD_Leer"));
        }

        [HttpPost("SIMS_EvaluacionGeneral_Leer")]
        public async Task<IActionResult> SIMS_EvaluacionGeneral_Leer([FromBody] SIMS_EvaluacionGeneral_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EvaluacionGeneral_Leer(item), "SIMS/SIMS_EvaluacionGeneral_Leer"));
    }

        [HttpPost("SIMS_EvaluacionGeneral_Crear")]
        public async Task<IActionResult> SIMS_EvaluacionGeneral_Crear([FromBody] SIMS_EvaluacionGeneral_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EvaluacionGeneral_Crear(item), "SIMS/SIMS_EvaluacionGeneral_Crear"));
    }

        [HttpPost("SIMS_EvaluacionGeneralDetalle_Leer")]
        public async Task<IActionResult> SIMS_EvaluacionGeneralDetalle_Leer([FromBody] SIMS_EvaluacionGeneralDetalle_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EvaluacionGeneralDetalle_Leer(item), "SIMS/SIMS_EvaluacionGeneralDetalle_Leer"));
    }

        [HttpPost("SIMS_EjecucionPersonalEvacuado_Crear")]
        public async Task<IActionResult> SIMS_EjecucionPersonalEvacuado_Crear([FromBody] SIMS_EjecucionPersonalEvacuado_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionPersonalEvacuado_Crear(item), "SIMS/SIMS_EjecucionPersonalEvacuado_Crear"));
    }

        [HttpPost("SIMS_EjecucionEquipoUsado_Actualizar")]
        public async Task<IActionResult> SIMS_EjecucionEquipoUsado_Actualizar([FromBody] SIMS_EjecucionEquipoUsado_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoUsado_Actualizar(item), "SIMS/SIMS_EjecucionEquipoUsado_Actualizar"));
    }

        [HttpPost("SIMS_Ejecucion_Leer")]
        public async Task<IActionResult> SIMS_Ejecucion_Leer([FromBody] SIMS_Ejecucion_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_Ejecucion_Leer(item), "SIMS/SIMS_Ejecucion_Leer"));
    }

        [HttpPost("SIMS_EjecucionParticipantesAutoridades_Eliminar")]
        public async Task<IActionResult> SIMS_EjecucionParticipantesAutoridades_Eliminar([FromBody] SIMS_EjecucionParticipantesAutoridades_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionParticipantesAutoridades_Eliminar(item), "SIMS/SIMS_EjecucionParticipantesAutoridades_Eliminar"));
    }

        [HttpPost("SIMS_General_Crear")]
        public async Task<IActionResult> SIMS_General_Crear([FromBody] SIMS_General_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_General_Crear(item), "SIMS/SIMS_General_Crear"));
        }

        [HttpPost("Existe_SIMS_GuarderiaFecha")]
        public async Task<IActionResult> Existe_SIMS_GuarderiaFecha([FromBody] SIMS_ListaEventosGuarderia_Leer_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.Existe_SIMS_GuarderiaFecha(item), "SIMS/Existe_SIMS_GuarderiaFecha"));
        }

        [HttpPost("SIMS_EjecucionBrigadasParticiparon_Crear")]
        public async Task<IActionResult> SIMS_EjecucionBrigadasParticiparon_Crear([FromBody] SIMS_EjecucionBrigadasParticiparon_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionBrigadasParticiparon_Crear(item), "SIMS/SIMS_EjecucionBrigadasParticiparon_Crear"));
    }

        [HttpPost("SIMS_EjecucionEquipoInstalado_Senalizado_Crear")]
        public async Task<IActionResult> SIMS_EjecucionEquipoInstalado_Senalizado_Crear([FromBody] SIMS_EjecucionEquipoInstalado_Senalizado_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoInstalado_Senalizado_Crear(item), "SIMS/SIMS_EjecucionEquipoInstalado_Senalizado_Crear"));
    }

        [HttpPost("SIMS_EjecucionSIAlertamiento_Actualizar")]
        public async Task<IActionResult> SIMS_EjecucionSIAlertamiento_Actualizar([FromBody] SIMS_EjecucionSIAlertamiento_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionSIAlertamiento_Actualizar(item), "SIMS/SIMS_EjecucionSIAlertamiento_Actualizar"));
    }

        [HttpPost("SIMS_AlarmasGuard_Verificacion")]
        public async Task<IActionResult> SIMS_AlarmasGuard_Verificacion([FromBody] SIMS_AlarmasGuard_Verificacion_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasGuard_Verificacion(item), "SIMS/SIMS_AlarmasGuard_Verificacion"));
    }

        [HttpPost("SIMS_Modelo")]
        public async Task<IActionResult> SIMS_Modelo([FromBody] SIMS_Modelo_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_Modelo(item), "SIMS/SIMS_Modelo"));
    }

        [HttpPost("SIMS_AlarmasOOAD_Crear")]
        public async Task<IActionResult> SIMS_AlarmasOOAD_Crear([FromBody] SIMS_AlarmasOOAD_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasOOAD_Crear(item), "SIMS/SIMS_AlarmasOOAD_Crear"));
    }

        [HttpPost("SIMS_ListaEventosGuarderia_Leer")]
        public async Task<IActionResult> SIMS_ListaEventosGuarderia_Leer([FromBody] SIMS_ListaEventosGuarderia_Leer_DTO item)
        {
            if (item != null)
            {
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_ListaEventosGuarderia_Leer(item), "SIMS/SIMS_ListaEventosGuarderia_Leer"));
        }

        [HttpPost("SIMS_Ejecucion_Crear")]
        public async Task<IActionResult> SIMS_Ejecucion_Crear([FromBody] SIMS_Ejecucion_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_Ejecucion_Crear(item), "SIMS/SIMS_Ejecucion_Crear"));
    }

        [HttpPost("SIMS_AlarmasOOAD_Eliminar")]
        public async Task<IActionResult> SIMS_AlarmasOOAD_Eliminar([FromBody] SIMS_AlarmasOOAD_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasOOAD_Eliminar(item), "SIMS/SIMS_AlarmasOOAD_Eliminar"));
    }

        [HttpPost("SIMS_EjecucionParticipantesAutoridades_Actualizar")]
        public async Task<IActionResult> SIMS_EjecucionParticipantesAutoridades_Actualizar([FromBody] SIMS_EjecucionParticipantesAutoridades_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionParticipantesAutoridades_Actualizar(item), "SIMS/SIMS_EjecucionParticipantesAutoridades_Actualizar"));
    }

        [HttpPost("SIMS_sp_GetConteoSimulacrosByUnidad")]
        public async Task<IActionResult> SIMS_sp_GetConteoSimulacrosByUnidad([FromBody] SIMS_sp_GetConteoSimulacrosByUnidad_DTO item)
        {
            if (item != null)
            {
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_sp_GetConteoSimulacrosByUnidad(item), "SIMS/SIMS_sp_GetConteoSimulacrosByUnidad"));
        }

        [HttpPost("SIMS_EjecucionInstitucionApoyo_Crear")]
        public async Task<IActionResult> SIMS_EjecucionInstitucionApoyo_Crear([FromBody] SIMS_EjecucionInstitucionApoyo_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionInstitucionApoyo_Crear(item), "SIMS/SIMS_EjecucionInstitucionApoyo_Crear"));
    }

        [HttpPost("SIMS_Ejecucion_Eliminar")]
        public async Task<IActionResult> SIMS_Ejecucion_Eliminar([FromBody] SIMS_Ejecucion_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_Ejecucion_Eliminar(item), "SIMS/SIMS_Ejecucion_Eliminar"));
    }

        [HttpPost("SIMS_DatosSimulacro_Actualizar")]
        public async Task<IActionResult> SIMS_DatosSimulacro_Actualizar([FromBody] SIMS_DatosSimulacro_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacro_Actualizar(item), "SIMS/SIMS_DatosSimulacro_Actualizar"));
    }

        [HttpPost("SIMS_sp_GetSimulacrosByUnidad")]
        public async Task<IActionResult> SIMS_sp_GetSimulacrosByUnidad([FromBody] SIMS_sp_GetSimulacrosByUnidad_DTO item)
        {
            if (item != null)
            {
                item.iCveUnica = ResolverAmbitoGuarderia(item.iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_sp_GetSimulacrosByUnidad(item), "SIMS/SIMS_sp_GetSimulacrosByUnidad"));
        }

        [HttpPost("SIMS_AlarmasOOAD_Actualizar")]
        public async Task<IActionResult> SIMS_AlarmasOOAD_Actualizar([FromBody] SIMS_AlarmasOOAD_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasOOAD_Actualizar(item), "SIMS/SIMS_AlarmasOOAD_Actualizar"));
    }

        [HttpPost("SIMS_EjecucionPersonalEvacuado_Leer")]
        public async Task<IActionResult> SIMS_EjecucionPersonalEvacuado_Leer([FromBody] SIMS_EjecucionPersonalEvacuado_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionPersonalEvacuado_Leer(item), "SIMS/SIMS_EjecucionPersonalEvacuado_Leer"));
    }

        [HttpPost("SIMS_EjecucionSIAlertamiento_Eliminar")]
        public async Task<IActionResult> SIMS_EjecucionSIAlertamiento_Eliminar([FromBody] SIMS_EjecucionSIAlertamiento_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionSIAlertamiento_Eliminar(item), "SIMS/SIMS_EjecucionSIAlertamiento_Eliminar"));
    }

        [HttpPost("SIMS_AlarmasGuard_Leer")]
        public async Task<IActionResult> SIMS_AlarmasGuard_Leer([FromBody] SIMS_AlarmasGuard_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasGuard_Leer(item), "SIMS/SIMS_AlarmasGuard_Leer"));
    }

        [HttpPost("SIMS_EjecucionEquipoUsado_Leer")]
        public async Task<IActionResult> SIMS_EjecucionEquipoUsado_Leer([FromBody] SIMS_EjecucionEquipoUsado_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoUsado_Leer(item), "SIMS/SIMS_EjecucionEquipoUsado_Leer"));
    }

        [HttpPost("SIMS_General_Actualizar")]
        public async Task<IActionResult> SIMS_General_Actualizar([FromBody] SIMS_General_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_General_Actualizar(item), "SIMS/SIMS_General_Actualizar"));
    }

        [HttpPost("SIMS_ListaEventosGeneralGuarderia_Leer")]
        public async Task<IActionResult> SIMS_ListaEventosGeneralGuarderia_Leer([FromBody] SIMS_ListaEventosGeneralGuarderia_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_ListaEventosGeneralGuarderia_Leer(item), "SIMS/SIMS_ListaEventosGeneralGuarderia_Leer"));
    }

        [HttpPost("SIMS_Registro_Ejecucion")]
        public async Task<IActionResult> SIMS_Registro_Ejecucion([FromBody] SIMS_Registro_Ejecucion_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_Registro_Ejecucion(item), "SIMS/SIMS_Registro_Ejecucion"));
    }

        [HttpPost("SIMS_EjecucionSIAlertamiento_Crear")]
        public async Task<IActionResult> SIMS_EjecucionSIAlertamiento_Crear([FromBody] SIMS_EjecucionSIAlertamiento_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionSIAlertamiento_Crear(item), "SIMS/SIMS_EjecucionSIAlertamiento_Crear"));
    }

        [HttpPost("SIMS_ListaEventosOOADCumplimiento_Leer")]
        public async Task<IActionResult> SIMS_ListaEventosOOADCumplimiento_Leer([FromBody] SIMS_ListaEventosOOADCumplimiento_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_ListaEventosOOADCumplimiento_Leer(item), "SIMS/SIMS_ListaEventosOOADCumplimiento_Leer"));
    }

        [HttpPost("SIMS_ListaEventosGuardCumplimiento_Leer")]
        public async Task<IActionResult> SIMS_ListaEventosGuardCumplimiento_Leer([FromBody] SIMS_ListaEventosGuardCumplimiento_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_ListaEventosGuardCumplimiento_Leer(item), "SIMS/SIMS_ListaEventosGuardCumplimiento_Leer"));
    }

        [HttpPost("SIMS_General_Eliminar")]
        public async Task<IActionResult> SIMS_General_Eliminar([FromBody] SIMS_General_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_General_Eliminar(item), "SIMS/SIMS_General_Eliminar"));
    }

        [HttpPost("SIMS_AlarmasOOAD_Leer")]
        public async Task<IActionResult> SIMS_AlarmasOOAD_Leer([FromBody] SIMS_AlarmasOOAD_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_AlarmasOOAD_Leer(item), "SIMS/SIMS_AlarmasOOAD_Leer"));
    }

        [HttpPost("SIMS_DatosSimulacro_Crear")]
        public async Task<IActionResult> SIMS_DatosSimulacro_Crear([FromBody] SIMS_DatosSimulacro_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_DatosSimulacro_Crear(item), "SIMS/SIMS_DatosSimulacro_Crear"));
    }

        [HttpPost("SIMS_EjecucionEquipoInstalado_Senalizado_Leer")]
        public async Task<IActionResult> SIMS_EjecucionEquipoInstalado_Senalizado_Leer([FromBody] SIMS_EjecucionEquipoInstalado_Senalizado_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionEquipoInstalado_Senalizado_Leer(item), "SIMS/SIMS_EjecucionEquipoInstalado_Senalizado_Leer"));
    }

        [HttpPost("SIMS_EjecucionSIAlertamiento_Leer")]
        public async Task<IActionResult> SIMS_EjecucionSIAlertamiento_Leer([FromBody] SIMS_EjecucionSIAlertamiento_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionSIAlertamiento_Leer(item), "SIMS/SIMS_EjecucionSIAlertamiento_Leer"));
    }

        [HttpPost("SIMS_Ejecucion_Actualizar")]
        public async Task<IActionResult> SIMS_Ejecucion_Actualizar([FromBody] SIMS_Ejecucion_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_Ejecucion_Actualizar(item), "SIMS/SIMS_Ejecucion_Actualizar"));
    }

        [HttpPost("SIMS_EjecucionBrigadasParticiparon_Actualizar")]
        public async Task<IActionResult> SIMS_EjecucionBrigadasParticiparon_Actualizar([FromBody] SIMS_EjecucionBrigadasParticiparon_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_EjecucionBrigadasParticiparon_Actualizar(item), "SIMS/SIMS_EjecucionBrigadasParticiparon_Actualizar"));
    }

        [HttpPost("SIMS_Eliminar_Registro")]
        public async Task<IActionResult> SIMS_Eliminar_Registro([FromBody] SIMS_Eliminar_Registro_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.SIMS_Eliminar_Registro(item), "SIMS/SIMS_Eliminar_Registro"));
    }

    }
}

