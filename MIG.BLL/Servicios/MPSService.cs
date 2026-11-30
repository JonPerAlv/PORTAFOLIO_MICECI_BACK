using AutoMapper;
using MIG.BLL.Servicios.Contrato;
using MIG.DAL.Repositorios.Contrato;
using MIG.DTO;
using MIG.Model;

namespace MIG.BLL.Servicios
{
    public class MPSService : IMPSService
    {


        private readonly IMPSRepository _iMPS_Repository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<MPS_Calendarizacion> _iMPS_Calendarizacion;
        private readonly IGenericRepository<MPS_VisitaGuarderia> _iMPS_VisitaGuarderia;
        private readonly IGenericRepository<V_MPS_Visitas> _iV_MPS_Visitas;
        private readonly IGenericRepository<MPS_EstatusCalendarizacion> _iMPS_EstatusCalendarizacion;
        private readonly IGenericRepository<MPS_TipoRespuesta> _iMPS_TipoRespuesta;
        private readonly IGenericRepository<MPS_Respuestas> _iMPS_Respuestas;
        private readonly IGenericRepository<MPS_VisitaHistorial> _iMPS_VisitaHistorial;


        public MPSService(
            IMPSRepository iMPS_Repository,
            IMapper mapper,
            IGenericRepository<MPS_Calendarizacion> iMPS_Calendarizacion,
            IGenericRepository<MPS_VisitaGuarderia> iMPS_VisitaGuarderia,
            IGenericRepository<V_MPS_Visitas> iV_MPS_Visitas,
            IGenericRepository<MPS_EstatusCalendarizacion> iMPS_EstatusCalendarizacion,
            IGenericRepository<MPS_TipoRespuesta> iMPS_TipoRespuesta,
            IGenericRepository<MPS_Respuestas> iMPS_Respuestas,
            IGenericRepository<MPS_VisitaHistorial> iMPS_VisitaHistorial)
        {
            _iMPS_Repository = iMPS_Repository;
            _mapper = mapper;
            _iMPS_Calendarizacion = iMPS_Calendarizacion;
            _iMPS_VisitaGuarderia = iMPS_VisitaGuarderia;
            _iV_MPS_Visitas = iV_MPS_Visitas;
            _iMPS_EstatusCalendarizacion = iMPS_EstatusCalendarizacion;
            _iMPS_TipoRespuesta = iMPS_TipoRespuesta;
            _iMPS_Respuestas = iMPS_Respuestas;
            _iMPS_VisitaHistorial = iMPS_VisitaHistorial;
        }

        public async Task<List<MPS_CalendarizacionDTO>> MPS_LeerListaCalendarizacionAnio(int iAnio)
        {
            var qry = await _iMPS_Repository.MPS_LeerListaCalendarizacionAnio(iAnio);
            return qry.ToList();
        }

        public async Task<bool> MPS_RegistroCalendarizacion(MPS_CalendarizacionDTO fecha)
        {
            var regIn = new MPS_Calendarizacion
            {
                dFechaCalendario = fecha.dFechaCalendario,
                bActivo = true
            };

            await _iMPS_Calendarizacion.Crear(regIn);
            return true;
        }

        public async Task<bool> MPS_DeleteCalendarizacionAnio(int iAnio)
        {
            await _iMPS_Repository.MPS_DeleteCalendarizacionAnio(iAnio);
            return true;
        }

        public async Task<bool> MPS_GuardarCalendarizacionLote(MPS_GuardarCalendarizacionLoteDTO item)
        {
            return await _iMPS_Repository.MPS_GuardarCalendarizacionLote(item);
        }

        public async Task<List<VSP_MPS_ReadGuarderiasDTO>> VPS_MPS_ReadGuarderiasAsignadas(VSP_MPS_ReadGuarderiasDTO item)
        {
            var qry = await _iMPS_Repository.VPS_MPS_ReadGuarderiasAsignadas(item);
            return qry.ToList();
        }

        public async Task<List<VSP_MPS_ReadGuarderiasDTO>> VPS_MPS_ReadGuarderiasPorAsignar(VSP_MPS_ReadGuarderiasDTO item)
        {
            var qry = await _iMPS_Repository.VPS_MPS_ReadGuarderiasPorAsignar(item);
            return qry.ToList();
        }

