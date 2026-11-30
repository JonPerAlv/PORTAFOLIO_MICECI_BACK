using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MIG.BLL.Servicios
{
    public class CVMSService : ICVMSService
    {
        private readonly ICVMSRepository _repo;

        public CVMSService(ICVMSRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> CVMS_Respuestas_Eliminar(CVMS_Respuestas_Eliminar_DTO item)
        {
            return await _repo.CVMS_Respuestas_Eliminar(item);
        }

        public async Task<List<CVMS_AsignacionGuarderias_Leer_Response_DTO>> CVMS_AsignacionGuarderias_Leer(CVMS_AsignacionGuarderias_Leer_DTO item)
        {
            return await _repo.CVMS_AsignacionGuarderias_Leer(item);
        }

        public async Task<List<CVMS_AsignacionGuarderias_Actualizar_Response_DTO>> CVMS_AsignacionGuarderias_Actualizar(CVMS_AsignacionGuarderias_Actualizar_DTO item)
        {
            return await _repo.CVMS_AsignacionGuarderias_Actualizar(item);
        }

        public async Task<List<CVMS_AsignacionGuarderias_Eliminar_Response_DTO>> CVMS_AsignacionGuarderias_Eliminar(CVMS_AsignacionGuarderias_Eliminar_DTO item)
        {
            return await _repo.CVMS_AsignacionGuarderias_Eliminar(item);
        }

        public async Task<bool> CVMS_GuarderiasAsignadas_Leer(CVMS_GuarderiasAsignadas_Leer_DTO item)
        {
            return await _repo.CVMS_GuarderiasAsignadas_Leer(item);
        }

        public async Task<List<CVMS_SemestreActual_Leer_Response_DTO>> CVMS_SemestreActual_Leer()
        {
            return await _repo.CVMS_SemestreActual_Leer();
        }

        public async Task<bool> CVMS_QuitarGuarderiaAsignada(CVMS_QuitarGuarderiaAsignada_DTO item)
        {
            return await _repo.CVMS_QuitarGuarderiaAsignada(item);
        }

        public async Task<bool> CVMS_Respuestas_Actualizar(CVMS_Respuestas_Actualizar_DTO item)
        {
            return await _repo.CVMS_Respuestas_Actualizar(item);
        }

        public async Task<bool> CVMS_CalificacionU(CVMS_CalificacionU_DTO item)
        {
            return await _repo.CVMS_CalificacionU(item);
        }

        public async Task<List<CVMS_Respuestas_Leer_Response_DTO>> CVMS_Respuestas_Leer(CVMS_Respuestas_Leer_DTO item)
        {
            return await _repo.CVMS_Respuestas_Leer(item);
        }

        public async Task<bool> CVMS_Notificacion_Crear(CVMS_Notificacion_Crear_DTO item)
        {
            return await _repo.CVMS_Notificacion_Crear(item);
        }

        public async Task<bool> CVMS_Respuestas_Crear(CVMS_Respuestas_Crear_DTO item)
        {
            return await _repo.CVMS_Respuestas_Crear(item);
        }

        public async Task<List<CVMS_Notificacion_Eliminar_Response_DTO>> CVMS_Notificacion_Eliminar(CVMS_Notificacion_Eliminar_DTO item)
        {
            return await _repo.CVMS_Notificacion_Eliminar(item);
        }

        public async Task<bool> CVMS_CambiarEstatus(CVMS_CambiarEstatus_DTO item)
        {
            return await _repo.CVMS_CambiarEstatus(item);
        }

        public async Task<CVMS_Notificacion_Leer_Response_DTO> CVMS_Notificacion_Leer(CVMS_Notificacion_Leer_DTO item)
        {
            return await _repo.CVMS_Notificacion_Leer(item);
        }

        public async Task<bool> CVMS_Notificacion_Guardar(CVMS_Notificacion_Guardar_DTO item)
        {
            return await _repo.CVMS_Notificacion_Guardar(item);
        }

        public async Task<bool> CVMS_TipoRespuesta_Actualizar(CVMS_TipoRespuesta_Actualizar_DTO item)
        {
            return await _repo.CVMS_TipoRespuesta_Actualizar(item);
        }

        public async Task<bool> CVMS_GuarderiasPorAsignar_Leer(CVMS_GuarderiasPorAsignar_Leer_DTO item)
        {
            return await _repo.CVMS_GuarderiasPorAsignar_Leer(item);
        }

        public async Task<bool> CVMS_Respuestas_Guardar(CVMS_Respuestas_Guardar_DTO item)
        {
            return await _repo.CVMS_Respuestas_Guardar(item);
        }

        public async Task<bool> CVMS_PreguntasActivasCount(CVMS_PreguntasActivasCount_DTO item)
        {
            return await _repo.CVMS_PreguntasActivasCount(item);
        }

        public async Task<bool> CVMS_GuarderiasRegistro_Leer(CVMS_GuarderiasRegistro_Leer_DTO item)
        {
            return await _repo.CVMS_GuarderiasRegistro_Leer(item);
        }

        public async Task<bool> CVMS_PreguntaDiagnosticoR(CVMS_PreguntaDiagnosticoR_DTO item)
        {
            return await _repo.CVMS_PreguntaDiagnosticoR(item);
        }

        public async Task<bool> CVMS_AsignacionActivas(CVMS_AsignacionActivas_DTO item)
        {
            return await _repo.CVMS_AsignacionActivas(item);
        }

        public async Task<List<CVMS_AsignacionGuarderias_Crear_Response_DTO>> CVMS_AsignacionGuarderias_Crear(CVMS_AsignacionGuarderias_Crear_DTO item)
        {
            return await _repo.CVMS_AsignacionGuarderias_Crear(item);
        }

        public async Task<bool> CVMS_Notificacion_Actualizar(CVMS_Notificacion_Actualizar_DTO item)
        {
            return await _repo.CVMS_Notificacion_Actualizar(item);
        }

        public async Task<bool> CVMS_TipoRespuesta_Crear(CVMS_TipoRespuesta_Crear_DTO item)
        {
            return await _repo.CVMS_TipoRespuesta_Crear(item);
        }

        public async Task<bool> CVMS_ReporteRegistrosIncumplimientos(CVMS_ReporteRegistrosIncumplimientos_DTO item)
        {
            return await _repo.CVMS_ReporteRegistrosIncumplimientos(item);
        }

        public async Task<bool> CVMS_TipoRespuesta_Eliminar(CVMS_TipoRespuesta_Eliminar_DTO item)
        {
            return await _repo.CVMS_TipoRespuesta_Eliminar(item);
        }

        public async Task<bool> CVMS_AsignarGuarderia(CVMS_AsignarGuarderia_DTO item)
        {
            return await _repo.CVMS_AsignarGuarderia(item);
        }

        public async Task<bool> CVMS_ReporteIncumplimientos(CVMS_ReporteIncumplimientos_DTO item)
        {
            return await _repo.CVMS_ReporteIncumplimientos(item);
        }

        public async Task<List<CVMS_Registro_Reporte_Response_DTO>> CVMS_Registro_Reporte(CVMS_Registro_Reporte_DTO item)
        {
            return await _repo.CVMS_Registro_Reporte(item);
        }

        public async Task<bool> CVMS_Notificacion_LeerPorPeriodo(CVMS_Notificacion_LeerPorPeriodo_DTO item)
        {
            return await _repo.CVMS_Notificacion_LeerPorPeriodo(item);
        }
        public async Task<string> CVMS_Cuestionario_ObtenerActivo(CVMS_Cuestionario_ObtenerActivo_DTO item)
        {
            return await _repo.CVMS_Cuestionario_ObtenerActivo(item);
        }

        public async Task<int> CVMS_VersionCuestionario_Clonar(CVMS_VersionCuestionario_Clonar_DTO item)
        {
            return await _repo.CVMS_VersionCuestionario_Clonar(item);
        }

        public async Task<List<CVMS_VersionCuestionario_Listar_Response_DTO>> CVMS_VersionCuestionario_Listar()
        {
            return await _repo.CVMS_VersionCuestionario_Listar();
        }

        public async Task<bool> CVMS_VersionCuestionario_GuardarEsquemas(CVMS_VersionCuestionario_GuardarEsquemas_DTO item)
        {
            return await _repo.CVMS_VersionCuestionario_GuardarEsquemas(item);
        }

        public async Task<bool> CVMS_VersionPregunta_GuardarOpciones(CVMS_VersionPregunta_GuardarOpciones_DTO item)
        {
            return await _repo.CVMS_VersionPregunta_GuardarOpciones(item);
        }

        public async Task<int> CVMS_VersionPregunta_Crear(CVMS_VersionPregunta_Crear_DTO item)
        {
            return await _repo.CVMS_VersionPregunta_Crear(item);
        }

        public async Task<bool> CVMS_VersionCuestionario_Activar(CVMS_VersionCuestionario_Activar_DTO item)
        {
            return await _repo.CVMS_VersionCuestionario_Activar(item);
        }

        public async Task<List<CVMS_Guarderias_Leer_Response_DTO>> CVMS_Guarderias_Leer(CVMS_Guarderias_Leer_DTO item)
        {
            return await _repo.CVMS_Guarderias_Leer(item);
        }

        public async Task<bool> CVMS_ReglaNegocio_Guardar(CVMS_ReglaNegocio_Guardar_DTO item)
        {
            return await _repo.CVMS_ReglaNegocio_Guardar(item);
        }

        public async Task<bool> CVMS_ReglaNegocio_Eliminar(CVMS_ReglaNegocio_Eliminar_DTO item)
        {
            return await _repo.CVMS_ReglaNegocio_Eliminar(item);
        }

        public async Task<bool> CVMS_VersionSeccion_Guardar(CVMS_VersionSeccion_Guardar_DTO item)
        {
            return await _repo.CVMS_VersionSeccion_Guardar(item);
        }

        public async Task<CVMS_OOADInicio_Estadisticas_Response_DTO> CVMS_OOADInicio_Estadisticas(CVMS_OOADInicio_Estadisticas_DTO item)
        {
            return await _repo.CVMS_OOADInicio_Estadisticas(item);
        }

        public async Task<IEnumerable<dynamic>> CVMS_ReporteSabana_Horizontal(CVMS_ReporteSabana_Filtros_DTO item)
        {
            return await _repo.CVMS_ReporteSabana_Horizontal(item);
        }

        public async Task<List<CVMS_ReporteSabana_CatalogoPregunta_DTO>> CVMS_ReporteSabana_CatalogoPreguntas(int iAnio, int iSemestre)
        {
            return await _repo.CVMS_ReporteSabana_CatalogoPreguntas(iAnio, iSemestre);
        }

    }
}
