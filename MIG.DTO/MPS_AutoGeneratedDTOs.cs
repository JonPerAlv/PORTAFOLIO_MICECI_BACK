using System;
namespace MIG.DTO
{
    public class MPS_Cuestionario_Leer_DTO
    {
        public int? iCveCuestionario { get; set; }
    }
    public class MPS_TipoRespuesta_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class MPS_VisitasReprogramaciones_Leer_DTO
    {
        public int? iCveReprogramacion { get; set; }
        public int? iCveVisita { get; set; }
    }
    public class MPS_VisitaHistorial_Leer_DTO
    {
        public int? iCveHistorial { get; set; }
        public int? iCveVisita { get; set; }
    }
    public class MPS_Calendarizacion_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public DateTime? dFechaCalendario { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_Cuestionario_Crear_DTO
    {
        public DateTime? dFechaInicia { get; set; }
        public DateTime? dFechaFin { get; set; }
        public bool? bActiva { get; set; }
    }
    public class MPS_VisitaGuarderia_Leer_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class MPS_EstatusCalendarizacion_Crear_DTO
    {
        public int? iAnio { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_NoValidadaVisitaGuarderia_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveUsuario { get; set; }
        public string cMotivo { get; set; }
        public int? iAnio { get; set; }
    }
    public class MPS_Cuestionario_Actualizar_DTO
    {
        public int? iCveCuestionario { get; set; }
        public DateTime? dFechaInicia { get; set; }
        public DateTime? dFechaFin { get; set; }
        public bool? bActiva { get; set; }
    }
    public class MPS_VisitasReprogramaciones_Eliminar_DTO
    {
        public int? iCveReprogramacion { get; set; }
    }
    public class MPS_LeerDetalleRespuestasAnio_v2025_1_DTO
    {
        public int? iAnio { get; set; }
        public int? iMes { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class MPS_Respuestas_Actualizar_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
        public int? iRespuesta { get; set; }
    }
    public class MPS_RegistroRespuesta_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveRegistroPregunta { get; set; }
        public int? iRespuesta { get; set; }
    }
    public class MPS_CancelarVisitaGuarderia_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveUsuario { get; set; }
        public string cMotivo { get; set; }
    }
    public class MPS_VisitasCancelaciones_Eliminar_DTO
    {
        public int? iCveCancelacion { get; set; }
    }
    public class MPS_VisitaGuarderia_Eliminar_DTO
    {
        public int? iCveVisita { get; set; }
    }
    public class MPS_VisitaGuarderia_Actualizar_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveUnica { get; set; }
        public int? iAnio { get; set; }
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaProgramacion { get; set; }
        public DateTime? dFechaRealizada { get; set; }
        public bool? bReprogramada { get; set; }
        public double? fCalificacion { get; set; }
        public int? iCveEstatusVisita { get; set; }
        public int? iTotalPapasAsistentes { get; set; }
        public int? iTotalMamasAsistentes { get; set; }
    }
    public class MPS_ReprogramarVisitaGuarderia_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public string cMotivo { get; set; }
    }
    public class MPS_Respuestas_Eliminar_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
    }
    public class MPS_LeerListaVisitaGuarderia_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class MPS_VisitaHistorial_Eliminar_DTO
    {
        public int? iCveHistorial { get; set; }
    }
    public class MPS_DeleteVisitaGuarderia_DTO
    {
        public int? iCveVisita { get; set; }
    }
    public class MPS_Respuestas_Leer_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
        public int? iCveVisita { get; set; }
    }
    public class MPS_DeleteCalendarizacionAnio_DTO
    {
        public int? iAnio { get; set; }
    }
    public class MPS_TipoRespuesta_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveCatTipoRespuesta { get; set; }
        public string cDescRespuesta { get; set; }
        public int? iValor { get; set; }
        public bool? bActiva { get; set; }
    }
    public class MPS_GestionEstatusCalendarizacion_DTO
    {
        public int? iAnio { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_LeerRespuestasReporteVisita_DTO
    {
        public int? iCveVisita { get; set; }
    }
    public class MPS_Calendarizacion_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class MPS_EstatusCalendarizacion_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class MPS_CuestionarioRealizado_DTO
    {
        public int? iCveUsuario { get; set; }
        public int? iCveVisita { get; set; }
        public int? iTotalPapasAsistentes { get; set; }
        public int? iTotalMamasAsistentes { get; set; }
        public bool? bEnvioManual { get; set; }
    }
    public class MPS_VisitasCancelaciones_Leer_DTO
    {
        public int? iCveCancelacion { get; set; }
        public int? iCveVisita { get; set; }
    }
    public class MPS_LeerListaCalendarizacionAnio_DTO
    {
        public int? iAnio { get; set; }
    }
    public class MPS_TipoRespuesta_Crear_DTO
    {
        public int? iCveCatTipoRespuesta { get; set; }
        public string cDescRespuesta { get; set; }
        public int? iValor { get; set; }
        public bool? bActiva { get; set; }
    }
    public class MPS_Calendarizacion_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class MPS_VisitaGuarderia_ActualizarEstatus_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveUsuario { get; set; }
        public int? iCveEstatusVisitaNuevo { get; set; }
    }
    public class MPS_LeerDetalleRespuestasAnio_DTO
    {
        public int? iAnio { get; set; }
        public int? iMes { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class MPS_LeerDetalleProgramacionesAnioMes_DTO
    {
        public int? iAnio { get; set; }
        public int? iMes { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class MPS_Cuestionario_Eliminar_DTO
    {
        public int? iCveCuestionario { get; set; }
    }
    public class MPS_ReporteCumplimientoPivoteado_Leer_DTO
    {
        public int? iAnio { get; set; }
        public int? iMes { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class MPS_EstatusCalendarizacion_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iAnio { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_LeerDetalleRespuestasAnio_36_DTO
    {
        public int? iAnio { get; set; }
        public int? iMes { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class MPS_RegistroVisitaGuarderia_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iAnio { get; set; }
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaProgramacion { get; set; }
    }
    public class MPS_TipoRespuesta_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class MPS_LeerDetalleProgramacionesAnio_DTO
    {
        public int? iAnio { get; set; }
        public int? iMes { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class MPS_EstatusCalendarizacion_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class MPS_Calendarizacion_Crear_DTO
    {
        public DateTime? dFechaCalendario { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_Cuestionario_Leer_Response_DTO
    {
        public int? iCveCuestionario { get; set; }
        public DateTime? dFechaInicia { get; set; }
        public DateTime? dFechaFin { get; set; }
        public bool? bActiva { get; set; }
    }
    public class MPS_VisitaHistorial_Leer_Response_DTO
    {
        public int? iCveHistorial { get; set; }
        public int? iCveVisita { get; set; }
        public int? iCveEstatusVisitaAnterior { get; set; }
        public int? iCveEstatusVisitaNuevo { get; set; }
        public DateTime? dFechaCambio { get; set; }
        public int? iCveUsuario { get; set; }
        public string cMotivo { get; set; }
        public string cTipoMovimiento { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public DateTime? dFechaCancelacion { get; set; }
        public int? iAnio { get; set; }
    }
    public class MPS_EstatusCalendarizacion_Crear_Response_DTO
    {
        public int? iTotalMamasAsistentes { get; set; }
    }
    public class MPS_LeerRespuestasReporteVisita_Response_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveCuestionario { get; set; }
        public int? iCveVisita { get; set; }
        public int? iCveRegistroPregunta { get; set; }
        public int? iRespuesta { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaultimaActualizacion { get; set; }
        public string cDescRespuesta { get; set; }
    }
    public class MPS_VisitasCancelaciones_Leer_Response_DTO
    {
        public int? iCveCancelacion { get; set; }
        public int? iCveVisita { get; set; }
        public DateTime? dFechaProgramacion { get; set; }
        public string cMotivo { get; set; }
        public DateTime? dFechaRegistro { get; set; }
    }
    public class MPS_LeerListaVisitaGuarderia_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public DateTime? dFechaProgramacion { get; set; }
        public int? iAnio { get; set; }
        public int? iCveVisita { get; set; }
        public int? iCveEstatusVisita { get; set; }
        public string cDescEstatusVisita { get; set; }
        public DateTime? dFechaRealizada { get; set; }
        public int? bUltimoRegistro { get; set; }
        public string cDescMotivoMovimiento { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class MPS_Respuestas_Leer_Response_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveCuestionario { get; set; }
        public int? iCveVisita { get; set; }
        public int? iCveRegistroPregunta { get; set; }
        public int? iRespuesta { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class MPS_Cuestionario_Crear_Response_DTO
    {
        public int? iAnio { get; set; }
    }
    public class MPS_VisitasReprogramaciones_Leer_Response_DTO
    {
        public int? iCveReprogramacion { get; set; }
        public int? iCveVisita { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public string cMotivo { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_Calendarizacion_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public DateTime? dFechaCalendario { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_LeerListaCalendarizacionAnio_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public DateTime? dFechaCalendario { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_LeerDetalleProgramacionesAnioMes_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCveVisita { get; set; }
        public string cEventos { get; set; }
    }
    public class MPS_TipoRespuesta_Crear_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class MPS_ReporteCumplimientoPivoteado_Leer_Response_DTO
    {
        public int? bEsNacional { get; set; }
        public int? iAnio { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public double? fEnero { get; set; }
        public double? fFebrero { get; set; }
        public double? fMarzo { get; set; }
        public double? fAbril { get; set; }
        public double? fMayo { get; set; }
        public double? fJunio { get; set; }
        public double? fJulio { get; set; }
        public double? fAgosto { get; set; }
        public double? fSeptiembre { get; set; }
        public double? fOctubre { get; set; }
        public double? fNoviembre { get; set; }
        public double? fDiciembre { get; set; }
        public double? fCumplimientoAnual { get; set; }
        public int? iProgEnero { get; set; }
        public int? iRealEnero { get; set; }
        public int? iProgFebrero { get; set; }
        public int? iRealFebrero { get; set; }
        public int? iProgMarzo { get; set; }
        public int? iRealMarzo { get; set; }
        public int? iProgAbril { get; set; }
        public int? iRealAbril { get; set; }
        public int? iProgMayo { get; set; }
        public int? iRealMayo { get; set; }
        public int? iProgJunio { get; set; }
        public int? iRealJunio { get; set; }
        public int? iProgJulio { get; set; }
        public int? iRealJulio { get; set; }
        public int? iProgAgosto { get; set; }
        public int? iRealAgosto { get; set; }
        public int? iProgSeptiembre { get; set; }
        public int? iRealSeptiembre { get; set; }
        public int? iProgOctubre { get; set; }
        public int? iRealOctubre { get; set; }
        public int? iProgNoviembre { get; set; }
        public int? iRealNoviembre { get; set; }
        public int? iProgDiciembre { get; set; }
        public int? iRealDiciembre { get; set; }
        public int? iTotalProg { get; set; }
        public int? iTotalReal { get; set; }
        public double? fAvanceAnual { get; set; }
    }
    public class MPS_TipoRespuesta_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveCatTipoRespuesta { get; set; }
        public string cDescRespuesta { get; set; }
        public int? iValor { get; set; }
        public bool? bActiva { get; set; }
    }
    public class MPS_RegistroVisitaGuarderia_Response_DTO
    {
        public double? fAvanceAnual { get; set; }
    }
    public class MPS_VisitaGuarderia_Leer_Response_DTO
    {
        public int? iCveVisita { get; set; }
        public int? iCveUnica { get; set; }
        public int? iAnio { get; set; }
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaProgramacion { get; set; }
        public DateTime? dFechaRealizada { get; set; }
        public bool? bReprogramada { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public double? fCalificacion { get; set; }
        public int? iCveEstatusVisita { get; set; }
        public int? iTotalPapasAsistentes { get; set; }
        public int? iTotalMamasAsistentes { get; set; }
    }
    public class MPS_LeerDetalleProgramacionesAnio_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCveVisita { get; set; }
        public string cEnero { get; set; }
        public string cFebrero { get; set; }
        public string cMarzo { get; set; }
        public string cAbril { get; set; }
        public string cMayo { get; set; }
        public string cJunio { get; set; }
        public string cJulio { get; set; }
        public string cAgosto { get; set; }
        public string cSeptiembre { get; set; }
        public string cOctubre { get; set; }
        public string cNoviembre { get; set; }
        public string cDiciembre { get; set; }
    }
    public class MPS_EstatusCalendarizacion_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iAnio { get; set; }
        public bool? bActivo { get; set; }
    }
    public class MPS_Calendarizacion_Crear_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
}

