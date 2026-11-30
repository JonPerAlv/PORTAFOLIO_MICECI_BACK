using System;
namespace MIG.DTO
{
    public class RAU_FiltroCve_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    
    public class RAU_RegistroEvento_ReporteSospMaltratoSitAnatLes_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveSitioAnatomico { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_EditarEvento_Notificacion_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveLugarEvento { get; set; }
        public int? iCveActividad { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public string? cMotivo5Dias { get; set; }
        public string? cRelatoCircuntanciado { get; set; }
        public string? cHoraIdentificacion { get; set; }
        public int? iCveSala { get; set; }
        public int? iCveClasificacion { get; set; }
        public int? iCveEstatus { get; set; }
        public string? cObservacionAdicional { get; set; }
    }
    public class RAU_RegistroEvento_Notificacion_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveSala { get; set; }
        public int? iCveClasificacion { get; set; }
        public int? iCveLugarEvento { get; set; }
        public int? iCveActividad { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public string? cMotivo5Dias { get; set; }
        public string? cRelatoCircuntanciado { get; set; }
        public string? cHoraIdentificacion { get; set; }
        public string? cObservacionAdicional { get; set; }
    }
    public class RAU_sp_GetEventosByUnidad_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveEstatus { get; set; }
    }
    public class RAU_sp_GetAllSignosSintomas_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_RegistroEvento_ReporteCierre_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iTotalValoracionesGeneradas { get; set; }
        public bool? bBajaGuarderia { get; set; }
        public DateTime? dFechaBaja { get; set; }
        public bool? bReincorporacionGuarderia { get; set; }
        public string? cMotivoNoReincorporacion { get; set; }
        public DateTime? dFechaReincorporacionGuarderia { get; set; }
        public DateTime? dFechaCierre { get; set; }
        public bool? bConfirmacionMaltrato { get; set; }
        public int? iCveDiagnosticoUnificado { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAtnMedicaComplicacion_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAtnMedicaIndicaciones_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_sp_GetAllSitiosAnatomicos_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_sp_GetAllSecciones_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_sp_GetAllProfesionalesSaludIndico_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_EliminarEvento_ReporteSospMaltratoTipoLesion_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAtnMedicaProfSalud_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveProfesionalSalud { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleEspecialistaOtro { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccSitAnatLes_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveSitioAnatomico { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_EliminarEvento_Cierre_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_EliminarEvento_ReporteCierreComplicacion_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAccConsecuencia_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_sp_GetAllTiposLesion_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_RegistroEvento_Firma_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_EliminarEvento_ReporteSignosSintomas_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_sp_GetAllTiposObservador_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_EliminarDatosClasificacion_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_EliminarEventosClasificacion_DTO
    {
        public int? iCveClasificacion { get; set; }
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_ReporteActualizado_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_VerificarAlarmas_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveProfesionalSaludIndico { get; set; }
        public string? cDetalle { get; set; }
        public DateTime? dFechaHospitalIngreso { get; set; }
        public DateTime? dFechaHospitalEgreso { get; set; }
        public int? iSuspensionDias { get; set; }
        public DateTime? dFechaSuspensionInicio { get; set; }
    }
    public class RAU_sp_GetAllAgentes_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSeguimientos_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public DateTime? dFechaSeguimiento { get; set; }
        public int? iCveProfesionalSalud { get; set; }
        public string? cDetalleEspecialistaOtro { get; set; }
        public string? cDiagnostico { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAtnMedicaSecSalud_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_EliminarEvento_Detalles_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccAgente_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveAgente { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAccSitAnatLes_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSospMaltratoAgresor_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveAgresor { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_sp_GetAllCampos_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_sp_GetEstadisticasEventos_DTO
    {
    }
    public class RAU_RegistroEvento_ReporteCierreComplicacion_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveComplicacion { get; set; }
        public string? cDetalleOtro { get; set; }
        public string? cDictamenCausaFallecimiento { get; set; }
        public string? cDictamenDenuncia { get; set; }
        public string? cFolioMO { get; set; }
        public string? cDenunciaDependencia { get; set; }
        public string? cDenunciaPersona { get; set; }
        public DateTime? dFechaDefuncion { get; set; }
        public DateTime? dFechaDenuncia { get; set; }
    }
    public class RAU_sp_GetAllLugaresEvento_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccConsecuencia_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveConsecuencia { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSignosSintomas_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveSignosSintomas { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_sp_GetAllComplicaciones_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_sp_GetEventosByDelegacion_DTO
    {
        public string? cCveDelegacion { get; set; }
    }
    public class RAU_RegistroEvento_Observaciones_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveSeccion { get; set; }
        public int? iCveCampo { get; set; }
        public int? iCveTipoObservador { get; set; }
        public string? cObservacion { get; set; }
        public DateTime? dFechaObservacion { get; set; }
        public int? iCveObservacion { get; set; }
        public int? iCveEstatusObservacion { get; set; }
    }
    public class RAU_sp_GetAllSectoresSalud_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAccComoOcurrio_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_LeerAlarmaOOAD_DTO
    {
        public string? cCveDelegacion { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAtnMedica_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public string? cCuidadosAcciones { get; set; }
        public DateTime? dFechaAtencionUrgencias { get; set; }
        public string? cHoraAtencionUrgencias { get; set; }
        public bool? bRevisionEspecialista { get; set; }
        public string? cRevisionEspecialistaDetalle { get; set; }
        public string? cDiagnosticoUrgencias { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAtnMedicaSeguimientos_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_sp_GetAllFormasOcurrio_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_sp_GetAllActividades_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveTipoLesion { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_EliminarEvento_ReporteSeguimientoUNO_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_sp_GetAllConsecuencias_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSospMaltrato_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public string? cSospMaltratoDescripcionClinica { get; set; }
    }
    public class RAU_sp_GetAllEstatus_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAccAgente_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_sp_GetAllClasificaciones_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_EliminarEvento_ReporteSospMaltratoAgresor_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccComoOcurrio_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveFormaOcurrio { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
    }
    public class RAU_sp_GetAllProfesionalesSalud_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_AlarmasOOAD_Verificacion_DTO
    {
        public string? cCveDelegacion { get; set; }
    }
    public class RAU_sp_GetNotificacionDetalle_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAtnMedica_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAtnMedicaSecSalud_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveSectorSalud { get; set; }
        public int? iPrioridad { get; set; }
        public string? cDetalleOtro { get; set; }
        public int? iCveNivelAtencion { get; set; }
        public string? cDetalleNivelAtencion { get; set; }
    }
    public class RAU_sp_GetAllAgresores_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_EliminarEvento_ReporteSospMaltratoSitAnatLes_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveRAUNotificacion { get; set; }
    }
    public class RAU_AlarmasGuard_Verificacion_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class RAU_AlarmasGuard_Verificacion_Response_DTO
    {
        public int iCveUnica { get; set; }
        public int iAlarmaActivos { get; set; }
        public int iAlarmaObservacionesOOAD { get; set; }
        public int iAlarmaPrioridad { get; set; }
    }
    public class RAU_EliminarEvento_ReporteAtnMedicaProfSalud_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_sp_GetAllNivelesAtencion_DTO
    {
        public bool? bActivosOnly { get; set; }
    }
    public class RAU_RegistroEvento_Notificacion_Response_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iCveSala { get; set; }
        public int? iCveClasificacion { get; set; }
        public int? iCveLugarEvento { get; set; }
        public int? iCveActividad { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iConsecutivoNino { get; set; }
        public int? iConsecutivoGuarderia { get; set; }
        public int? iConsecutivoGuarderiaXAnio { get; set; }
        public int? iAnio { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public string? cMotivo5Dias { get; set; }
        public string? cRelatoCircuntanciado { get; set; }
        public string? cHoraIdentificacion { get; set; }
        public DateTime? dFechaCancelacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string? cFirma { get; set; }
        public string? cObservacionAdicional { get; set; }
    }
    public class RAU_sp_GetEventosByUnidad_Response_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveUnica { get; set; }
        public string? cCURP { get; set; }
        public string? cNombreCompleto { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public string? cDescClasificacion { get; set; }
        public int? iCveEstatus { get; set; }
        public string? cDescEstatus { get; set; }
        public int? iConsecutivoGuarderia { get; set; }
        public int? iAnio { get; set; }
        public int? bRequiereAtencion { get; set; }
        public int? iDiasTranscurridos { get; set; }
    }
    public class RAU_sp_GetAllSignosSintomas_Response_DTO
    {
        public int? iCveSignosSintomas { get; set; }
        public int? iOrden { get; set; }
        public int? iNumCatalogo { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteCierre_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllProfesionalesSaludIndico_Response_DTO
    {
        public int? iCveProfesionalSaludIndico { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllSecciones_Response_DTO
    {
        public int? iCveSeccion { get; set; }
        public string? cDescSeccion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllTiposObservador_Response_DTO
    {
        public int? iCveTipoObservador { get; set; }
        public string? cDescCatTipoObservador { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccAgente_Response_DTO
    {
        public int? iCalificacion { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAtnMedicaProfSalud_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccSitAnatLes_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllTiposLesion_Response_DTO
    {
        public int? iCveTipoLesion { get; set; }
        public int? iOrden { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAtnMedicaIndicaciones_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllAgentes_Response_DTO
    {
        public int? iCveAgente { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
        public int? iCalificacion { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSeguimientos_Response_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSignosSintomas_Response_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSospMaltratoAgresor_Response_DTO
    {
        public int? iCalificacion { get; set; }
    }
    public class RAU_sp_GetAllCampos_Response_DTO
    {
        public int? iCveCampo { get; set; }
        public int? iCveSeccion { get; set; }
        public string? cDescCampo { get; set; }
        public string? cControl { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllSitiosAnatomicos_Response_DTO
    {
        public int? iCveSitioAnatomico { get; set; }
        public int? iOrden { get; set; }
        public int? iCalificacion { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetEstadisticasEventos_Response_DTO
    {
        public int? iTotalEventos { get; set; }
        public int? iEventosMesActual { get; set; }
        public int? iEventosAnioActual { get; set; }
        public int? iEventosPorClasificacion { get; set; }
        public int? iEventosPorLugar { get; set; }
        public int? iEventosPorActividad { get; set; }
        public int? fPromedioDiasAtencion { get; set; }
        public int? iTotalPersonasAfectadas { get; set; }
    }
    public class RAU_RegistroEvento_ReporteCierreComplicacion_Response_DTO
    {
        public int? iTotalPersonasAfectadas { get; set; }
    }
    public class RAU_sp_GetAllLugaresEvento_Response_DTO
    {
        public int? iCveLugarEvento { get; set; }
        public int? iOrden { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccConsecuencia_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllComplicaciones_Response_DTO
    {
        public int? iCveComplicacion { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetEventosByDelegacion_Response_DTO
    {
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public int? iTotalEventos { get; set; }
        public int? iEventosActivos { get; set; }
        public int? iEventosCerrados { get; set; }
        public int? iEventosCancelados { get; set; }
        public int? iEventosPrioridadAlta { get; set; }
        public int? iEventosConAtencionMedica { get; set; }
        public int? iEventosConDefuncion { get; set; }
    }
    public class RAU_RegistroEvento_Observaciones_Response_DTO
    {
        public int? iEventosConDefuncion { get; set; }
        public int? iCveObservacion { get; set; }
    }
    public class RAU_sp_GetAllSectoresSalud_Response_DTO
    {
        public int? iCveSectorSalud { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAtnMedica_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllFormasOcurrio_Response_DTO
    {
        public int? iCveFormaOcurrio { get; set; }
        public int? iOrden { get; set; }
        public string? cDescripcion { get; set; }
        public int? iCalificacion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllActividades_Response_DTO
    {
        public int? iCveActividad { get; set; }
        public int? iOrden { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSospMaltratoTipoLesion_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllConsecuencias_Response_DTO
    {
        public int? iCveConsecuencia { get; set; }
        public int? iOrden { get; set; }
        public string? cDescripcion { get; set; }
        public int? iCalificacion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteSospMaltrato_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllEstatus_Response_DTO
    {
        public int? iCveEstatus { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllClasificaciones_Response_DTO
    {
        public int? iCveClasificacion { get; set; }
        public string? cDescripcion { get; set; }
        public string? cPregunta { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_RegistroEvento_ReporteAccComoOcurrio_Response_DTO
    {
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllProfesionalesSalud_Response_DTO
    {
        public int? iCveProfesionalSalud { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetNotificacionDetalle_Response_DTO
    {
        public int? iCveRAUNotificacion { get; set; }
        public int? iCveUnica { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDescDelegacion { get; set; }
        public string? cLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cCURP { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cDescSala { get; set; }
        public string? cDescClasificacion { get; set; }
        public string? cDescLugarEvento { get; set; }
        public string? cDescActividad { get; set; }
        public int? iCveEstatus { get; set; }
        public string? cDescEstatus { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dfechaDeNacimiento { get; set; }

        
        public string? cHoraIdentificacion { get; set; }
        public string? cRelatoCircuntanciado { get; set; }
        public string? cObservacionAdicional { get; set; }
        public int? iDiasTranscurridos { get; set; }

        public int? iCveSala { get; set; }
        public int? iCveLugarEvento { get; set; }
        public int? iCveActividad { get; set; }
        public int? iCveClasificacion { get; set; }
        public string? cFirma { get; set; }
        public string? cMotivo5Dias { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public int? iConsecutivoNino { get; set; }
        public int? iConsecutivoGuarderia { get; set; }
        public int? iConsecutivoGuarderiaXAnio { get; set; }
        public int? iAnio { get; set; }

        


    }
    public class RAU_RegistroEvento_ReporteAtnMedicaSecSalud_Response_DTO
    {
        public int? iDiasTranscurridos { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class RAU_sp_GetAllAgresores_Response_DTO
    {
        public int? iCveAgresor { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }
    public class RAU_sp_GetAllNivelesAtencion_Response_DTO
    {
        public int? iCveNivelAtencion { get; set; }
        public string? cDescripcion { get; set; }
        public bool? bActivo { get; set; }
    }

    public class RAU_ActualizarEstatus_Notificacion_DTO
    {
        public int iCveRAUNotificacion { get; set; }
        public int iCveEstatus { get; set; }
    }

    public class RAU_sp_GetAllDiagnosticoUnificado_DTO
    {
        public bool? bActivosOnly { get; set; }
    }

    public class RAU_sp_GetAllDiagnosticoUnificado_Response_DTO
    {
        public int iCveDiagnosticoUnificado { get; set; }
        public string cDescripcion { get; set; } = null!;
        public bool bActivo { get; set; }
    }
}

