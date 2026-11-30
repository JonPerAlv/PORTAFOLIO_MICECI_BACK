using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface IBRRepository
    {
        Task<List<BR_Observacion_ConsultarPorBrote_Response_DTO>> BR_Observacion_ConsultarPorBrote(BR_Observacion_ConsultarPorBrote_DTO item);
        Task<List<BR_Censo_ConsultarGeneral_Response_DTO>> BR_Censo_ConsultarGeneral(BR_Censo_ConsultarGeneral_DTO item);
        Task<bool> BR_Registro_ActualizarEstatus(BR_Registro_ActualizarEstatus_DTO item);
        Task<bool> BR_Medida_ActualizarSala(BR_Medida_ActualizarSala_DTO item);
        Task<List<BR_Medida_ConsultarPorSala_Response_DTO>> BR_Medida_ConsultarPorSala(BR_Medida_ConsultarPorSala_DTO item);
        Task<bool> BR_Registro_ContarPrioridad(BR_Registro_ContarPrioridad_DTO item);
        Task<List<BR_Registro_ConsultarPorId_Response_DTO>> BR_Registro_ConsultarPorId(BR_Registro_ConsultarPorId_DTO item);
        Task<bool> BR_Medida_ActualizarGeneral(BR_Medida_ActualizarGeneral_DTO item);
        Task<List<BR_Observacion_ConsultarActivas_Response_DTO>> BR_Observacion_ConsultarActivas(BR_Observacion_ConsultarActivas_DTO item);
        Task<bool> BR_CorregisEstatusObservaciones(BR_CorregisEstatusObservaciones_DTO item);
        Task<bool> BR_Registro_ReporteRespuestas();
        Task<List<BR_Observacion_Consultar_Response_DTO>> BR_Observacion_Consultar(BR_Observacion_Consultar_DTO item);
        Task<bool> BR_Registro_ReporteGuarderia(BR_Registro_ReporteGuarderia_DTO item);
        Task<List<BR_Observacion_Insertar_Response_DTO>> BR_Observacion_Insertar(BR_Observacion_Insertar_DTO item);
        Task<List<BR_Medida_ConsultarGenerales_Response_DTO>> BR_Medida_ConsultarGenerales(BR_Medida_ConsultarGenerales_DTO item);
        Task<List<BR_Censo_ValidarMedidas_Response_DTO>> BR_Censo_ValidarMedidas(BR_Censo_ValidarMedidas_DTO item);
        Task<bool> BR_ReadEventosPrioridadMensajes(BR_ReadEventosPrioridadMensajes_DTO item);
        Task<List<BR_Censo_ConsultarConfirmados_Response_DTO>> BR_Censo_ConsultarConfirmados(BR_Censo_ConsultarConfirmados_DTO item);
        Task<List<BR_Instruccion_Consultar_Response_DTO>> BR_Instruccion_Consultar(BR_Instruccion_Consultar_DTO item);
        Task<bool> BR_RepoteRegistros();
        Task<List<BR_Factor_Consultar_Response_DTO>> BR_Factor_Consultar(BR_Factor_Consultar_DTO item);
        Task<bool> BR_RepoteRegistrosGuard(BR_RepoteRegistrosGuard_DTO item);
        Task<List<BR_Observacion_Desactivar_Response_DTO>> BR_Observacion_Desactivar(BR_Observacion_Desactivar_DTO item);
        Task<List<BR_Censo_Reporte_Response_DTO>> BR_Censo_Reporte();
        Task<bool> BR_Registro_ConsultarPrioridad(BR_Registro_ConsultarPrioridad_DTO item);
        Task<List<BR_Censo_ConsultarListaPersonas_Response_DTO>> BR_Censo_ConsultarListaPersonas(BR_Censo_ConsultarListaPersonas_DTO item);
        Task<List<BR_ReadNotificacionDetalle_Response_DTO>> BR_ReadNotificacionDetalle(BR_ReadNotificacionDetalle_DTO item);
        Task<bool> BR_Registro_ConsultarPrioridadDetalle(BR_Registro_ConsultarPrioridadDetalle_DTO item);
        Task<List<BR_RepoteCenso_Response_DTO>> BR_RepoteCenso();
        Task<bool> BR_CensoGuarderia_Reporte(BR_CensoGuarderia_Reporte_DTO item);
        Task<List<BR_Censo_ConsultarRangoFechas_Response_DTO>> BR_Censo_ConsultarRangoFechas(BR_Censo_ConsultarRangoFechas_DTO item);
        Task<bool> BR_ReadEventosPrioridad(BR_ReadEventosPrioridad_DTO item);
        Task<bool> BR_Censo_EliminarPersona(BR_Censo_EliminarPersona_DTO item);
        Task<List<BR_Registro_ConsultarLista_Response_DTO>> BR_Registro_ConsultarLista(BR_Registro_ConsultarLista_DTO item);
        Task<List<BR_Censo_RecalcularContadores_Response_DTO>> BR_Censo_RecalcularContadores(BR_Censo_RecalcularContadores_DTO item);
        Task<bool> BR_Censo_ActualizarContador(BR_Censo_ActualizarContador_DTO item);
        Task<bool> BR_Censo_InicializarBrote(BR_Censo_InicializarBrote_DTO item);
        Task<List<BR_Medida_ConsultarEspecificas_Response_DTO>> BR_Medida_ConsultarEspecificas(BR_Medida_ConsultarEspecificas_DTO item);
        Task<bool> BR_Medida_ActualizarEspecifica(BR_Medida_ActualizarEspecifica_DTO item);
        Task<bool> BR_Registro_ReporteGeneral();
        Task<bool> BR_Observacion_Crear(BR_Observacion_Crear_DTO item);
        Task<List<BR_Registro_ConsultarDetalle_Response_DTO>> BR_Registro_ConsultarDetalle(BR_Registro_ConsultarDetalle_DTO item);
        Task<bool> BR_Censo_Insertar(BR_Censo_Insertar_DTO item);
        Task<bool> BR_Censo_Actualizar(BR_Censo_Insertar_DTO item);
        Task<List<BR_Censo_Consultar_Response_DTO>> BR_Censo_Consultar(BR_Censo_Consultar_DTO item);
        Task<List<BR_Registro_ContarPorEstatus_Response_DTO>> BR_Registro_ContarPorEstatus(BR_Registro_ContarPorEstatus_DTO item);
        Task<List<BR_Censo_ConsultarDetalle_Response_DTO>> BR_Censo_ConsultarDetalle(BR_Censo_ConsultarDetalle_DTO item);
        Task<List<BR_Medida_ConsultarTotalCasos_Response_DTO>> BR_Medida_ConsultarTotalCasos(BR_Medida_ConsultarTotalCasos_DTO item);
        Task<List<BR_Censo_ConsultarDescartados_Response_DTO>> BR_Censo_ConsultarDescartados(BR_Censo_ConsultarDescartados_DTO item);
        Task<bool> BR_Factor_Actualizar(BR_Factor_Actualizar_DTO item);
        Task<bool> BR_Censo_CorregirCURP(BR_Censo_CorregirCURP_DTO item);
        Task<bool> BR_RepoteRegistros_Resp();
        Task<bool> BR_Registro_Insertar(BR_Registro_Insertar_DTO item);
        Task<List<BR_Censo_ActualizarEstatus_Response_DTO>> BR_Censo_ActualizarEstatus(BR_Censo_ActualizarEstatus_DTO item);
    }
}
