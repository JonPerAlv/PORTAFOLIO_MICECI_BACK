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
    public class CVMSController : BaseApiController
    {
        private readonly ICVMSService _service;

        public CVMSController(ICVMSService service)
        {
            _service = service;
        }

        [HttpPost("CVMS_Respuestas_Eliminar")]
        public async Task<IActionResult> CVMS_Respuestas_Eliminar([FromBody] CVMS_Respuestas_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Respuestas_Eliminar(item), "CVMS/CVMS_Respuestas_Eliminar"));
    }

        [HttpPost("CVMS_AsignacionGuarderias_Leer")]
        public async Task<IActionResult> CVMS_AsignacionGuarderias_Leer([FromBody] CVMS_AsignacionGuarderias_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_AsignacionGuarderias_Leer(item), "CVMS/CVMS_AsignacionGuarderias_Leer"));
    }

        [HttpPost("CVMS_AsignacionGuarderias_Actualizar")]
        public async Task<IActionResult> CVMS_AsignacionGuarderias_Actualizar([FromBody] CVMS_AsignacionGuarderias_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_AsignacionGuarderias_Actualizar(item), "CVMS/CVMS_AsignacionGuarderias_Actualizar"));
    }

        [HttpPost("CVMS_AsignacionGuarderias_Eliminar")]
        public async Task<IActionResult> CVMS_AsignacionGuarderias_Eliminar([FromBody] CVMS_AsignacionGuarderias_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_AsignacionGuarderias_Eliminar(item), "CVMS/CVMS_AsignacionGuarderias_Eliminar"));
    }

        [HttpPost("CVMS_GuarderiasAsignadas_Leer")]
        public async Task<IActionResult> CVMS_GuarderiasAsignadas_Leer([FromBody] CVMS_GuarderiasAsignadas_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_GuarderiasAsignadas_Leer(item), "CVMS/CVMS_GuarderiasAsignadas_Leer"));
    }

        [HttpPost("CVMS_SemestreActual_Leer")]
        public async Task<IActionResult> CVMS_SemestreActual_Leer()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_SemestreActual_Leer(), "CVMS/CVMS_SemestreActual_Leer"));
    }

        [HttpPost("CVMS_QuitarGuarderiaAsignada")]
        public async Task<IActionResult> CVMS_QuitarGuarderiaAsignada([FromBody] CVMS_QuitarGuarderiaAsignada_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_QuitarGuarderiaAsignada(item), "CVMS/CVMS_QuitarGuarderiaAsignada"));
    }

        [HttpPost("CVMS_Respuestas_Actualizar")]
        public async Task<IActionResult> CVMS_Respuestas_Actualizar([FromBody] CVMS_Respuestas_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Respuestas_Actualizar(item), "CVMS/CVMS_Respuestas_Actualizar"));
    }

        [HttpPost("CVMS_CalificacionU")]
        public async Task<IActionResult> CVMS_CalificacionU([FromBody] CVMS_CalificacionU_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_CalificacionU(item), "CVMS/CVMS_CalificacionU"));
    }

        [HttpPost("CVMS_Respuestas_Leer")]
        public async Task<IActionResult> CVMS_Respuestas_Leer([FromBody] CVMS_Respuestas_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Respuestas_Leer(item), "CVMS/CVMS_Respuestas_Leer"));
    }

        [HttpPost("CVMS_Notificacion_Crear")]
        public async Task<IActionResult> CVMS_Notificacion_Crear([FromBody] CVMS_Notificacion_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Notificacion_Crear(item), "CVMS/CVMS_Notificacion_Crear"));
    }

        [HttpPost("CVMS_Respuestas_Crear")]
        public async Task<IActionResult> CVMS_Respuestas_Crear([FromBody] CVMS_Respuestas_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Respuestas_Crear(item), "CVMS/CVMS_Respuestas_Crear"));
    }

        [HttpPost("CVMS_Notificacion_Eliminar")]
        public async Task<IActionResult> CVMS_Notificacion_Eliminar([FromBody] CVMS_Notificacion_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Notificacion_Eliminar(item), "CVMS/CVMS_Notificacion_Eliminar"));
    }

        [HttpPost("CVMS_CambiarEstatus")]
        public async Task<IActionResult> CVMS_CambiarEstatus([FromBody] CVMS_CambiarEstatus_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_CambiarEstatus(item), "CVMS/CVMS_CambiarEstatus"));
    }

        [HttpPost("CVMS_Notificacion_Leer")]
        public async Task<IActionResult> CVMS_Notificacion_Leer([FromBody] CVMS_Notificacion_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Notificacion_Leer(item), "CVMS/CVMS_Notificacion_Leer"));
    }

        [HttpPost("CVMS_Notificacion_Guardar")]
        public async Task<IActionResult> CVMS_Notificacion_Guardar([FromBody] CVMS_Notificacion_Guardar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Notificacion_Guardar(item), "CVMS/CVMS_Notificacion_Guardar"));
    }

        [HttpPost("CVMS_TipoRespuesta_Actualizar")]
        public async Task<IActionResult> CVMS_TipoRespuesta_Actualizar([FromBody] CVMS_TipoRespuesta_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_TipoRespuesta_Actualizar(item), "CVMS/CVMS_TipoRespuesta_Actualizar"));
    }

        [HttpPost("CVMS_GuarderiasPorAsignar_Leer")]
        public async Task<IActionResult> CVMS_GuarderiasPorAsignar_Leer([FromBody] CVMS_GuarderiasPorAsignar_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_GuarderiasPorAsignar_Leer(item), "CVMS/CVMS_GuarderiasPorAsignar_Leer"));
    }

        [HttpPost("CVMS_Respuestas_Guardar")]
        public async Task<IActionResult> CVMS_Respuestas_Guardar([FromBody] CVMS_Respuestas_Guardar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Respuestas_Guardar(item), "CVMS/CVMS_Respuestas_Guardar"));
    }

        [HttpPost("CVMS_PreguntasActivasCount")]
        public async Task<IActionResult> CVMS_PreguntasActivasCount([FromBody] CVMS_PreguntasActivasCount_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_PreguntasActivasCount(item), "CVMS/CVMS_PreguntasActivasCount"));
    }

        [HttpPost("CVMS_GuarderiasRegistro_Leer")]
        public async Task<IActionResult> CVMS_GuarderiasRegistro_Leer([FromBody] CVMS_GuarderiasRegistro_Leer_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_GuarderiasRegistro_Leer(item), "CVMS/CVMS_GuarderiasRegistro_Leer"));
    }

        [HttpPost("CVMS_PreguntaDiagnosticoR")]
        public async Task<IActionResult> CVMS_PreguntaDiagnosticoR([FromBody] CVMS_PreguntaDiagnosticoR_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_PreguntaDiagnosticoR(item), "CVMS/CVMS_PreguntaDiagnosticoR"));
    }

        [HttpPost("CVMS_AsignacionActivas")]
        public async Task<IActionResult> CVMS_AsignacionActivas([FromBody] CVMS_AsignacionActivas_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_AsignacionActivas(item), "CVMS/CVMS_AsignacionActivas"));
    }

        [HttpPost("CVMS_AsignacionGuarderias_Crear")]
        public async Task<IActionResult> CVMS_AsignacionGuarderias_Crear([FromBody] CVMS_AsignacionGuarderias_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_AsignacionGuarderias_Crear(item), "CVMS/CVMS_AsignacionGuarderias_Crear"));
    }

        [HttpPost("CVMS_Notificacion_Actualizar")]
        public async Task<IActionResult> CVMS_Notificacion_Actualizar([FromBody] CVMS_Notificacion_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Notificacion_Actualizar(item), "CVMS/CVMS_Notificacion_Actualizar"));
    }

        [HttpPost("CVMS_TipoRespuesta_Crear")]
        public async Task<IActionResult> CVMS_TipoRespuesta_Crear([FromBody] CVMS_TipoRespuesta_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_TipoRespuesta_Crear(item), "CVMS/CVMS_TipoRespuesta_Crear"));
    }

        [HttpPost("CVMS_ReporteRegistrosIncumplimientos")]
        public async Task<IActionResult> CVMS_ReporteRegistrosIncumplimientos([FromBody] CVMS_ReporteRegistrosIncumplimientos_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_ReporteRegistrosIncumplimientos(item), "CVMS/CVMS_ReporteRegistrosIncumplimientos"));
    }

        [HttpPost("CVMS_TipoRespuesta_Eliminar")]
        public async Task<IActionResult> CVMS_TipoRespuesta_Eliminar([FromBody] CVMS_TipoRespuesta_Eliminar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_TipoRespuesta_Eliminar(item), "CVMS/CVMS_TipoRespuesta_Eliminar"));
    }

        [HttpPost("CVMS_AsignarGuarderia")]
        public async Task<IActionResult> CVMS_AsignarGuarderia([FromBody] CVMS_AsignarGuarderia_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_AsignarGuarderia(item), "CVMS/CVMS_AsignarGuarderia"));
    }

        [HttpPost("CVMS_ReporteIncumplimientos")]
        public async Task<IActionResult> CVMS_ReporteIncumplimientos([FromBody] CVMS_ReporteIncumplimientos_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_ReporteIncumplimientos(item), "CVMS/CVMS_ReporteIncumplimientos"));
    }

        [HttpPost("CVMS_Registro_Reporte")]
        public async Task<IActionResult> CVMS_Registro_Reporte([FromBody] CVMS_Registro_Reporte_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Registro_Reporte(item), "CVMS/CVMS_Registro_Reporte"));
    }

        [HttpPost("CVMS_Notificacion_LeerPorPeriodo")]
        public async Task<IActionResult> CVMS_Notificacion_LeerPorPeriodo([FromBody] CVMS_Notificacion_LeerPorPeriodo_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Notificacion_LeerPorPeriodo(item), "CVMS/CVMS_Notificacion_LeerPorPeriodo"));
        }

        [HttpPost("CVMS_Cuestionario_ObtenerActivo")]
        public async Task<IActionResult> CVMS_Cuestionario_ObtenerActivo([FromBody] CVMS_Cuestionario_ObtenerActivo_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Cuestionario_ObtenerActivo(item), "CVMS/CVMS_Cuestionario_ObtenerActivo"));
        }

        [HttpPost("CVMS_VersionCuestionario_Clonar")]
        public async Task<IActionResult> CVMS_VersionCuestionario_Clonar([FromBody] CVMS_VersionCuestionario_Clonar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_VersionCuestionario_Clonar(item), "CVMS/CVMS_VersionCuestionario_Clonar"));
        }

        [HttpPost("CVMS_VersionCuestionario_Listar")]
        public async Task<IActionResult> CVMS_VersionCuestionario_Listar()
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_VersionCuestionario_Listar(), "CVMS/CVMS_VersionCuestionario_Listar"));
        }

        [HttpPost("CVMS_VersionCuestionario_GuardarEsquemas")]
        public async Task<IActionResult> CVMS_VersionCuestionario_GuardarEsquemas([FromBody] CVMS_VersionCuestionario_GuardarEsquemas_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_VersionCuestionario_GuardarEsquemas(item), "CVMS/CVMS_VersionCuestionario_GuardarEsquemas"));
        }

        [HttpPost("CVMS_VersionPregunta_GuardarOpciones")]
        public async Task<IActionResult> CVMS_VersionPregunta_GuardarOpciones([FromBody] CVMS_VersionPregunta_GuardarOpciones_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_VersionPregunta_GuardarOpciones(item), "CVMS/CVMS_VersionPregunta_GuardarOpciones"));
        }

        [HttpPost("CVMS_VersionPregunta_Crear")]
        public async Task<IActionResult> CVMS_VersionPregunta_Crear([FromBody] CVMS_VersionPregunta_Crear_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_VersionPregunta_Crear(item), "CVMS/CVMS_VersionPregunta_Crear"));
        }

        [HttpPost("CVMS_VersionCuestionario_Activar")]
        public async Task<IActionResult> CVMS_VersionCuestionario_Activar([FromBody] CVMS_VersionCuestionario_Activar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_VersionCuestionario_Activar(item), "CVMS/CVMS_VersionCuestionario_Activar"));
        }

        [HttpPost("CVMS_Guarderias_Leer")]
        public async Task<IActionResult> CVMS_Guarderias_Leer([FromBody] CVMS_Guarderias_Leer_DTO item)
        {
            if (item != null)
            {
                item.p_cCveDelegacion = ResolverAmbitoDelegacion(item.p_cCveDelegacion);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_Guarderias_Leer(item), "CVMS/CVMS_Guarderias_Leer"));
        }

        [HttpPost("CVMS_ReglaNegocio_Guardar")]
        public async Task<IActionResult> CVMS_ReglaNegocio_Guardar([FromBody] CVMS_ReglaNegocio_Guardar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_ReglaNegocio_Guardar(item), "CVMS/CVMS_ReglaNegocio_Guardar"));
        }

        [HttpPost("CVMS_ReglaNegocio_Eliminar")]
        public async Task<IActionResult> CVMS_ReglaNegocio_Eliminar([FromBody] CVMS_ReglaNegocio_Eliminar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_ReglaNegocio_Eliminar(item), "CVMS/CVMS_ReglaNegocio_Eliminar"));
        }

        [HttpPost("CVMS_VersionSeccion_Guardar")]
        public async Task<IActionResult> CVMS_VersionSeccion_Guardar([FromBody] CVMS_VersionSeccion_Guardar_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_VersionSeccion_Guardar(item), "CVMS/CVMS_VersionSeccion_Guardar"));
        }

        [HttpPost("CVMS_OOADInicio_Estadisticas")]
        public async Task<IActionResult> CVMS_OOADInicio_Estadisticas([FromBody] CVMS_OOADInicio_Estadisticas_DTO item)
        {
            if (item != null)
            {
                item.p_cCveDelegacion = ResolverAmbitoDelegacion(item.p_cCveDelegacion);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_OOADInicio_Estadisticas(item), "CVMS/CVMS_OOADInicio_Estadisticas"));
        }

        [HttpPost("CVMS_ReporteSabana_Horizontal")]
        public async Task<IActionResult> CVMS_ReporteSabana_Horizontal([FromBody] CVMS_ReporteSabana_Filtros_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_ReporteSabana_Horizontal(item), "CVMS/CVMS_ReporteSabana_Horizontal"));
        }

        [HttpPost("CVMS_ReporteSabana_CatalogoPreguntas")]
        public async Task<IActionResult> CVMS_ReporteSabana_CatalogoPreguntas([FromBody] CVMS_ReporteSabana_Filtros_DTO item)
        {
            return Ok(await ResponseHelper.WrapAsync(() => _service.CVMS_ReporteSabana_CatalogoPreguntas(item.p_iAnio, item.p_iSemestre), "CVMS/CVMS_ReporteSabana_CatalogoPreguntas"));
        }
    }
}
