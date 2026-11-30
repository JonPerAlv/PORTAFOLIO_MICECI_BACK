using System;
namespace MIG.DTO
{
    public class CVMS_Respuestas_Eliminar_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Leer_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Actualizar_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Eliminar_DTO
    {
        public int? iCveRegistro { get; set; }
    }
    public class CVMS_GuarderiasAsignadas_Leer_DTO
    {
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
    }
    public class CVMS_SemestreActual_Leer_DTO
    {
    }
    public class CVMS_QuitarGuarderiaAsignada_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
    }
    public class CVMS_Respuestas_Actualizar_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveRegistroPregunta { get; set; }
        public int? iRespuesta { get; set; }
    }
    public class CVMS_CalificacionU_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iAnio { get; set; }
        public int? p_iSemestre { get; set; }
        public double? fCalificacion { get; set; }
        public int? iCveUsuario { get; set; }
        public int? p_iCveVersion { get; set; }
    }
    public class CVMS_Respuestas_Leer_DTO
    {
        public int? iCveRegistroRespuesta { get; set; }
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveVersion { get; set; }
    }
    public class CVMS_Notificacion_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public double? fCalificacion { get; set; }
        public string cPersonaFisicaRazonSocial { get; set; }
        public bool? bInstalacionGAS { get; set; }
        public bool? bPlantaAlta { get; set; }
        public DateTime? dFechaAplicacion { get; set; }
        public string cFirma { get; set; }
        public DateTime? dFechaInicioPIPC { get; set; }
        public DateTime? dFechaFinPIPC { get; set; }
        public DateTime? dFechaInicioDictamenElectrico { get; set; }
        public DateTime? dFechaFinDictamenElectrico { get; set; }
        public DateTime? dFechaInicioDictamenEstructural { get; set; }
        public DateTime? dFechaFinDiactamenEstructural { get; set; }
        public DateTime? dFechaInicioDictamenGASLP { get; set; }
        public DateTime? dFechaFinDiactamenGASLP { get; set; }
    }
    public class CVMS_Respuestas_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveRegistroPregunta { get; set; }
        public int? iRespuesta { get; set; }
        public DateTime? dFechaRegistro { get; set; }
    }
    public class CVMS_Notificacion_Eliminar_DTO
    {
        public int? iCveNotificacion { get; set; }
    }
    public class CVMS_CambiarEstatus_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCveEstatus { get; set; }
        public int? p_iAnio { get; set; }
        public int? p_iSemestre { get; set; }
    }
    public class CVMS_Notificacion_Leer_DTO
    {
        public int? iCveNotificacion { get; set; }
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveVersion { get; set; }
    }
    public class CVMS_Notificacion_Leer_Response_DTO
    {
        public int? iCveNotificacion { get; set; }
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveUsuarioRegistro { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public double? fCalificacion { get; set; }
        public string cPersonaFisicaRazonSocial { get; set; }
        public bool? bInstalacionGAS { get; set; }
        public bool? bPlantaAlta { get; set; }
        public DateTime? dFechaAplicacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cFirma { get; set; }
        public DateTime? dFechaInicioPIPC { get; set; }
        public DateTime? dFechaFinPIPC { get; set; }
        public DateTime? dFechaInicioDictamenElectrico { get; set; }
        public DateTime? dFechaFinDictamenElectrico { get; set; }
        public DateTime? dFechaInicioDictamenEstructural { get; set; }
        public DateTime? dFechaFinDiactamenEstructural { get; set; }
        public DateTime? dFechaInicioDictamenGASLP { get; set; }
        public DateTime? dFechaFinDiactamenGASLP { get; set; }
    }
    public class CVMS_Notificacion_Guardar_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
        public int? p_iCveUsuario { get; set; }
        public string p_cPersonaFisicaRazonSocial { get; set; }
        public bool? p_bInstalacionGAS { get; set; }
        public bool? p_bPlantaAlta { get; set; }
        public DateTime? p_dFechaAplicacion { get; set; }
        public DateTime? p_dFechaInicioPIPC { get; set; }
        public DateTime? p_dFechaFinPIPC { get; set; }
        public DateTime? p_dFechaInicioDictamenElectrico { get; set; }
        public DateTime? p_dFechaInicioDictamenEstructural { get; set; }
        public DateTime? p_dFechaInicioDictamenGASLP { get; set; }
        public int? p_iCveEstatusCVMS { get; set; }
        public int? p_iCveVersion { get; set; }
    }
    public class CVMS_TipoRespuesta_Actualizar_DTO
    {
        public int? iCveCatTipoRespuesta { get; set; }
        public string cDescRespuesta { get; set; }
        public int? iValor { get; set; }
        public bool? bActiva { get; set; }
    }
    public class CVMS_GuarderiasPorAsignar_Leer_DTO
    {
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
    }
    public class CVMS_Respuestas_Guardar_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
        public int? p_iCveRegistroPregunta { get; set; }
        public int? p_iRespuesta { get; set; }
        public int? p_iCveVersion { get; set; }
    }
    public class CVMS_PreguntasActivasCount_DTO
    {
        public int? p_iCveSeccion { get; set; }
        public int? p_iAnio { get; set; }
        public int? p_iSemestre { get; set; }
    }
    public class CVMS_GuarderiasRegistro_Leer_DTO
    {
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
    }
    public class CVMS_PreguntaDiagnosticoR_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iAnio { get; set; }
        public int? p_iSemestre { get; set; }
    }
    public class CVMS_AsignacionActivas_DTO
    {
        public int? p_iCveUsuario { get; set; }
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Crear_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaRegistro { get; set; }
    }
    public class CVMS_Notificacion_Actualizar_DTO
    {
        public int? iCveNotificacion { get; set; }
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveEstatus { get; set; }
        public int? iCveUsuarioUltimaActualizacion { get; set; }
        public double? fCalificacion { get; set; }
        public string cPersonaFisicaRazonSocial { get; set; }
        public bool? bInstalacionGAS { get; set; }
        public bool? bPlantaAlta { get; set; }
        public DateTime? dFechaAplicacion { get; set; }
        public string cFirma { get; set; }
        public DateTime? dFechaInicioPIPC { get; set; }
        public DateTime? dFechaFinPIPC { get; set; }
        public DateTime? dFechaInicioDictamenElectrico { get; set; }
        public DateTime? dFechaFinDictamenElectrico { get; set; }
        public DateTime? dFechaInicioDictamenEstructural { get; set; }
        public DateTime? dFechaFinDiactamenEstructural { get; set; }
        public DateTime? dFechaInicioDictamenGASLP { get; set; }
        public DateTime? dFechaFinDiactamenGASLP { get; set; }
    }
    public class CVMS_TipoRespuesta_Crear_DTO
    {
        public int? iCveCatTipoRespuesta { get; set; }
        public string cDescRespuesta { get; set; }
        public int? iValor { get; set; }
        public bool? bActiva { get; set; }
    }
    public class CVMS_ReporteRegistrosIncumplimientos_DTO
    {
        public string p_isemestre { get; set; }
        public string p_ianio { get; set; }
    }
    public class CVMS_TipoRespuesta_Eliminar_DTO
    {
        public int? iCveCatTipoRespuesta { get; set; }
    }
    public class CVMS_AsignarGuarderia_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
        public int? p_iCveUsuario { get; set; }
    }
    public class CVMS_ReporteIncumplimientos_DTO
    {
        public string p_isemestre { get; set; }
        public string p_ianio { get; set; }
    }
    public class CVMS_Registro_Reporte_DTO
    {
        public string p_isemestre { get; set; }
        public string p_ianio { get; set; }
    }
    public class CVMS_Notificacion_LeerPorPeriodo_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Leer_Response_DTO
    {
        public int? iCveRegistro { get; set; }
        public int? iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int? iCveUsuario { get; set; }
        public DateTime? dFechaRegistro { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Actualizar_Response_DTO
    {
        public DateTime? dFechaRegistro { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Eliminar_Response_DTO
    {
        public DateTime? dFechaRegistro { get; set; }
    }
    public class CVMS_SemestreActual_Leer_Response_DTO
    {
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
    }
    public class CVMS_Notificacion_Eliminar_Response_DTO
    {
        public int? iAnio { get; set; }
    }
    public class CVMS_AsignacionGuarderias_Crear_Response_DTO
    {
        public int? iAnio { get; set; }
    }
    public class CVMS_Guarderias_Leer_DTO
    {
        public int? p_iSemestre { get; set; }
        public int? p_iAnio { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
    }
    public class CVMS_Guarderias_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCveEstatusUnidad { get; set; }
        public bool bEsquemaActivo { get; set; }
        public bool bAsignada { get; set; }
        public int? iCveEstatusCVMS { get; set; }
        public double? fCalificacion { get; set; }
    }
    public class CVMS_Registro_Reporte_Response_DTO
    {
        public int? iCveNotificacion { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public double? fCalificacion { get; set; }
        public DateTime? dFechaAplicacion { get; set; }
        public string cEstatus { get; set; }
    }
    public class CVMS_Respuestas_Leer_Response_DTO
    {
        public int iCveRegistroRespuesta { get; set; }
        public int iCveUnica { get; set; }
        public int? iSemestre { get; set; }
        public int? iAnio { get; set; }
        public int iCveRegistroPregunta { get; set; }
        public int? iRespuesta { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public DateTime? dFechaultimaActualizacion { get; set; }
    }
    public class CVMS_OOADInicio_Estadisticas_DTO
    {
        public string p_cCveDelegacion { get; set; }
    }
    public class CVMS_OOADInicio_Estadisticas_Response_DTO
    {
        public int iSemestre { get; set; }
        public int iAnio { get; set; }
        public string cCveDelegacion { get; set; }
        public int TotalAsignadas { get; set; }
        public int TotalFinalizadas { get; set; }
        public int TotalPendientes { get; set; }
    }
}

