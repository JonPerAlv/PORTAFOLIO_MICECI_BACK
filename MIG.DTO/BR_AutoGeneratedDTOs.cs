using System;
namespace MIG.DTO
{
    public class BR_Observacion_ConsultarPorBrote_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCveBroteGuarderia { get; set; }
    }
    public class BR_Censo_ConsultarGeneral_DTO
    {
        public int? p_iCveUnica { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
        public int? p_iEstatus { get; set; }
        public string p_cCURP { get; set; }
    }
    public class BR_Registro_ActualizarEstatus_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveEstatus { get; set; }
        public DateTime? p_dFechaInicioBrote { get; set; }
        public DateTime? p_dFechaUltimoCaso { get; set; }
        public DateTime? p_dFechaCierreBrote { get; set; }
        public bool? p_bCasoAislado { get; set; }
        public bool? p_bAislamientoSalas { get; set; }
        public bool? p_bCierreTempSalas { get; set; }
        public DateTime? p_dFechaNotificacionUMF { get; set; }
        public DateTime? p_dFechaNotificacionDG { get; set; }
        public string p_cObservacionesAdicionales { get; set; }
        public int? p_iCvePatologia { get; set; }
        public string p_cOtraPatologia { get; set; }
        public int? p_iCveFuenteContagio { get; set; }
        public string p_cOtraFuenteContagio { get; set; }
        public int? p_iCveMedioNotificacionRVE { get; set; }
        public string p_cOtroMedioNotificacionRVE { get; set; }
        public int? p_iCveMedioNotificacionDG { get; set; }
        public string p_cOtroMedioNotificacionDG { get; set; }
        public bool? p_bForzarNulos { get; set; }
        public bool? p_bVisitaRVE { get; set; }
        public DateTime? p_dFechaVisitaRVE { get; set; }
        public DateTime? p_dFechaInicioSintomasPrimerCaso { get; set; }
        public bool? p_bCierreGuarderia { get; set; }
        public DateTime? p_dCierreGuarderiaInicio { get; set; }
        public DateTime? p_dCierreGuarderiaTermino { get; set; }
    }
    public class BR_Medida_ActualizarSala_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveSala { get; set; }
        public DateTime? p_dAislamientoInicio { get; set; }
        public DateTime? p_dAislamientoTermino { get; set; }
        public DateTime? p_dCierreInicio { get; set; }
        public DateTime? p_dCierreTermino { get; set; }
        public bool? p_bExaustivo { get; set; }
        public bool? p_bAislamiento { get; set; }
        public bool? p_bCierreTemporal { get; set; }
    }
    public class BR_Medida_ConsultarPorSala_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_Registro_ContarPrioridad_DTO
    {
        public int? p_iCveUnica { get; set; }
    }
    public class BR_Registro_ConsultarPorId_DTO
    {
        public int? p_iCveGeneral { get; set; }
    }
    public class BR_Medida_ActualizarGeneral_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveMedida { get; set; }
        public bool? p_bValor { get; set; }
    }
    public class BR_Observacion_ConsultarActivas_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveObservador { get; set; }
    }
    public class BR_CorregisEstatusObservaciones_DTO
    {
        public int? p_iCveCatEstatus { get; set; }
    }
    public class BR_Registro_ReporteRespuestas_DTO
    {
    }
    public class BR_Observacion_Consultar_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveCampo { get; set; }
        public int? p_iCveRol { get; set; }
    }
    public class BR_Registro_ReporteGuarderia_DTO
    {
        public int? p_iCveUnica { get; set; }
    }
    public class BR_Observacion_Insertar_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveCampo { get; set; }
        public string p_cObservacion { get; set; }
        public int? p_iCveTipoObservador { get; set; }
        public DateTime? p_dFechaObservacion { get; set; }
    }
    public class BR_Medida_ConsultarGenerales_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_Censo_ValidarMedidas_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_ReadEventosPrioridadMensajes_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCFolio { get; set; }
    }
    public class BR_Censo_ConsultarConfirmados_DTO
    {
        public int? p_iCveUnica { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
        public int? p_iEstatus { get; set; }
        public string p_cCURP { get; set; }
    }
    public class BR_Instruccion_Consultar_DTO
    {
        public int? p_iCveMedidasAccion { get; set; }
    }
    public class BR_RepoteRegistros_DTO
    {
    }
    public class BR_Factor_Consultar_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_RepoteRegistrosGuard_DTO
    {
        public int? p_iCveUnica { get; set; }
    }
    public class BR_Observacion_Desactivar_DTO
    {
        public int? p_iCveObservacion { get; set; }
    }
    public class BR_Censo_Reporte_DTO
    {
    }
    public class BR_Registro_ConsultarPrioridad_DTO
    {
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
    }
    public class BR_Censo_ConsultarListaPersonas_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCveBroteGuarderia { get; set; }
        public int? p_iCveTipoPersona { get; set; }
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_ReadNotificacionDetalle_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCveBroteGuard { get; set; }
    }
    public class BR_Registro_ConsultarPrioridadDetalle_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCFolio { get; set; }
    }
    public class BR_RepoteCenso_DTO
    {
    }
    public class BR_CensoGuarderia_Reporte_DTO
    {
        public int? p_iCveUnica { get; set; }
    }
    public class BR_Censo_ConsultarRangoFechas_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_ReadEventosPrioridad_DTO
    {
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
    }
    public class BR_Censo_EliminarPersona_DTO
    {
        public int? p_iCveCenso { get; set; }
        public int? p_iCveRegistroPersona { get; set; }
    }
    public class BR_Registro_ConsultarLista_DTO
    {
        public int? p_iCveUnica { get; set; }
        public string? p_cCveDelegacion { get; set; }
        public string? p_cCveLocalidad { get; set; }
        public string? p_cCveEsquema { get; set; }
        public string? p_cCveNumeroUnidad { get; set; }
        public string? p_cNombreGuarderia { get; set; }
        public int? p_iCvePatologia { get; set; }
        public DateTime? dFechaInicioBrote { get; set; }
        public DateTime? dFechaActualizacion { get; set; }
        public int? p_iCveCatEstatus { get; set; }
        public bool? b_Todos { get; set; }
    }
    public class BR_Censo_RecalcularContadores_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_Censo_ActualizarContador_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveTipoPersona { get; set; }
        public int? p_iCveSala { get; set; }
        public int? p_iCveTipoMovimiento { get; set; }
    }
    public class BR_Censo_InicializarBrote_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_Medida_ConsultarEspecificas_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_Medida_ActualizarEspecifica_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveMedida { get; set; }
        public bool? p_bValor { get; set; }
    }
    public class BR_Registro_ReporteGeneral_DTO
    {
    }
    public class BR_Observacion_Crear_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveCampo { get; set; }
        public int? p_iCveTipoObservador { get; set; }
        public string p_cObservacion { get; set; }
    }
    public class BR_Registro_ConsultarDetalle_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCveBroteGuard { get; set; }
    }
    public class BR_Censo_Insertar_DTO
    {
        public int? p_iCveCenso { get; set; }
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveRegistroPersona { get; set; }
        public string? p_cCURP { get; set; }
        public int? p_iCveTipoPersona { get; set; }
        public int? p_iCveSala { get; set; }
        public int? p_iCveTipoManejo { get; set; }
        public int? p_iCveTipoMuestra { get; set; }
        public int? p_iAniosAlCenso { get; set; }
        public int? p_iMesesAlCenso { get; set; }
        public string? p_cNSS { get; set; }
        public string? p_cDescPuesto { get; set; }
        public string? p_cOtraTipoMuestra { get; set; }
        public string? p_cResultadoLaboratorio { get; set; }
        public string? p_cDiagnosticoFinal { get; set; }
        public string? p_cObservaciones { get; set; }
        public DateTime? p_dFechaInicioSintomas { get; set; }
        public DateTime? p_dFechaAtencionMedica { get; set; }
        public bool? p_bTomoMuestra { get; set; }
        public DateTime? p_dFechaMuestra { get; set; }
        public bool? p_bReingresoGuarderia { get; set; }
        public DateTime? p_dFechaReingresoGuarderia { get; set; }
        public bool? p_bDefuncion { get; set; }
        public DateTime? p_dFechaDefuncion { get; set; }
        public int? p_iCveEstatusCenso { get; set; }
        public DateTime? p_dFechaConfirmacion { get; set; }
        public int? p_iCvePatologia { get; set; }
        public bool? p_bHospSecSalIMSS { get; set; }
        public string? p_cHospSecSalIMSS { get; set; }
        public bool? p_bHospSecSalPriv { get; set; }
        public string? p_cHospSecSalPriv { get; set; }
        public bool? p_bHospSecSalOtro { get; set; }
        public string? p_cHospSecSalOtro { get; set; }
        public DateTime? p_dHospFechaIngreso { get; set; }
        public DateTime? p_dHospFechaEgreso { get; set; }
        public int? p_iCveDiagnosticoUnificado { get; set; }
    }
    public class BR_Censo_Consultar_DTO
    {
        public int? p_iCveUnica { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
        public string p_cCURP { get; set; }
    }
    public class BR_Registro_ContarPorEstatus_DTO
    {
        public string p_cCveDelegacion { get; set; }
    }
    public class BR_Censo_ConsultarDetalle_DTO
    {
        public int? p_iCveCenso { get; set; }
    }
    public class BR_Medida_ConsultarTotalCasos_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
    }
    public class BR_Censo_ConsultarDescartados_DTO
    {
        public int? p_iCveUnica { get; set; }
        public string p_cCveDelegacion { get; set; }
        public string p_cCveLocalidad { get; set; }
        public string p_cCveEsquema { get; set; }
        public string p_cCveNumeroUnidad { get; set; }
    }
    public class BR_Factor_Actualizar_DTO
    {
        public int? p_iCveBroteGeneral { get; set; }
        public int? p_iCveFactor { get; set; }
        public bool? p_bValor { get; set; }
    }
    public class BR_Censo_CorregirCURP_DTO
    {
        public int? iCveCenso { get; set; }
        public string cCURPNueva { get; set; }
    }
    public class BR_RepoteRegistros_Resp_DTO
    {
    }
    public class BR_Registro_Insertar_DTO
    {
        public int? p_iCveUnica { get; set; }
        public int? p_iCveBroteGuarderia { get; set; }
        public int? p_iCvePatologia { get; set; }
        public string p_cOtraPatologia { get; set; }
        public int? p_iCveFuenteContagio { get; set; }
        public string p_cOtraFuenteContagio { get; set; }
        public int? p_iCveMedioNotificacionRVE { get; set; }
        public string p_cOtroMedioNotificacionRVE { get; set; }
        public int? p_iCveMedioNotificacionDG { get; set; }
        public string p_cOtroMedioNotificacionDG { get; set; }
        public DateTime? p_dFechaNotificacionUMF { get; set; }
        public DateTime? p_dFechaNotificacionDG { get; set; }
        public DateTime? p_dFechaInicioSintomasPrimerCaso { get; set; }
        public DateTime? p_dFechaInicioBrote { get; set; }
        public DateTime? p_dFechaUltimoCaso { get; set; }
        public DateTime? p_dFechaCierreBrote { get; set; }
        public DateTime? p_dFechaVisitaRVE { get; set; }
        public DateTime? p_dCierreGuarderiaInicio { get; set; }
        public DateTime? p_dCierreGuarderiaTermino { get; set; }
        public string p_cObservacionesAdicionales { get; set; }
        public bool? p_bVisitaRVE { get; set; }
        public bool? p_bCierreGuarderia { get; set; }
        public bool? p_bAislamientoSalas { get; set; }
        public bool? p_bCierreTempSalas { get; set; }
        public bool? p_bEnvioEvidencias { get; set; }
        public bool? p_bCasoAislado { get; set; }
        public int? p_iCveCatEstatus { get; set; }
    }
    public class BR_Censo_ActualizarEstatus_DTO
    {
        public int? p_iCveCenso { get; set; }
        public int? p_iCveEstatus { get; set; }
    }
    public class BR_Observacion_ConsultarPorBrote_Response_DTO
    {
        public int? iCveObservacion { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveCampo { get; set; }
        public string cDescCampo { get; set; }
        public DateTime? dFechaObservacion { get; set; }
        public int? iCveTipoObservador { get; set; }
        public string cObservacion { get; set; }
        public int? iCveEstatusObservacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Censo_ConsultarGeneral_Response_DTO
    {
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCURP { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
        public int? iCveEstatus { get; set; }
        public string cDescEstatus { get; set; }
        public int? iCveCensoGeneral { get; set; }
    }
    public class BR_ReadNotificacionDetalle_Response_DTO
    {
        public int? iCveBroteGeneral { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveMedioNotificacionRVE { get; set; }
        public string cDescMedioNotificacionRVE { get; set; }
        public int? iCveMedioNotificacionDG { get; set; }
        public string cDescMedioNotificacionDG { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
        public int? iCveFuenteContagio { get; set; }
        public string cDescFuenteContagio { get; set; }
        public DateTime? dFechaNotificacionUMF { get; set; }
        public DateTime? dFechaNotificacionDG { get; set; }
        public DateTime? dFechaInicioSintomasPrimerCaso { get; set; }
        public DateTime? dFechaInicioBrote { get; set; }
        public DateTime? dFechaUltimoCaso { get; set; }
        public DateTime? dFechaCierreBrote { get; set; }
        public DateTime? dFechaVisitaRVE { get; set; }
        public DateTime? dCierreGuarderiaInicio { get; set; }
        public DateTime? dCierreGuarderiaTermino { get; set; }
        public string cOtroMedioNotificacionRVE { get; set; }
        public string cOtroMedioNotificacionDG { get; set; }
        public string cOtraPatologia { get; set; }
        public string cOtraFuenteContagio { get; set; }
        public string cObservacionesAdicionales { get; set; }
        public bool? bVisitaRVE { get; set; }
        public bool? bCierreGuarderia { get; set; }
        public int? iCveCatEstatus { get; set; }
        public string cDescEstatus { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public bool? bAislamientoSala { get; set; }
        public bool? bCierreSala { get; set; }
        public bool? bEnvioEvidencias { get; set; }
        public bool? bCasoAislado { get; set; }
    }
    public class BR_Medida_ConsultarTotalCasos_Response_DTO
    {
        public int? iNumCasosNinos { get; set; }
        public int? iNumCasosPersonal { get; set; }
        public int? iTotal { get; set; }
    }
    public class BR_Medida_ConsultarPorSala_Response_DTO
    {
        public int? iCveMedidasSalaGrupo { get; set; }
        public int? iCveBroteGeneral { get; set; }
        public int? iCveSala { get; set; }
        public string DescSala { get; set; }
        public int? iNumCasosNinos { get; set; }
        public int? iNumCasosPersonal { get; set; }
        public int? iNumNinosExpuestos { get; set; }
        public int? iNumPersonalExpuesto { get; set; }
        public DateTime? dAislamientoInicio { get; set; }
        public DateTime? dAislamientoTermino { get; set; }
        public DateTime? dCierreTemporalInicio { get; set; }
        public DateTime? dCierreTemporalTermino { get; set; }
        public bool? bExaustivo { get; set; }
        public bool? bAislamiento { get; set; }
        public bool? bCierreTemporal { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Registro_ConsultarPorId_Response_DTO
    {
        public int? iCveBroteGeneral { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDescDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cDescLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
        public string cOtraPatologia { get; set; }
        public int? iCveFuenteContagio { get; set; }
        public string cDescFuenteContagio { get; set; }
        public string cOtraFuenteContagio { get; set; }
        public int? iCveMedioNotificacionRVE { get; set; }
        public string cDescMedioNotificacionRVE { get; set; }
        public string cOtroMedioNotificacionRVE { get; set; }
        public int? iCveMedioNotificacionDG { get; set; }
        public string cDescMedioNotificacionDG { get; set; }
        public string cOtroMedioNotificacionDG { get; set; }
        public DateTime? dFechaInicioBrote { get; set; }
        public DateTime? dFechaInicioSintomasPrimerCaso { get; set; }
        public DateTime? dFechaNotificacionUMF { get; set; }
        public DateTime? dFechaNotificacionDG { get; set; }
        public DateTime? dFechaUltimoCaso { get; set; }
        public DateTime? dFechaCierreBrote { get; set; }
        public bool? bVisitaRVE { get; set; }
        public DateTime? dFechaVisitaRVE { get; set; }
        public bool? bCierreGuarderia { get; set; }
        public DateTime? dCierreGuarderiaInicio { get; set; }
        public DateTime? dCierreGuarderiaTermino { get; set; }
        public bool? bAislamientoSalas { get; set; }
        public bool? bCierreTempSalas { get; set; }
        public bool? bCasoAislado { get; set; }
        public bool? bEnvioEvidencias { get; set; }
        public string cObservacionesAdicionales { get; set; }
        public int? iCveCatEstatus { get; set; }
        public string cDescEstatus { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Observacion_ConsultarActivas_Response_DTO
    {
        public int? iCveObservacion { get; set; }
        public int? iCveBroteGeneral { get; set; }
        public int? iCveCampo { get; set; }
        public DateTime? dFechaObservacion { get; set; }
        public int? iCveTipoObservador { get; set; }
        public string cObservacion { get; set; }
        public int? iCveEstatusObservacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Observacion_Consultar_Response_DTO
    {
        public int? iCveObservacion { get; set; }
        public int? iCveBroteGeneral { get; set; }
        public int? iCveCampo { get; set; }
        public DateTime? dFechaObservacion { get; set; }
        public int? iCveTipoObservador { get; set; }
        public string cObservacion { get; set; }
        public int? iCveEstatusObservacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string IMG { get; set; }
        public int? iCveSeccion { get; set; }
    }
    public class BR_Observacion_Insertar_Response_DTO
    {
        public int? iCveObservacion { get; set; }
        public string Mensaje { get; set; }
    }
    public class BR_Medida_ConsultarGenerales_Response_DTO
    {
        public int? iCveMedidasAccion { get; set; }
        public int? iCveIdentificadaMG { get; set; }
        public int? iCveBroteGeneral { get; set; }
        public int? iCveMedida { get; set; }
        public string cAbreviatura { get; set; }
        public string cDescMedidasAccion { get; set; }
        public bool? bValor { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Censo_ValidarMedidas_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Instruccion_Consultar_Response_DTO
    {
        public int? iCveMedidasInstrucciones { get; set; }
        public int? iCveMedidasAccion { get; set; }
        public string cDescMedidasInstrucciones { get; set; }
        public int? iOrdenMuestra { get; set; }
        public bool? bActivo { get; set; }
    }
    public class BR_Factor_Consultar_Response_DTO
    {
        public int? iCveFactoresIdentidficados { get; set; }
        public int? iCveBroteGeneral { get; set; }
        public string cAbreviatura { get; set; }
        public string cDescFactorRiesgo { get; set; }
        public int? iCveFactor { get; set; }
        public bool? bValor { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Observacion_Desactivar_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Censo_Reporte_Response_DTO
    {
        public int? CveBroteUnico { get; set; }
        public int? BR_iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public int? icvebroteguarderia { get; set; }
        public int? iCvePatologiaBrote { get; set; }
        public string cDescPatologiaBrote { get; set; }
        public string cCurp { get; set; }
        public string cNombreCompleto { get; set; }
        public string cSexo { get; set; }
        public int? iAniosAlCenso { get; set; }
        public int? iMesesAlCenso { get; set; }
        public int? iCveTipoPersona { get; set; }
        public string cDescTipoPersona { get; set; }
        public string cDescPuesto { get; set; }
        public string cNSS { get; set; }
        public string cCvesala { get; set; }
        public string cDescSala { get; set; }
        public string cFechaInicioSintomas { get; set; }
        public string cFechaAtencionMedica { get; set; }
        public string cCveTipoManejo { get; set; }
        public string cDescTipoManejo { get; set; }
        public string cTomoMuestra { get; set; }
        public string cFechaMuestra { get; set; }
        public string cCveTipoMuestra { get; set; }
        public string cTipoMuestra { get; set; }
        public string cOtroTipoMuestra { get; set; }
        public string cResultadoLaboratorio { get; set; }
        public string iCvePatologiaFinal { get; set; }
        public string cDXFinal { get; set; }
        public string cDXFinalOtro { get; set; }
        public string cReingreso { get; set; }
        public string cFechaReingreso { get; set; }
        public string cDefuncion { get; set; }
        public string cFechaDefuncion { get; set; }
        public string cObservacionesCenso { get; set; }
        public string cCveEstatusCenso { get; set; }
        public string cDescEstatusCenso { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveEstatusBrote { get; set; }
        public string cDescEstatusBrote { get; set; }
        public string cHospSecSalIMSS { get; set; }
        public string cHospSecSalPriv { get; set; }
        public string cHospSecSalOtro { get; set; }
        public string cHospSecSalIMSSDetalle { get; set; }
        public string cHospSecSalPrivDetalle { get; set; }
        public string cHospSecSalOtroDetalle { get; set; }
        public string cHospFechaIngreso { get; set; }
        public string cHospFechaEgreso { get; set; }
    }
    public class BR_Censo_ConsultarListaPersonas_Response_DTO
    {
        public int? iCveCenso { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveTipoPersona { get; set; }
        public string cDescTipoPersona { get; set; }
        public int? iAniosAlCenso { get; set; }
        public int? iMesesAlCenso { get; set; }
        public string cCURP { get; set; }
        public string cNombreCompleto { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? bCompleto { get; set; }
        public int? iCveSala { get; set; }
        public string cDescSala { get; set; }
        public DateTime? dFechaInicioSintomas { get; set; }
        public int? iCveTipoManejo { get; set; }
        public string cDescTipoManejo { get; set; }
        public bool? bTomoMuestra { get; set; }
        public string cDiagnosticoFinal { get; set; }
        public int? iCveEstatusCenso { get; set; }
        public string cDescEstatusCenso { get; set; }
        public int? iCvePatologia { get; set; }
        public string? cDescPatologia { get; set; }
        public int? iCveDiagnosticoUnificado { get; set; }
        public string? cDescDiagnosticoUnificado { get; set; }
    }
    public class BR_RepoteCenso_Response_DTO
    {
        public int? CveBroteUnico { get; set; }
        public int? BR_iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public int? icvebroteguarderia { get; set; }
        public int? iCvePatologiaBrote { get; set; }
        public string cDescPatologiaBrote { get; set; }
        public string cCurp { get; set; }
        public string cNombreCompleto { get; set; }
        public string cSexo { get; set; }
        public int? iAniosAlCenso { get; set; }
        public int? iMesesAlCenso { get; set; }
        public int? iCveTipoPersona { get; set; }
        public string cDescTipoPersona { get; set; }
        public string cDescPuesto { get; set; }
        public string cNSS { get; set; }
        public string cCvesala { get; set; }
        public string cDescSala { get; set; }
        public string cFechaInicioSintomas { get; set; }
        public string cFechaAtencionMedica { get; set; }
        public string cCveTipoManejo { get; set; }
        public string cDescTipoManejo { get; set; }
        public string cTomoMuestra { get; set; }
        public string cFechaMuestra { get; set; }
        public string cCveTipoMuestra { get; set; }
        public string cTipoMuestra { get; set; }
        public string cOtroTipoMuestra { get; set; }
        public string cResultadoLaboratorio { get; set; }
        public string iCvePatologiaFinal { get; set; }
        public string cDXFinal { get; set; }
        public string cDXFinalOtro { get; set; }
        public string cReingreso { get; set; }
        public string cFechaReingreso { get; set; }
        public string cDefuncion { get; set; }
        public string cFechaDefuncion { get; set; }
        public string cObservacionesCenso { get; set; }
        public string cCveEstatusCenso { get; set; }
        public string cDescEstatusCenso { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveEstatusBrote { get; set; }
        public string cDescEstatusBrote { get; set; }
        public string cHospSecSalIMSS { get; set; }
        public string cHospSecSalPriv { get; set; }
        public string cHospSecSalOtro { get; set; }
        public string cHospSecSalIMSSDetalle { get; set; }
        public string cHospSecSalPrivDetalle { get; set; }
        public string cHospSecSalOtroDetalle { get; set; }
        public string cHospFechaIngreso { get; set; }
        public string cHospFechaEgreso { get; set; }
    }
    public class BR_Registro_ConsultarDetalle_Response_DTO
    {
        public int? iCveBroteGeneral { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveMedioNotificacionRVE { get; set; }
        public string cDescMedioNotificacionRVE { get; set; }
        public int? iCveMedioNotificacionDG { get; set; }
        public string cDescMedioNotificacionDG { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
        public int? iCveFuenteContagio { get; set; }
        public string cDescFuenteContagio { get; set; }
        public DateTime? dFechaNotificacionUMF { get; set; }
        public DateTime? dFechaNotificacionDG { get; set; }
        public DateTime? dFechaInicioSintomasPrimerCaso { get; set; }
        public DateTime? dFechaInicioBrote { get; set; }
        public DateTime? dFechaUltimoCaso { get; set; }
        public DateTime? dFechaCierreBrote { get; set; }
        public DateTime? dFechaVisitaRVE { get; set; }
        public DateTime? dCierreGuarderiaInicio { get; set; }
        public DateTime? dCierreGuarderiaTermino { get; set; }
        public string cOtroMedioNotificacionRVE { get; set; }
        public string cOtroMedioNotificacionDG { get; set; }
        public string cOtraPatologia { get; set; }
        public string cOtraFuenteContagio { get; set; }
        public string cObservacionesAdicionales { get; set; }
        public bool? bVisitaRVE { get; set; }
        public bool? bCierreGuarderia { get; set; }
        public int? iCveCatEstatus { get; set; }
        public string cDescEstatus { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public bool? bAislamientoSala { get; set; }
        public bool? bCierreSala { get; set; }
        public bool? bEnvioEvidencias { get; set; }
        public bool? bCasoAislado { get; set; }
    }
    public class BR_Registro_ConsultarLista_Response_DTO
    {
        public int? iCveBroteGeneral { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
        public string cOtraPatologia { get; set; }
        public DateTime? dFechaInicioBrote { get; set; }
        public int? iCveCatEstatus { get; set; }
        public string cDescNotificacionEstatus { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iTotalCenso { get; set; }
    }
    public class BR_Censo_RecalcularContadores_Response_DTO
    {
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Medida_ConsultarEspecificas_Response_DTO
    {
        public int? iCveMedidasAccion { get; set; }
        public int? iCveIdentificadaME { get; set; }
        public int? iCveBroteGeneral { get; set; }
        public int? iCveMedida { get; set; }
        public string cAbreviatura { get; set; }
        public string cDescMedidasAccion { get; set; }
        public bool? bValor { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
    }
    public class BR_Censo_ConsultarConfirmados_Response_DTO
    {
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCURP { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
        public int? iCveEstatus { get; set; }
        public string cDescEstatus { get; set; }
        public int? iCveCensoGeneral { get; set; }
    }
    public class BR_Censo_ConsultarRangoFechas_Response_DTO
    {
        public DateTime? dFechaInicio { get; set; }
        public DateTime? dFechaFin { get; set; }
        public int? TotalCasos { get; set; }
    }
    public class BR_Censo_Consultar_Response_DTO
    {
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveUnica { get; set; }
        public string ccvedelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string ccvelocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string ccveesquema { get; set; }
        public string ccvenumerounidad { get; set; }
        public string cCURP { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
        public int? iCveEstatus { get; set; }
        public string cDescEstatus { get; set; }
    }
    public class BR_Registro_ContarPorEstatus_Response_DTO
    {
        public int? ConteoActivos { get; set; }
        public int? ConteoRevisionOOAD { get; set; }
        public int? ConteoObsOOAD { get; set; }
        public int? ConteoRevisionNC { get; set; }
        public int? ConteoObsNC { get; set; }
        public int? ConteoActGuard { get; set; }
        public int? ConteoCierreAutorizado { get; set; }
        public int? ConteoCerrado { get; set; }
        public int? ConteoCancelado { get; set; }
        public int? ConteoCierreSolicitadoNC { get; set; }
        public int? ConteoSinCenso { get; set; }
    }
    public class BR_Censo_ConsultarDetalle_Response_DTO
    {
        public int? iCveCenso { get; set; }
        public int? iCveUnica { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveTipoPersona { get; set; }
        public string cDescTipoPersona { get; set; }
        public int? iCveSala { get; set; }
        public int? iCveTipoManejo { get; set; }
        public int? iCveTipoMuestra { get; set; }
        public int? iAniosAlCenso { get; set; }
        public int? iMesesAlCenso { get; set; }
        public int? iCveRegistroPersona { get; set; }
        public string cCURP { get; set; }
        public string cNombre { get; set; }
        public string cPrimerApellido { get; set; }
        public string cSegundoApellido { get; set; }
        public string cNombreCompleto { get; set; }
        public string cNSS { get; set; }
        public string cDescPuesto { get; set; }
        public string cOtraTipoMuestra { get; set; }
        public string cResultadoLaboratorio { get; set; }
        public string cDiagnosticoFinal { get; set; }
        public int? iCvePatologia { get; set; }
        public string? cDescPatologia { get; set; }
        public string cObservaciones { get; set; }
        public DateTime? dFechaInicioSintomas { get; set; }
        public DateTime? dFechaAtencionMedica { get; set; }
        public DateTime? dFechaMuestra { get; set; }
        public DateTime? dFechaReingresoGuarderia { get; set; }
        public DateTime? dFechaDefuncion { get; set; }
        public bool? bTomoMuestra { get; set; }
        public bool? bReingresoGuarderia { get; set; }
        public bool? bDefuncion { get; set; }
        public bool? bHospSecSalIMSS { get; set; }
        public string cHospSecSalIMSS { get; set; }
        public bool? bHospSecSalPriv { get; set; }
        public string cHospSecSalPriv { get; set; }
        public bool? bHospSecSalOtro { get; set; }
        public string cHospSecSalOtro { get; set; }
        public DateTime? dHospFechaIngreso { get; set; }
        public DateTime? dHospFechaEgreso { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public int? iCveEstatusCenso { get; set; }
        // Alias compatible con procedimientos y consumidores anteriores.
        public int? iCveEstatus { get => iCveEstatusCenso; set => iCveEstatusCenso = value; }
        public int? iCveDiagnosticoUnificado { get; set; }
        public string? cDescDiagnosticoUnificado { get; set; }
    }
    public class BR_Censo_ConsultarDescartados_Response_DTO
    {
        public int? iCveCenso { get; set; }
        public int? iCveBroteGeneral { get; set; }
        public int? iCveBroteGuarderia { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cCURP { get; set; }
        public int? iCvePatologia { get; set; }
        public string cDescPatologia { get; set; }
    }
    public class BR_Censo_ActualizarEstatus_Response_DTO
    {
        public string cDescPatologia { get; set; }
    }
}

