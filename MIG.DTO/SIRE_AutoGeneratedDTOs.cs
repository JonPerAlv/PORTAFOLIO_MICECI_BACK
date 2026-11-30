using System;
namespace MIG.DTO
{
    public class SIRE_RegistroFirma_Actualizar_DTO
    {
        public int? iCveRegistroFirma { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirma { get; set; }
        public int? iCveRegistro { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveEstatusFirma { get; set; }
        public DateTime? dFechaFirma { get; set; }
        public int? iNumFirmaGuard { get; set; }
        public int? iCveTipoRegistroRiesgo { get; set; }
        public int? iCvePeriodo { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
    }
    public class SIRE_CorreosNotificacion_Eliminar_DTO
    {
        public int? iCveCorreosNotificacion { get; set; }
    }
    public class SIRE_RegistroFirmaEliminados_Crear_DTO
    {
        public int? iCveRegistroFirma { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirma { get; set; }
        public int? iCveRegistro { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveEstatusFirma { get; set; }
        public DateTime? dFechaFirma { get; set; }
        public int? iNumFirmaGuard { get; set; }
        public int? iCveTipoRegistroRiesgo { get; set; }
        public int? iCvePeriodo { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public DateTime? dFechaEliminacion { get; set; }
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_RegistroGeneral_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveEstatus { get; set; }
    }
    public class SIRE_RegistroEliminado_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class SIRE_RegistroFirmaEliminados_Leer_DTO
    {
        public int? iCveRegistroFirma { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class SIRE_RegistroFirma_Eliminar_DTO
    {
        public int? iCveRegistroFirma { get; set; }
    }
    public class SIRE_Observaciones_Eliminar_DTO
    {
        public int? iCveObservaciones { get; set; }
    }
    public class SIRE_CorreosNotificacion_Crear_DTO
    {
        public string cCveDelegacion { get; set; }
        public string cCorreo { get; set; }
        public bool? bActivo { get; set; }
    }
    public class SIRE_sp_GetEstadisticasByDelegacion_DTO
    {
        public string? cCveDelegacion { get; set; }
    }
    public class SIRE_RegistroFirma_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirma { get; set; }
        public int? iCveRegistro { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveEstatusFirma { get; set; }
        public DateTime? dFechaFirma { get; set; }
        public int? iNumFirmaGuard { get; set; }
        public int? iCveTipoRegistroRiesgo { get; set; }
        public int? iCvePeriodo { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public string cCurpDirectora { get; set; }
        public string cNombreTercerAcreditado { get; set; }
        public string cNombreDirectora { get; set; }
        public string cNumRegistroEspecialista { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cDescTipoRiesgo { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Leer_DTO
    {
        public int? iCveRegistroFirmaOOAD { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Eliminar_DTO
    {
        public int? iCveRegistroFirmaOOAD { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirmaOOAD { get; set; }
        public int? iNumFirmaOOADGuard { get; set; }
        public int? iNumFirmaOOAD { get; set; }
        public DateTime? dFechaFirmaOOAD { get; set; }
        public string cFirma { get; set; }
    }
    public class SIRE_RegistroFirma_Leer_DTO
    {
        public int? iCveRegistroFirma { get; set; }
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class SIRE_RegistroEliminado_Crear_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public double? fDistanciaReal { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public DateTime? dFechaEliminacion { get; set; }
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_RegistroEliminado_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class SIRE_RegistroGeneral_Eliminar_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class SIRE_Observaciones_Leer_DTO
    {
        public int? iCveObservaciones { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class SIRE_CorreosNotificacion_Leer_DTO
    {
        public int? iCveCorreosNotificacion { get; set; }
        public string cCveDelegacion { get; set; }
        public bool? bActivos { get; set; }
    }
    public class SIRE_sp_GetRegistrosCompletosByUnidad_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveEstatus { get; set; }
    }
    public class SIRE_RegistroGeneral_Actualizar_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveEstatus { get; set; }
    }
    public class SIRE_RegistroGeneral_Leer_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveEstatus { get; set; }
    }
    public class SIRE_Registro_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class SIRE_Registro_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public double? fDistanciaReal { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public string cAccionesMitigacion { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Actualizar_DTO
    {
        public int? iCveRegistroFirmaOOAD { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirmaOOAD { get; set; }
        public int? iNumFirmaOOADGuard { get; set; }
        public int? iNumFirmaOOAD { get; set; }
        public DateTime? dFechaFirmaOOAD { get; set; }
        public string cFirma { get; set; }
    }
    public class SIRE_Registro_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public double? fDistanciaReal { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public string cAccionesMitigacion { get; set; }
    }
    public class SIRE_sp_GetRegistroDetalle_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class SIRE_Observaciones_Actualizar_DTO
    {
        public int? iCveObservaciones { get; set; }
        public int? iCveUnica { get; set; }
        public string cObservacion { get; set; }
        public int? iCveTipoObservador { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class SIRE_RegistroFirmaEliminados_Eliminar_DTO
    {
        public int? iCveRegistroFirma { get; set; }
    }
    public class SIRE_Observaciones_Crear_DTO
    {
        public int? iCveObservaciones { get; set; }
        public int? iCveUnica { get; set; }
        public string cObservacion { get; set; }
        public int? iCveTipoObservador { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public bool? iCveEstatus { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class SIRE_Registro_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveEstatus { get; set; }
    }
    public class SIRE_CorreosNotificacion_Actualizar_DTO
    {
        public int? iCveCorreosNotificacion { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCorreo { get; set; }
        public bool? bActivo { get; set; }
    }
    public class SIRE_RegistroFirmaEliminados_Leer_Response_DTO
    {
        public int? iCveRegistroFirma { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirma { get; set; }
        public int? iCveRegistro { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveEstatusFirma { get; set; }
        public DateTime? dFechaFirma { get; set; }
        public int? iNumFirmaGuard { get; set; }
        public int? iCveTipoRegistroRiesgo { get; set; }
        public int? iCvePeriodo { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public DateTime? dFechaEliminacion { get; set; }
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_RegistroFirma_Eliminar_Response_DTO
    {
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_Observaciones_Eliminar_Response_DTO
    {
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Leer_Response_DTO
    {
        public int? iCveRegistroFirmaOOAD { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirmaOOAD { get; set; }
        public int? iNumFirmaOOADGuard { get; set; }
        public int? iNumFirmaOOAD { get; set; }
        public DateTime? dFechaFirmaOOAD { get; set; }
        public string cFirma { get; set; }
    }
    public class SIRE_sp_GetEstadisticasByDelegacion_Response_DTO
    {
        public string cCveDelegacion { get; set; }
        public string cDescDelegacion { get; set; }
        public int? iTotalRegistros { get; set; }
        public int? iRegistrosActivos { get; set; }
        public int? iRegistrosCompletados { get; set; }
        public int? iRegistrosCancelados { get; set; }
        public int? iFirmasPendientes { get; set; }
        public int? iRiesgosAltos { get; set; }
        public double? fDistanciaPromedio { get; set; }
    }
    public class SIRE_RegistroFirma_Crear_Response_DTO
    {
        public double? fDistanciaPromedio { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Eliminar_Response_DTO
    {
        public string cFirma { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Crear_Response_DTO
    {
        public string cFirma { get; set; }
    }
    public class SIRE_RegistroFirma_Leer_Response_DTO
    {
        public int? iCveRegistroFirma { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCvePersonaFirma { get; set; }
        public int? iCveRegistro { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveEstatusFirma { get; set; }
        public DateTime? dFechaFirma { get; set; }
        public int? iNumFirmaGuard { get; set; }
        public int? iCveTipoRegistroRiesgo { get; set; }
        public int? iCvePeriodo { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cCurpDirectora { get; set; }
        public string cNombreTercerAcreditado { get; set; }
        public string cNombreDirectora { get; set; }
        public string cNumRegistroEspecialista { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cAccionesMitigacion { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cDescTipoRiesgo { get; set; }
    }
    public class SIRE_RegistroEliminado_Crear_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class SIRE_RegistroEliminado_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public double? fDistanciaReal { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public DateTime? dFechaEliminacion { get; set; }
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_RegistroGeneral_Eliminar_Response_DTO
    {
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_Observaciones_Leer_Response_DTO
    {
        public int? iCveObservaciones { get; set; }
        public int? iCveUnica { get; set; }
        public string cObservacion { get; set; }
        public int? iCveTipoObservador { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public bool? iCveEstatus { get; set; }
        public int? iCveRegistro { get; set; }
    }
    public class SIRE_CorreosNotificacion_Leer_Response_DTO
    {
        public int? iCveCorreosNotificacion { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCorreo { get; set; }
        public bool? bActivo { get; set; }
    }
    public class SIRE_sp_GetRegistrosCompletosByUnidad_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cDescTipoRiesgo { get; set; }
        public string cDescLocal { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public int? iCveEstatus { get; set; }
        public string cDescEstatus { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iNumFirmas { get; set; }
        public int? iFirmasCompletadas { get; set; }
        public string cAccionesMitigacion { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
    }
    public class SIRE_RegistroGeneral_Actualizar_Response_DTO
    {
        public int? iFirmasCompletadas { get; set; }
    }
    public class SIRE_RegistroGeneral_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveEstatus { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class SIRE_Registro_Eliminar_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class SIRE_Registro_Actualizar_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class SIRE_CorreosNotificacion_Crear_Response_DTO
    {
        public string SolicitadoPor { get; set; }
    }
    public class SIRE_RegistroFirmaOOAD_Actualizar_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class SIRE_Registro_Crear_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class SIRE_Observaciones_Crear_Response_DTO
    {
        public string cDescDelegacion { get; set; }
    }
    public class SIRE_sp_GetRegistroDetalle_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cDescTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public string cDescEstatus { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public double? fDistanciaReal { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDescDelegacion { get; set; }
    }
    public class SIRE_Observaciones_Actualizar_Response_DTO
    {
        public string cDescDelegacion { get; set; }
    }
    public class SIRE_RegistroFirmaEliminados_Eliminar_Response_DTO
    {
        public string cDescDelegacion { get; set; }
    }
    public class SIRE_Registro_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveCatTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public int? iCveEstatus { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public double? fDistanciaReal { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public string cAccionesMitigacion { get; set; }
    }
    public class SIRE_CorreosNotificacion_Actualizar_Response_DTO
    {
        public bool? bRiesgoAlto { get; set; }
    }

    public class SIRE_sp_GetRiesgosSupervision_DTO
    {
        public string cCveDelegacion { get; set; }
    }

    public class SIRE_sp_GetRiesgosSupervision_Response_DTO
    {
        public int iCveRegistro { get; set; }
        public int iCveUnica { get; set; }
        public int iCveCatTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public string cAccionesMitigacion { get; set; }
        public int iCveEstatus { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public DateTime? dFechaUltimaFirma { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cDelegacion { get; set; }
    }

    public class SIRE_sp_GetRiesgosCercanos_DTO
    {
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public int fDistanciaMetros { get; set; }
    }

    public class SIRE_sp_GetRiesgosCercanos_Response_DTO
    {
        public int iCveRegistro { get; set; }
        public int iCveUnica { get; set; }
        public int iCveCatTipoRiesgo { get; set; }
        public string cLatitud { get; set; }
        public string cLongitud { get; set; }
        public string cDescLocal { get; set; }
        public string cAccionesMitigacion { get; set; }
        public int iCveEstatus { get; set; }
        public double? fDistanciaGuarderia { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public DateTime? dFechaUltimaFirma { get; set; }
        public bool? bRiesgoAlto { get; set; }
        public double? fDistanciaReal { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cDelegacion { get; set; }
    }

    public class SIRE_Dashboard_Response_DTO
    {
        public int iCveUnica { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cCveDelegacion { get; set; }
        public string cNombreDelegacion { get; set; }
        public int Semestre1_Firmado { get; set; }
        public int Semestre2_Firmado { get; set; }
    }
}