        public async Task<bool> MPS_RegistroVisitaGuarderia(MPS_VisitaGuarderiaDTO item)
        {
            await _iMPS_Repository.MPS_RegistroVisitaGuarderia(item);
            return true;
        }

        public async Task<bool> MPS_DeleteVisitaGuarderia(int iCveVisita)
        {
            await _iMPS_Repository.MPS_DeleteVisitaGuarderia(iCveVisita);
            return true;
        }

        public async Task<bool> MPS_UpdateEstatusVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            await _iMPS_Repository.MPS_UpdateEstatusVisitaGuarderia(item);
            return true;
        }

        public async Task<bool> MPS_ReprogramarVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            await _iMPS_Repository.MPS_ReprogramarVisitaGuarderia(item);
            return true;
        }

  

        public async Task<List<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>> MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta(V_MPS_VisitasDTO item)
        {
            var qry = await _iMPS_Repository.MPS_LeerListaVPS_MPS_CatPreguntaActivas_TipoRespuesta(item);
            return qry.ToList();
        }

        public async Task<List<MPS_EstatusCalendarizacionDTO>?> MPS_LeerListaEstatusCalendarizacion()
        {
            return await _iMPS_Repository.MPS_LeerListaEstatusCalendarizacion();
        }

        public async Task<bool> MPS_GestionEstatusCalendarizacion(MPS_EstatusCalendarizacionDTO item)
        {
            await _iMPS_Repository.MPS_GestionEstatusCalendarizacion(item);
            return true;
        }

        public async Task<List<MPS_TipoRespuestaDTO>?> MPS_LeerListaTiposRespuesta()
        {
            return await _iMPS_Repository.MPS_LeerListaTiposRespuesta();
        }

        public async Task<bool> MPS_CancelarVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            await _iMPS_Repository.MPS_CancelarVisitaGuarderia(item);
            return true;
        }

        public async Task<bool> MPS_NoValidadaVisitaGuarderia(MPS_VisitaHistorialDTO item)
        {
            await _iMPS_Repository.MPS_NoValidadaVisitaGuarderia(item);
            return true;
        }

        public async Task<bool> MPS_RegistroRespuesta(MPS_RespuestasDTO item)
        {
            await _iMPS_Repository.MPS_RegistroRespuesta(item);
            return true;
        }

        public async Task<List<MPS_RespuestasDTO>?> MPS_LeerListaRespuestasGuardadas(int iCveVisita)
        {
            return await _iMPS_Repository.MPS_LeerRespuestasGuardadas(iCveVisita);
        }

    

        public async Task<List<VSP_MPS_ReadGuarderiasDTO>?> MPS_LeerListaVisitaGuarderia(int iCveUnica)
        {
            var qry = await _iMPS_Repository.MPS_LeerListaVisitaGuarderia(iCveUnica);
            return qry.ToList();
        }

        public async Task<List<MPS_VisitaHistorialDTO>?> MPS_LeerListaHistorialVisitaGuarderia(int iCveVisita)
        {
            return await _iMPS_Repository.MPS_LeerListaHistorialVisitaGuarderia(iCveVisita);
        }

        public async Task<bool> MPS_GuardarRespuestas(VSPMPSDatosGuardarDTO item)
        {
            int papas = item?.cuestionario?.iTotalPapasAsistentes ?? 0;
            int mamas = item?.cuestionario?.iTotalMamasAsistentes ?? 0;
            if (papas < 0 || mamas < 0 || (papas + mamas) < 3)
            {
                throw new InvalidOperationException("El número total de madres y padres participantes debe ser de al menos 3 personas. Con menos de 3 participantes la visita no puede registrarse ya que es motivo de cancelación.");
            }

            await _iMPS_Repository.MPS_GuardarRespuestas(item);
            return true;
        }

        public async Task<List<MPS_RespuestasDTO>?> MPS_LeerRespuestasGuardadas(int iCveVisita)
        {
            return await _iMPS_Repository.MPS_LeerRespuestasGuardadas(iCveVisita);
        }

        public async Task<MPS_VisitaGuarderiaDTO?> MPS_LeerDetalleActualVisita(int iCveVisita)
        {
            return await _iMPS_Repository.MPS_LeerDetalleActualVisita(iCveVisita);
        }

        public async Task<List<MPS_VisitaRespuestasReporteDTO>?> MPS_LeerRespuestasReporteVisita(int iCveVisita)
        {
            var qry = await _iMPS_Repository.MPS_LeerRespuestasReporteVisita(iCveVisita);
            return qry.ToList();
        }

        public async Task<List<MPS_LeerDetalleProgramacionesAnioDTO>?> MPS_LeerDetalleProgramacionesAnio(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.MPS_LeerDetalleProgramacionesAnio(item);
            return qry.ToList();
        }

        public async Task<List<MPS_LeerDetalleProgramacionesAnioMesDTO>?> MPS_LeerDetalleProgramacionesAnioMes(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.MPS_LeerDetalleProgramacionesAnioMes(item);
            return qry.ToList();
        }

        public async Task<List<MPS_LeerDetalleRespuestasAnioDTO>?> MPS_LeerDetalleRespuestasAnio(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.MPS_LeerDetalleRespuestasAnio(item);
            return qry.ToList();
        }

        public async Task<List<SP_ReporteCumplimientoGuarderiasDTO>?> SP_ReporteCumplimientoGuarderias(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.SP_ReporteCumplimientoGuarderias(item);
            return qry.ToList();
        }

        public async Task<List<SP_ReporteCumplimientoPivoteadoDTO>?> SP_ReporteCumplimientoPivoteado(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.SP_ReporteCumplimientoPivoteado(item);
            return qry.ToList();
        }

        public async Task<List<SP_ReporteCumplimientoVisitasDTO>?> SP_ReporteCumplimientoVisitas(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.SP_ReporteCumplimientoVisitas(item);
            return qry.ToList();
        }

        public async Task<List<SP_ReporteVisitasConMotivoDTO>?> SP_ReporteVisitasConMotivo(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.SP_ReporteVisitasConMotivo(item);
            return qry.ToList();
        }

        public async Task<List<MPS_LeerDetalleRespuestasAnio_36DTO>?> MPS_LeerDetalleRespuestasAnio_36(MPS_FiltroMesAnioDTO item)
        {
            var qry = await _iMPS_Repository.MPS_LeerDetalleRespuestasAnio_36(item);
            return qry.ToList();
        }

        public async Task<List<MPS_CatPreguntaDTO>> MPS_ObtenerPreguntas()
        {
            return await _iMPS_Repository.MPS_ObtenerPreguntas();
        }

        public async Task<List<MPS_CuestionarioDTO>> MPS_Cuestionario_Listar()
        {
            return await _iMPS_Repository.MPS_Cuestionario_Listar();
        }

        public async Task<List<VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO>> MPS_Cuestionario_PreguntasPorId(int iCveCuestionario)
        {
            return await _iMPS_Repository.MPS_Cuestionario_PreguntasPorId(iCveCuestionario);
        }

        public async Task<int> MPS_Cuestionario_Guardar(MPS_CuestionarioDTO cuestionario)
        {
            return await _iMPS_Repository.MPS_Cuestionario_Guardar(cuestionario);
        }

        public async Task<bool> MPS_Cuestionario_Editar(MPS_CuestionarioDTO cuestionario)
        {
            return await _iMPS_Repository.MPS_Cuestionario_Editar(cuestionario);
        }

        public async Task<bool> MPS_Cuestionario_AsociarPregunta(int iCveCuestionario, int iCveRegistroPregunta, int iCveTipoRespuesta)
        {
            return await _iMPS_Repository.MPS_Cuestionario_AsociarPregunta(iCveCuestionario, iCveRegistroPregunta, iCveTipoRespuesta);
        }

        public async Task<bool> MPS_Cuestionario_DesasociarPregunta(int iCveCuestionario, int iCveRegistroPregunta)
        {
            return await _iMPS_Repository.MPS_Cuestionario_DesasociarPregunta(iCveCuestionario, iCveRegistroPregunta);
        }
    }
}
