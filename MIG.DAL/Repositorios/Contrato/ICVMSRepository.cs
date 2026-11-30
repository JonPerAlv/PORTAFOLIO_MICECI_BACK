using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.DAL.Repositorios.Contrato
{
    public interface ICVMSRepository
    {
        Task<bool> CVMS_Respuestas_Eliminar(CVMS_Respuestas_Eliminar_DTO item);
        Task<List<CVMS_AsignacionGuarderias_Leer_Response_DTO>> CVMS_AsignacionGuarderias_Leer(CVMS_AsignacionGuarderias_Leer_DTO item);
        Task<List<CVMS_AsignacionGuarderias_Actualizar_Response_DTO>> CVMS_AsignacionGuarderias_Actualizar(CVMS_AsignacionGuarderias_Actualizar_DTO item);
        Task<List<CVMS_AsignacionGuarderias_Eliminar_Response_DTO>> CVMS_AsignacionGuarderias_Eliminar(CVMS_AsignacionGuarderias_Eliminar_DTO item);
        Task<bool> CVMS_GuarderiasAsignadas_Leer(CVMS_GuarderiasAsignadas_Leer_DTO item);
        Task<List<CVMS_SemestreActual_Leer_Response_DTO>> CVMS_SemestreActual_Leer();
        Task<bool> CVMS_QuitarGuarderiaAsignada(CVMS_QuitarGuarderiaAsignada_DTO item);
        Task<bool> CVMS_Respuestas_Actualizar(CVMS_Respuestas_Actualizar_DTO item);
        Task<bool> CVMS_CalificacionU(CVMS_CalificacionU_DTO item);
        Task<List<CVMS_Respuestas_Leer_Response_DTO>> CVMS_Respuestas_Leer(CVMS_Respuestas_Leer_DTO item);
        Task<bool> CVMS_Notificacion_Crear(CVMS_Notificacion_Crear_DTO item);
        Task<bool> CVMS_Respuestas_Crear(CVMS_Respuestas_Crear_DTO item);
        Task<List<CVMS_Notificacion_Eliminar_Response_DTO>> CVMS_Notificacion_Eliminar(CVMS_Notificacion_Eliminar_DTO item);
        Task<bool> CVMS_CambiarEstatus(CVMS_CambiarEstatus_DTO item);
        Task<CVMS_Notificacion_Leer_Response_DTO> CVMS_Notificacion_Leer(CVMS_Notificacion_Leer_DTO item);
        Task<bool> CVMS_Notificacion_Guardar(CVMS_Notificacion_Guardar_DTO item);
        Task<bool> CVMS_TipoRespuesta_Actualizar(CVMS_TipoRespuesta_Actualizar_DTO item);
        Task<bool> CVMS_GuarderiasPorAsignar_Leer(CVMS_GuarderiasPorAsignar_Leer_DTO item);
        Task<bool> CVMS_Respuestas_Guardar(CVMS_Respuestas_Guardar_DTO item);
        Task<bool> CVMS_PreguntasActivasCount(CVMS_PreguntasActivasCount_DTO item);
        Task<bool> CVMS_GuarderiasRegistro_Leer(CVMS_GuarderiasRegistro_Leer_DTO item);
        Task<bool> CVMS_PreguntaDiagnosticoR(CVMS_PreguntaDiagnosticoR_DTO item);
        Task<bool> CVMS_AsignacionActivas(CVMS_AsignacionActivas_DTO item);
        Task<List<CVMS_AsignacionGuarderias_Crear_Response_DTO>> CVMS_AsignacionGuarderias_Crear(CVMS_AsignacionGuarderias_Crear_DTO item);
        Task<bool> CVMS_Notificacion_Actualizar(CVMS_Notificacion_Actualizar_DTO item);
        Task<bool> CVMS_TipoRespuesta_Crear(CVMS_TipoRespuesta_Crear_DTO item);
        Task<bool> CVMS_ReporteRegistrosIncumplimientos(CVMS_ReporteRegistrosIncumplimientos_DTO item);
        Task<bool> CVMS_TipoRespuesta_Eliminar(CVMS_TipoRespuesta_Eliminar_DTO item);
        Task<bool> CVMS_AsignarGuarderia(CVMS_AsignarGuarderia_DTO item);
        Task<bool> CVMS_ReporteIncumplimientos(CVMS_ReporteIncumplimientos_DTO item);
        Task<List<CVMS_Registro_Reporte_Response_DTO>> CVMS_Registro_Reporte(CVMS_Registro_Reporte_DTO item);
        Task<bool> CVMS_Notificacion_LeerPorPeriodo(CVMS_Notificacion_LeerPorPeriodo_DTO item);
        Task<string> CVMS_Cuestionario_ObtenerActivo(CVMS_Cuestionario_ObtenerActivo_DTO item);
        Task<int> CVMS_VersionCuestionario_Clonar(CVMS_VersionCuestionario_Clonar_DTO item);
        Task<List<CVMS_VersionCuestionario_Listar_Response_DTO>> CVMS_VersionCuestionario_Listar();
        Task<bool> CVMS_VersionCuestionario_GuardarEsquemas(CVMS_VersionCuestionario_GuardarEsquemas_DTO item);
        Task<bool> CVMS_VersionPregunta_GuardarOpciones(CVMS_VersionPregunta_GuardarOpciones_DTO item);
        Task<int> CVMS_VersionPregunta_Crear(CVMS_VersionPregunta_Crear_DTO item);
        Task<bool> CVMS_VersionCuestionario_Activar(CVMS_VersionCuestionario_Activar_DTO item);
        Task<List<CVMS_Guarderias_Leer_Response_DTO>> CVMS_Guarderias_Leer(CVMS_Guarderias_Leer_DTO item);
        Task<bool> CVMS_ReglaNegocio_Guardar(CVMS_ReglaNegocio_Guardar_DTO item);
        Task<bool> CVMS_ReglaNegocio_Eliminar(CVMS_ReglaNegocio_Eliminar_DTO item);
        Task<bool> CVMS_VersionSeccion_Guardar(CVMS_VersionSeccion_Guardar_DTO item);
        Task<CVMS_OOADInicio_Estadisticas_Response_DTO> CVMS_OOADInicio_Estadisticas(CVMS_OOADInicio_Estadisticas_DTO item);
        Task<IEnumerable<dynamic>> CVMS_ReporteSabana_Horizontal(CVMS_ReporteSabana_Filtros_DTO item);
        Task<List<CVMS_ReporteSabana_CatalogoPregunta_DTO>> CVMS_ReporteSabana_CatalogoPreguntas(int iAnio, int iSemestre);
    }
}
