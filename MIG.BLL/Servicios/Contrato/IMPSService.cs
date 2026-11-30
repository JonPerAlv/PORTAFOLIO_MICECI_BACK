using MIG.DTO;

namespace MIG.BLL.Servicios.Contrato
{
    public interface IMPSService
    {
        Task<List<MPS_CalendarizacionDTO>> MPS_LeerListaCalendarizacionAnio(int iAnio);
        Task<bool> MPS_RegistroCalendarizacion(MPS_CalendarizacionDTO fecha);
        Task<bool> MPS_DeleteCalendarizacionAnio(int iAnio);
        Task<bool> MPS_GuardarCalendarizacionLote(MPS_GuardarCalendarizacionLoteDTO item);
        Task<List<VSP_MPS_ReadGuarderiasDTO>?> VPS_MPS_ReadGuarderiasAsignadas(VSP_MPS_ReadGuarderiasDTO item);
        Task<List<VSP_MPS_ReadGuarderiasDTO>?> VPS_MPS_ReadGuarderiasPorAsignar(VSP_MPS_ReadGuarderiasDTO item);
        Task<bool> MPS_RegistroVisitaGuarderia(MPS_VisitaGuarderiaDTO item);
        Task<bool> MPS_DeleteVisitaGuarderia(int iCveVisita);
        Task<bool> MPS_UpdateEstatusVisitaGuarderia(MPS_VisitaHistorialDTO item);
        Task<bool> MPS_ReprogramarVisitaGuarderia(MPS_VisitaHistorialDTO item);
        Task<List<VSP_MPS_ReadGuarderiasDTO>?> MPS_LeerListaVisitaGuarderia(int iCveUnica);
        Task<List<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>?> MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta(V_MPS_VisitasDTO item);
        Task<List<MPS_EstatusCalendarizacionDTO>?> MPS_LeerListaEstatusCalendarizacion();
        Task<bool> MPS_GestionEstatusCalendarizacion(MPS_EstatusCalendarizacionDTO fecha);
        Task<List<MPS_TipoRespuestaDTO>?> MPS_LeerListaTiposRespuesta();
        Task<bool> MPS_CancelarVisitaGuarderia(MPS_VisitaHistorialDTO item);
        Task<bool> MPS_NoValidadaVisitaGuarderia(MPS_VisitaHistorialDTO item);
        Task<bool> MPS_RegistroRespuesta(MPS_RespuestasDTO item);
        Task<List<MPS_RespuestasDTO>?> MPS_LeerListaRespuestasGuardadas(int iCveVisita);
        Task<List<MPS_RespuestasDTO>?> MPS_LeerRespuestasGuardadas(int iCveVisita);
        Task<List<MPS_VisitaHistorialDTO>?> MPS_LeerListaHistorialVisitaGuarderia(int iCveVisita);
        Task<bool> MPS_GuardarRespuestas(VSPMPSDatosGuardarDTO item);
        Task<MPS_VisitaGuarderiaDTO?> MPS_LeerDetalleActualVisita(int iCveVisita);
        Task<List<MPS_VisitaRespuestasReporteDTO>?> MPS_LeerRespuestasReporteVisita(int iCveVisita);
        Task<List<MPS_LeerDetalleProgramacionesAnioDTO>?> MPS_LeerDetalleProgramacionesAnio(MPS_FiltroMesAnioDTO item);
        Task<List<MPS_LeerDetalleProgramacionesAnioMesDTO>?> MPS_LeerDetalleProgramacionesAnioMes(MPS_FiltroMesAnioDTO item);
        Task<List<MPS_LeerDetalleRespuestasAnioDTO>?> MPS_LeerDetalleRespuestasAnio(MPS_FiltroMesAnioDTO item);
        Task<List<SP_ReporteCumplimientoGuarderiasDTO>?> SP_ReporteCumplimientoGuarderias(MPS_FiltroMesAnioDTO item);
        Task<List<SP_ReporteCumplimientoPivoteadoDTO>?> SP_ReporteCumplimientoPivoteado(MPS_FiltroMesAnioDTO item);
        Task<List<SP_ReporteCumplimientoVisitasDTO>?> SP_ReporteCumplimientoVisitas(MPS_FiltroMesAnioDTO item);
        Task<List<SP_ReporteVisitasConMotivoDTO>?> SP_ReporteVisitasConMotivo(MPS_FiltroMesAnioDTO item);
        Task<List<MPS_LeerDetalleRespuestasAnio_36DTO>?> MPS_LeerDetalleRespuestasAnio_36(MPS_FiltroMesAnioDTO item);
        Task<List<MPS_CatPreguntaDTO>> MPS_ObtenerPreguntas();
        Task<List<MPS_CuestionarioDTO>> MPS_Cuestionario_Listar();
        Task<List<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>> MPS_Cuestionario_PreguntasPorId(int iCveCuestionario);
        Task<int> MPS_Cuestionario_Guardar(MPS_CuestionarioDTO cuestionario);
        Task<bool> MPS_Cuestionario_Editar(MPS_CuestionarioDTO cuestionario);
        Task<bool> MPS_Cuestionario_AsociarPregunta(int iCveCuestionario, int iCveRegistroPregunta, int iCveTipoRespuesta);
        Task<bool> MPS_Cuestionario_DesasociarPregunta(int iCveCuestionario, int iCveRegistroPregunta);
    }
}