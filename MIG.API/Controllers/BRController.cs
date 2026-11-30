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
    public class BRController : BaseApiController
    {
        private readonly IBRService _service;

        public BRController(IBRService service)
        {
            _service = service;
        }

        [HttpPost("BR_Observacion_ConsultarPorBrote")]
        public async Task<IActionResult> BR_Observacion_ConsultarPorBrote([FromBody] BR_Observacion_ConsultarPorBrote_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Observacion_ConsultarPorBrote(item), "BR/BR_Observacion_ConsultarPorBrote"));
    }

        [HttpPost("BR_Censo_ConsultarGeneral")]
        public async Task<IActionResult> BR_Censo_ConsultarGeneral([FromBody] BR_Censo_ConsultarGeneral_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ConsultarGeneral(item), "BR/BR_Censo_ConsultarGeneral"));
    }

        [HttpPost("BR_Registro_ActualizarEstatus")]
        public async Task<IActionResult> BR_Registro_ActualizarEstatus([FromBody] BR_Registro_ActualizarEstatus_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ActualizarEstatus(item), "BR/BR_Registro_ActualizarEstatus"));
    }

        [HttpPost("BR_Medida_ActualizarSala")]
        public async Task<IActionResult> BR_Medida_ActualizarSala([FromBody] BR_Medida_ActualizarSala_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Medida_ActualizarSala(item), "BR/BR_Medida_ActualizarSala"));
    }

        [HttpPost("BR_Medida_ConsultarPorSala")]
        public async Task<IActionResult> BR_Medida_ConsultarPorSala([FromBody] BR_Medida_ConsultarPorSala_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Medida_ConsultarPorSala(item), "BR/BR_Medida_ConsultarPorSala"));
    }

        [HttpPost("BR_Registro_ContarPrioridad")]
        public async Task<IActionResult> BR_Registro_ContarPrioridad([FromBody] BR_Registro_ContarPrioridad_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ContarPrioridad(item), "BR/BR_Registro_ContarPrioridad"));
    }

        [HttpPost("BR_Registro_ConsultarPorId")]
        public async Task<IActionResult> BR_Registro_ConsultarPorId([FromBody] BR_Registro_ConsultarPorId_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ConsultarPorId(item), "BR/BR_Registro_ConsultarPorId"));
    }

        [HttpPost("BR_Medida_ActualizarGeneral")]
        public async Task<IActionResult> BR_Medida_ActualizarGeneral([FromBody] BR_Medida_ActualizarGeneral_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Medida_ActualizarGeneral(item), "BR/BR_Medida_ActualizarGeneral"));
    }

        [HttpPost("BR_Observacion_ConsultarActivas")]
        public async Task<IActionResult> BR_Observacion_ConsultarActivas([FromBody] BR_Observacion_ConsultarActivas_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Observacion_ConsultarActivas(item), "BR/BR_Observacion_ConsultarActivas"));
    }

        [HttpPost("BR_CorregisEstatusObservaciones")]
        public async Task<IActionResult> BR_CorregisEstatusObservaciones([FromBody] BR_CorregisEstatusObservaciones_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_CorregisEstatusObservaciones(item), "BR/BR_CorregisEstatusObservaciones"));
    }

        [HttpPost("BR_Registro_ReporteRespuestas")]
        public async Task<IActionResult> BR_Registro_ReporteRespuestas()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ReporteRespuestas(), "BR/BR_Registro_ReporteRespuestas"));
    }

        [HttpPost("BR_Observacion_Consultar")]
        public async Task<IActionResult> BR_Observacion_Consultar([FromBody] BR_Observacion_Consultar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Observacion_Consultar(item), "BR/BR_Observacion_Consultar"));
    }

        [HttpPost("BR_Registro_ReporteGuarderia")]
        public async Task<IActionResult> BR_Registro_ReporteGuarderia([FromBody] BR_Registro_ReporteGuarderia_DTO item)
        {
            if (item != null)
            {
                item.p_iCveUnica = ResolverAmbitoGuarderia(item.p_iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ReporteGuarderia(item), "BR/BR_Registro_ReporteGuarderia"));
        }

        [HttpPost("BR_Observacion_Insertar")]
        public async Task<IActionResult> BR_Observacion_Insertar([FromBody] BR_Observacion_Insertar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Observacion_Insertar(item), "BR/BR_Observacion_Insertar"));
    }

        [HttpPost("BR_Medida_ConsultarGenerales")]
        public async Task<IActionResult> BR_Medida_ConsultarGenerales([FromBody] BR_Medida_ConsultarGenerales_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Medida_ConsultarGenerales(item), "BR/BR_Medida_ConsultarGenerales"));
    }

        [HttpPost("BR_Censo_ValidarMedidas")]
        public async Task<IActionResult> BR_Censo_ValidarMedidas([FromBody] BR_Censo_ValidarMedidas_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ValidarMedidas(item), "BR/BR_Censo_ValidarMedidas"));
    }

        [HttpPost("BR_ReadEventosPrioridadMensajes")]
        public async Task<IActionResult> BR_ReadEventosPrioridadMensajes([FromBody] BR_ReadEventosPrioridadMensajes_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_ReadEventosPrioridadMensajes(item), "BR/BR_ReadEventosPrioridadMensajes"));
    }

        [HttpPost("BR_Censo_ConsultarConfirmados")]
        public async Task<IActionResult> BR_Censo_ConsultarConfirmados([FromBody] BR_Censo_ConsultarConfirmados_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ConsultarConfirmados(item), "BR/BR_Censo_ConsultarConfirmados"));
    }

        [HttpPost("BR_Instruccion_Consultar")]
        public async Task<IActionResult> BR_Instruccion_Consultar([FromBody] BR_Instruccion_Consultar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Instruccion_Consultar(item), "BR/BR_Instruccion_Consultar"));
    }

        [HttpPost("BR_RepoteRegistros")]
        public async Task<IActionResult> BR_RepoteRegistros()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_RepoteRegistros(), "BR/BR_RepoteRegistros"));
    }

        [HttpPost("BR_Factor_Consultar")]
        public async Task<IActionResult> BR_Factor_Consultar([FromBody] BR_Factor_Consultar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Factor_Consultar(item), "BR/BR_Factor_Consultar"));
    }

        [HttpPost("BR_RepoteRegistrosGuard")]
        public async Task<IActionResult> BR_RepoteRegistrosGuard([FromBody] BR_RepoteRegistrosGuard_DTO item)
        {
            if (item != null)
            {
                item.p_iCveUnica = ResolverAmbitoGuarderia(item.p_iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.BR_RepoteRegistrosGuard(item), "BR/BR_RepoteRegistrosGuard"));
        }

        [HttpPost("BR_Observacion_Desactivar")]
        public async Task<IActionResult> BR_Observacion_Desactivar([FromBody] BR_Observacion_Desactivar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Observacion_Desactivar(item), "BR/BR_Observacion_Desactivar"));
    }

        [HttpPost("BR_Censo_Reporte")]
        public async Task<IActionResult> BR_Censo_Reporte()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_Reporte(), "BR/BR_Censo_Reporte"));
    }

        [HttpPost("BR_Registro_ConsultarPrioridad")]
        public async Task<IActionResult> BR_Registro_ConsultarPrioridad([FromBody] BR_Registro_ConsultarPrioridad_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ConsultarPrioridad(item), "BR/BR_Registro_ConsultarPrioridad"));
    }

        [HttpPost("BR_Censo_ConsultarListaPersonas")]
        public async Task<IActionResult> BR_Censo_ConsultarListaPersonas([FromBody] BR_Censo_ConsultarListaPersonas_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ConsultarListaPersonas(item), "BR/BR_Censo_ConsultarListaPersonas"));
    }

        [HttpPost("BR_ReadNotificacionDetalle")]
        public async Task<IActionResult> BR_ReadNotificacionDetalle([FromBody] BR_ReadNotificacionDetalle_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_ReadNotificacionDetalle(item), "BR/BR_ReadNotificacionDetalle"));
    }

        [HttpPost("BR_Registro_ConsultarPrioridadDetalle")]
        public async Task<IActionResult> BR_Registro_ConsultarPrioridadDetalle([FromBody] BR_Registro_ConsultarPrioridadDetalle_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ConsultarPrioridadDetalle(item), "BR/BR_Registro_ConsultarPrioridadDetalle"));
    }

        [HttpPost("BR_RepoteCenso")]
        public async Task<IActionResult> BR_RepoteCenso()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_RepoteCenso(), "BR/BR_RepoteCenso"));
    }

        [HttpPost("BR_CensoGuarderia_Reporte")]
        public async Task<IActionResult> BR_CensoGuarderia_Reporte([FromBody] BR_CensoGuarderia_Reporte_DTO item)
        {
            if (item != null)
            {
                item.p_iCveUnica = ResolverAmbitoGuarderia(item.p_iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.BR_CensoGuarderia_Reporte(item), "BR/BR_CensoGuarderia_Reporte"));
        }

        [HttpPost("BR_Censo_ConsultarRangoFechas")]
        public async Task<IActionResult> BR_Censo_ConsultarRangoFechas([FromBody] BR_Censo_ConsultarRangoFechas_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ConsultarRangoFechas(item), "BR/BR_Censo_ConsultarRangoFechas"));
    }

        [HttpPost("BR_ReadEventosPrioridad")]
        public async Task<IActionResult> BR_ReadEventosPrioridad([FromBody] BR_ReadEventosPrioridad_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_ReadEventosPrioridad(item), "BR/BR_ReadEventosPrioridad"));
    }

        [HttpPost("BR_Censo_EliminarPersona")]
        public async Task<IActionResult> BR_Censo_EliminarPersona([FromBody] BR_Censo_EliminarPersona_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_EliminarPersona(item), "BR/BR_Censo_EliminarPersona"));
    }

        [HttpPost("BR_Registro_ConsultarLista")]
        public async Task<IActionResult> BR_Registro_ConsultarLista([FromBody] BR_Registro_ConsultarLista_DTO item)
        {
            if (item != null)
            {
                item.p_iCveUnica = ResolverAmbitoGuarderia(item.p_iCveUnica);
                item.p_cCveDelegacion = ResolverAmbitoDelegacion(item.p_cCveDelegacion);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ConsultarLista(item), "BR/BR_Registro_ConsultarLista"));
        }

        [HttpPost("BR_Censo_RecalcularContadores")]
        public async Task<IActionResult> BR_Censo_RecalcularContadores([FromBody] BR_Censo_RecalcularContadores_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_RecalcularContadores(item), "BR/BR_Censo_RecalcularContadores"));
    }

        [HttpPost("BR_Censo_ActualizarContador")]
        public async Task<IActionResult> BR_Censo_ActualizarContador([FromBody] BR_Censo_ActualizarContador_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ActualizarContador(item), "BR/BR_Censo_ActualizarContador"));
    }

        [HttpPost("BR_Censo_InicializarBrote")]
        public async Task<IActionResult> BR_Censo_InicializarBrote([FromBody] BR_Censo_InicializarBrote_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_InicializarBrote(item), "BR/BR_Censo_InicializarBrote"));
    }

        [HttpPost("BR_Medida_ConsultarEspecificas")]
        public async Task<IActionResult> BR_Medida_ConsultarEspecificas([FromBody] BR_Medida_ConsultarEspecificas_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Medida_ConsultarEspecificas(item), "BR/BR_Medida_ConsultarEspecificas"));
    }

        [HttpPost("BR_Medida_ActualizarEspecifica")]
        public async Task<IActionResult> BR_Medida_ActualizarEspecifica([FromBody] BR_Medida_ActualizarEspecifica_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Medida_ActualizarEspecifica(item), "BR/BR_Medida_ActualizarEspecifica"));
    }

        [HttpPost("BR_Registro_ReporteGeneral")]
        public async Task<IActionResult> BR_Registro_ReporteGeneral()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ReporteGeneral(), "BR/BR_Registro_ReporteGeneral"));
    }

        [HttpPost("BR_Observacion_Crear")]
        public async Task<IActionResult> BR_Observacion_Crear([FromBody] BR_Observacion_Crear_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Observacion_Crear(item), "BR/BR_Observacion_Crear"));
    }

        [HttpPost("BR_Registro_ConsultarDetalle")]
        public async Task<IActionResult> BR_Registro_ConsultarDetalle([FromBody] BR_Registro_ConsultarDetalle_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ConsultarDetalle(item), "BR/BR_Registro_ConsultarDetalle"));
    }

        [HttpPost("BR_Censo_Insertar")]
        public async Task<IActionResult> BR_Censo_Insertar([FromBody] BR_Censo_Insertar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_Insertar(item), "BR/BR_Censo_Insertar"));
    }

        [HttpPost("BR_Censo_Actualizar")]
        public async Task<IActionResult> BR_Censo_Actualizar([FromBody] BR_Censo_Insertar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_Actualizar(item), "BR/BR_Censo_Actualizar"));
    }

        [HttpPost("BR_Censo_Consultar")]
        public async Task<IActionResult> BR_Censo_Consultar([FromBody] BR_Censo_Consultar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_Consultar(item), "BR/BR_Censo_Consultar"));
    }

        [HttpPost("BR_Registro_ContarPorEstatus")]
        public async Task<IActionResult> BR_Registro_ContarPorEstatus([FromBody] BR_Registro_ContarPorEstatus_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_ContarPorEstatus(item), "BR/BR_Registro_ContarPorEstatus"));
    }

        [HttpPost("BR_Censo_ConsultarDetalle")]
        public async Task<IActionResult> BR_Censo_ConsultarDetalle([FromBody] BR_Censo_ConsultarDetalle_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ConsultarDetalle(item), "BR/BR_Censo_ConsultarDetalle"));
    }

        [HttpPost("BR_Medida_ConsultarTotalCasos")]
        public async Task<IActionResult> BR_Medida_ConsultarTotalCasos([FromBody] BR_Medida_ConsultarTotalCasos_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Medida_ConsultarTotalCasos(item), "BR/BR_Medida_ConsultarTotalCasos"));
    }

        [HttpPost("BR_Censo_ConsultarDescartados")]
        public async Task<IActionResult> BR_Censo_ConsultarDescartados([FromBody] BR_Censo_ConsultarDescartados_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ConsultarDescartados(item), "BR/BR_Censo_ConsultarDescartados"));
    }

        [HttpPost("BR_Factor_Actualizar")]
        public async Task<IActionResult> BR_Factor_Actualizar([FromBody] BR_Factor_Actualizar_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Factor_Actualizar(item), "BR/BR_Factor_Actualizar"));
    }

        [HttpPost("BR_Censo_CorregirCURP")]
        public async Task<IActionResult> BR_Censo_CorregirCURP([FromBody] BR_Censo_CorregirCURP_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_CorregirCURP(item), "BR/BR_Censo_CorregirCURP"));
    }

        [HttpPost("BR_RepoteRegistros_Resp")]
        public async Task<IActionResult> BR_RepoteRegistros_Resp()
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_RepoteRegistros_Resp(), "BR/BR_RepoteRegistros_Resp"));
    }

        [HttpPost("BR_Registro_Insertar")]
        public async Task<IActionResult> BR_Registro_Insertar([FromBody] BR_Registro_Insertar_DTO item)
        {
            if (item != null)
            {
                item.p_iCveUnica = ResolverAmbitoGuarderia(item.p_iCveUnica);
            }
            return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Registro_Insertar(item), "BR/BR_Registro_Insertar"));
        }

        [HttpPost("BR_Censo_ActualizarEstatus")]
        public async Task<IActionResult> BR_Censo_ActualizarEstatus([FromBody] BR_Censo_ActualizarEstatus_DTO item)
        {
        return Ok(await ResponseHelper.WrapAsync(() => _service.BR_Censo_ActualizarEstatus(item), "BR/BR_Censo_ActualizarEstatus"));
    }

    }
}

