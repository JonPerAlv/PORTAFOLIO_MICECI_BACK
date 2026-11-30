using System;
namespace MIG.DTO
{
    public class SIMS_AlarmasGuard_Actualizar_DTO
    {
        public int? iCveAlarma { get; set; }
        public int? iCveUnica { get; set; }
        public int? iAlarmaProgramadosMes { get; set; }
        public int? iAlarmaProgramadosAnio { get; set; }
        public int? iAlarmaRealizadosMes { get; set; }
        public int? iAlarmaRealizadosAnio { get; set; }
    }
    public class SIMS_EjecucionBrigadasParticiparon_Eliminar_DTO
    {
        public int? iCveSIMS_EjecucionBrigadasParticiparon { get; set; }
    }
    public class SIMS_EjecucionEquipoUsado_Eliminar_DTO
    {
        public int? iCveSIMS_EjecucionEquipoUsado { get; set; }
    }
    public class SIMS_ListaEventosGeneralOOAD_Leer_DTO
    {
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
    }
    public class SIMS_AlarmasGuard_Crear_DTO
    {
        public int? iCveAlarma { get; set; }
        public int? iCveUnica { get; set; }
        public int? iAlarmaProgramadosMes { get; set; }
        public int? iAlarmaProgramadosAnio { get; set; }
        public int? iAlarmaRealizadosMes { get; set; }
        public int? iAlarmaRealizadosAnio { get; set; }
    }
    public class SIMS_DatosSimulacro_Leer_DTO
    {
        public int? iCveSIMS_DatoSimilacro { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_DatosSimulacroGabinete_Crear_DTO
    {
        public int? iCveSIMS_DatosSimulacroGabinete { get; set; }
        public int? iCveSIMS_CatSimulacroGabinete { get; set; }
        public int? iCveSIMS_General { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_EjecucionInstitucionApoyo_Eliminar_DTO
    {
        public int? iCveSIMS_EjecucionInstitucionApoyo { get; set; }
    }
    public class SIMS_DatosSimulacroGabinete_Leer_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatSimulacroGabinete { get; set; }
    }
    public class SIMS_General_Leer_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class SIMS_EjecucionEquipoInstalado_Senalizado_Eliminar_DTO
    {
        public int? iCveSIMS_EjecucionEquipoInstalado_Senalizado { get; set; }
    }
    public class SIMS_EjecucionPersonalEvacuado_Actualizar_DTO
    {
        public int? iCveSIMS_EjecucionPersonalEvacuado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatPersonalEvacuado { get; set; }
        public int? iValor { get; set; }
    }
    public class SIMS_EjecucionInstitucionApoyo_Actualizar_DTO
    {
        public int? iCveSIMS_EjecucionInstitucionApoyo { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatInstitucionApoyo { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_EjecucionInstitucionApoyo_Leer_DTO
    {
        public int? iCveSIMS_EjecucionInstitucionApoyo { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_DatosSimulacro_Eliminar_DTO
    {
        public int? iCveSIMS_DatoSimilacro { get; set; }
    }
    public class SIMS_AlarmasOOAD_Verificacion_DTO
    {
        public string cCveDelegacion { get; set; }
        public int? iMes { get; set; }
        public int? iAnio { get; set; }
    }
    public class SIMS_EjecucionParticipantesAutoridades_Crear_DTO
    {
        public int? iCveSIMS_EjecucionParticipantesAutoridades { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatParticipantesAutoridades { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_sp_GetSimulacrosByDelegacion_DTO
    {
        public string cCveDelegacion { get; set; }
    }
    public class SIMS_EjecucionBrigadasParticiparon_Leer_DTO
    {
        public int? iCveSIMS_EjecucionBrigadasParticiparon { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_sp_GetPorcentajeCumplimientoByDelegacion_DTO
    {
        public string cCveDelegacion { get; set; }
        public int? iAnio { get; set; }
    }
    public class SIMS_AlarmasGuard_Eliminar_DTO
    {
        public int? iCveAlarma { get; set; }
    }
    public class SIMS_DatosSimulacroGabinete_Eliminar_DTO
    {
        public int? iCveSIMS_DatosSimulacroGabinete { get; set; }
    }
    public class SIMS_EvaluacionGeneral_Eliminar_DTO
    {
        public int? iCveSIMS_EvaluacionGeneral { get; set; }
    }
    public class SIMS_DatosSimulacroGabinete_Actualizar_DTO
    {
        public int? iCveSIMS_DatosSimulacroGabinete { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_EjecucionEquipoInstalado_Senalizado_Actualizar_DTO
    {
        public int? iCveSIMS_EjecucionEquipoInstalado_Senalizado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatEquipoUtlizado { get; set; }
        public bool? bInstalados { get; set; }
        public bool? bSenalizados { get; set; }
    }
    public class SIMS_sp_GetEstadisticasSimulacros_DTO
    {
    }
    public class SIMS_ListaEventosAnual_Leer_DTO
    {
        public string cCveDelegacion { get; set; }
    }
    public class SIMS_EjecucionPersonalEvacuado_Eliminar_DTO
    {
        public int? iCveSIMS_EjecucionPersonalEvacuado { get; set; }
    }
    public class SIMS_EvaluacionGeneral_Actualizar_DTO
    {
        public int? iCveSIMS_EvaluacionGeneral { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatCalificacionEvaluacionGeneral { get; set; }
        public int? iCveSIMS_CatEvaluacionGeneral { get; set; }
    }
    public class SIMS_EjecucionParticipantesAutoridades_Leer_DTO
    {
        public int? iCveSIMS_EjecucionParticipantesAutoridades { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_EjecucionEquipoUsado_Crear_DTO
    {
        public int? iCveSIMS_EjecucionEquipoUsado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatEquipoUtlizado { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_ListaEventosOOAD_Leer_DTO
    {
        public string cCveDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
    }
    public class SIMS_EvaluacionGeneral_Leer_DTO
    {
        public int? iCveSIMS_EvaluacionGeneral { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_EvaluacionGeneral_Crear_DTO
    {
        public int? iCveSIMS_EvaluacionGeneral { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatCalificacionEvaluacionGeneral { get; set; }
        public int? iCveSIMS_CatEvaluacionGeneral { get; set; }
    }
    public class SIMS_EvaluacionGeneralDetalle_Leer_DTO
    {
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_EjecucionPersonalEvacuado_Crear_DTO
    {
        public int? iCveSIMS_EjecucionPersonalEvacuado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatPersonalEvacuado { get; set; }
        public int? iValor { get; set; }
    }
    public class SIMS_EjecucionEquipoUsado_Actualizar_DTO
    {
        public int? iCveSIMS_EjecucionEquipoUsado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatEquipoUtlizado { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_Ejecucion_Leer_DTO
    {
        public int? iCveSIMS_Ejecucion { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_EjecucionParticipantesAutoridades_Eliminar_DTO
    {
        public int? iCveSIMS_EjecucionParticipantesAutoridades { get; set; }
    }
    public class SIMS_General_Crear_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public int? iPoblacionFija { get; set; }
        public int? iPoblacionFlotante { get; set; }
        public int? iNiveles { get; set; }
        public string cOtrosParticipantesAutoridades { get; set; }
        public bool? bElevadores { get; set; }
        public bool? bEscalerasdeEmergencia { get; set; }
        public bool? bEstacionamiento { get; set; }
        public bool? bHelipuerto { get; set; }
        public bool? bSalidasdeEmergencia { get; set; }
        public bool? bRampasdeEmergencia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public bool? bSimulacro5Junio { get; set; }
        public bool? bSimulacroAnual1985 { get; set; }
    }
    public class SIMS_EjecucionBrigadasParticiparon_Crear_DTO
    {
        public int? iCveSIMS_EjecucionBrigadasParticiparon { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatBrigadas { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_EjecucionEquipoInstalado_Senalizado_Crear_DTO
    {
        public int? iCveSIMS_EjecucionEquipoInstalado_Senalizado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatEquipoUtlizado { get; set; }
        public bool? bInstalados { get; set; }
        public bool? bSenalizados { get; set; }
    }
    public class SIMS_EjecucionSIAlertamiento_Actualizar_DTO
    {
        public int? iCveSIMS_EjecucionSIAlertamiento { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatSIAlertamiento { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_AlarmasGuard_Verificacion_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iMes { get; set; }
        public int? iAnio { get; set; }
    }
    public class SIMS_Modelo_DTO
    {
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_AlarmasOOAD_Crear_DTO
    {
        public int? iCveAlarma { get; set; }
        public string cCveDelegacion { get; set; }
        public int? iAlarmaProgramacionesMes { get; set; }
        public int? iAlarmaIncompletosPeriodo { get; set; }
    }
    public class SIMS_ListaEventosGuarderia_Leer_DTO
    {
        public int? iCveUnica { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
    }
    public class SIMS_Ejecucion_Crear_DTO
    {
        public int? iCveSIMS_Ejecucion { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatHipotesisPlanteada { get; set; }
        public int? iCveSIMS_CatTipoEvacuacion { get; set; }
        public int? iCveSIMS_CatTipoParticipacion { get; set; }
        public string cOtraHipotesisPlanteada { get; set; }
        public string cOtraInstitucionApoyo { get; set; }
        public string cDuracionTotal { get; set; }
        public string cHoraInicio { get; set; }
        public string cHoraTermino { get; set; }
        public string cTiempoEvacuacion { get; set; }
        public bool? bEquipoIdentificacion { get; set; }
        public bool? bPrevioAviso { get; set; }
        public bool? bReunionEvacuacion { get; set; }
        public bool? bHoraSuenio { get; set; }
        public bool? bPresenciaPC { get; set; }
        public string cBrigadaEspecial { get; set; }
        public string cObservacionGeneral { get; set; }
        public string cOtroEquipoUtilizado { get; set; }
        public string cOtroSIAlertamiento { get; set; }
    }
    public class SIMS_AlarmasOOAD_Eliminar_DTO
    {
        public int? iCveAlarma { get; set; }
    }
    public class SIMS_EjecucionParticipantesAutoridades_Actualizar_DTO
    {
        public int? iCveSIMS_EjecucionParticipantesAutoridades { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatParticipantesAutoridades { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_sp_GetConteoSimulacrosByUnidad_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iAnio { get; set; }
    }
    public class SIMS_EjecucionInstitucionApoyo_Crear_DTO
    {
        public int? iCveSIMS_EjecucionInstitucionApoyo { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatInstitucionApoyo { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_Ejecucion_Eliminar_DTO
    {
        public int? iCveSIMS_Ejecucion { get; set; }
    }
    public class SIMS_DatosSimulacro_Actualizar_DTO
    {
        public int? iCveSIMS_DatoSimilacro { get; set; }
        public int? iEjecucion { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }
        public string cOtroMotivoSinSimulacro { get; set; }
    }
    public class SIMS_sp_GetSimulacrosByUnidad_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class SIMS_AlarmasOOAD_Actualizar_DTO
    {
        public int? iCveAlarma { get; set; }
        public string cCveDelegacion { get; set; }
        public int? iAlarmaProgramacionesMes { get; set; }
        public int? iAlarmaIncompletosPeriodo { get; set; }
    }
    public class SIMS_EjecucionPersonalEvacuado_Leer_DTO
    {
        public int? iCveSIMS_EjecucionPersonalEvacuado { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_EjecucionSIAlertamiento_Eliminar_DTO
    {
        public int? iCveSIMS_EjecucionSIAlertamiento { get; set; }
    }
    public class SIMS_AlarmasGuard_Leer_DTO
    {
        public int? iCveAlarma { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class SIMS_EjecucionEquipoUsado_Leer_DTO
    {
        public int? iCveSIMS_EjecucionEquipoUsado { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_General_Actualizar_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public int? iPoblacionFija { get; set; }
        public int? iPoblacionFlotante { get; set; }
        public int? iNiveles { get; set; }
        public string cOtrosParticipantesAutoridades { get; set; }
        public bool? bElevadores { get; set; }
        public bool? bEscalerasdeEmergencia { get; set; }
        public bool? bEstacionamiento { get; set; }
        public bool? bHelipuerto { get; set; }
        public bool? bSalidasdeEmergencia { get; set; }
        public bool? bRampasdeEmergencia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public bool? bSimulacro5Junio { get; set; }
        public bool? bSimulacroAnual1985 { get; set; }
    }
    public class SIMS_ListaEventosGeneralGuarderia_Leer_DTO
    {
        public int? iCveUnica { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
    }
    public class SIMS_Registro_Ejecucion_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatHipotesisPlanteada { get; set; }
        public int? iCveSIMS_CatTipoEvacuacion { get; set; }
        public int? iCveSIMS_CatTipoParticipacion { get; set; }
        public string cOtraHipotesisPlanteada { get; set; }
        public string cOtraInstitucionApoyo { get; set; }
        public string cDuracionTotal { get; set; }
        public string cHoraInicio { get; set; }
        public string cHoraTermino { get; set; }
        public string cTiempoEvacuacion { get; set; }
        public bool? bEquipoIdentificacion { get; set; }
        public bool? bPrevioAviso { get; set; }
        public bool? bReunionEvacuacion { get; set; }
        public bool? bHoraSuenio { get; set; }
        public bool? bPresenciaPC { get; set; }
        public string cBrigadaEspecial { get; set; }
        public string cObservacionGeneral { get; set; }
        public string cOtroEquipoUtilizado { get; set; }
        public string cOtroSIAlertamiento { get; set; }
    }
    public class SIMS_EjecucionSIAlertamiento_Crear_DTO
    {
        public int? iCveSIMS_EjecucionSIAlertamiento { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatSIAlertamiento { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_ListaEventosOOADCumplimiento_Leer_DTO
    {
        public string? cCveDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public int? iAnio { get; set; }
    }
    public class SIMS_ListaEventosGuardCumplimiento_Leer_DTO
    {
        public int iCveUnica { get; set; }
        public int? iAnio { get; set; }
    }
    public class SIMS_ListaEventosOOADCumplimiento_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cDescDelegacion { get; set; }
        public string cDescLocalidad { get; set; }
        public string cDescEsquema { get; set; }
        public string cNumero { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cDescEstatus { get; set; }
        public int iMes1 { get; set; }
        public int iMes2 { get; set; }
        public int iMes3 { get; set; }
        public int iMes4 { get; set; }
        public int iMes5 { get; set; }
        public int iMes6 { get; set; }
        public int iMes7 { get; set; }
        public int iMes8 { get; set; }
        public int iMes9 { get; set; }
        public int iMes10 { get; set; }
        public int iMes11 { get; set; }
        public int iMes12 { get; set; }
        public int iTrimestre1_Total { get; set; }
        public int iTrimestre1_IncSueno { get; set; }
        public int iTrimestre1_ConPC { get; set; }
        public int iTrimestre2_Total { get; set; }
        public int iTrimestre2_IncSueno { get; set; }
        public int iTrimestre2_ConPC { get; set; }
        public int iTrimestre3_Total { get; set; }
        public int iTrimestre3_IncSueno { get; set; }
        public int iTrimestre3_ConPC { get; set; }
        public int iTrimestre4_Total { get; set; }
        public int iTrimestre4_IncSueno { get; set; }
        public int iTrimestre4_ConPC { get; set; }
        public string cFaltanteAnual { get; set; }
        public string cFaltanteTrimestral { get; set; }
        public string cFaltanteMensual { get; set; }
        public string cMesesConSimulacro { get; set; }
        public string cMesesFaltantes { get; set; }
    }
    public class SIMS_General_Eliminar_DTO
    {
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_AlarmasOOAD_Leer_DTO
    {
        public int? iCveAlarma { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class SIMS_DatosSimulacro_Crear_DTO
    {
        public int? iCveSIMS_DatoSimilacro { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iEjecucion { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }
        public string cOtroMotivoSinSimulacro { get; set; }
    }
    public class SIMS_EjecucionEquipoInstalado_Senalizado_Leer_DTO
    {
        public int? iCveSIMS_EjecucionEquipoInstalado_Senalizado { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_EjecucionSIAlertamiento_Leer_DTO
    {
        public int? iCveSIMS_EjecucionSIAlertamiento { get; set; }
        public int? iCveSIMS_General { get; set; }
    }
    public class SIMS_Ejecucion_Actualizar_DTO
    {
        public int? iCveSIMS_Ejecucion { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatHipotesisPlanteada { get; set; }
        public int? iCveSIMS_CatTipoEvacuacion { get; set; }
        public int? iCveSIMS_CatTipoParticipacion { get; set; }
        public string cOtraHipotesisPlanteada { get; set; }
        public string cOtraInstitucionApoyo { get; set; }
        public string cDuracionTotal { get; set; }
        public string cHoraInicio { get; set; }
        public string cHoraTermino { get; set; }
        public string cTiempoEvacuacion { get; set; }
        public bool? bEquipoIdentificacion { get; set; }
        public bool? bPrevioAviso { get; set; }
        public bool? bReunionEvacuacion { get; set; }
        public bool? bHoraSuenio { get; set; }
        public bool? bPresenciaPC { get; set; }
        public string cBrigadaEspecial { get; set; }
        public string cObservacionGeneral { get; set; }
        public string cOtroEquipoUtilizado { get; set; }
        public string cOtroSIAlertamiento { get; set; }
    }
    public class SIMS_EjecucionBrigadasParticiparon_Actualizar_DTO
    {
        public int? iCveSIMS_EjecucionBrigadasParticiparon { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatBrigadas { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_Eliminar_Registro_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUsuario { get; set; }
    }
    public class SIMS_ListaEventosGeneralOOAD_Leer_Response_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iEjecucion { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public string cDescEjecucion { get; set; }
    }
    public class SIMS_AlarmasGuard_Crear_Response_DTO
    {
        public string cDescEjecucion { get; set; }
    }
    public class SIMS_DatosSimulacro_Leer_Response_DTO
    {
        public int? iCveSIMS_DatoSimilacro { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iEjecucion { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }
        public string cOtroMotivoSinSimulacro { get; set; }
        public int? iCveUnica { get; set; }
    }
    public class SIMS_DatosSimulacroGabinete_Crear_Response_DTO
    {
        public int? iCveUnica { get; set; }
    }
    public class SIMS_General_Leer_Response_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public int? iPoblacionFija { get; set; }
        public int? iPoblacionFlotante { get; set; }
        public int? iNiveles { get; set; }
        public string cOtrosParticipantesAutoridades { get; set; }
        public bool? bElevadores { get; set; }
        public bool? bEscalerasdeEmergencia { get; set; }
        public bool? bEstacionamiento { get; set; }
        public bool? bHelipuerto { get; set; }
        public bool? bSalidasdeEmergencia { get; set; }
        public bool? bRampasdeEmergencia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class SIMS_EjecucionInstitucionApoyo_Leer_Response_DTO
    {
        public int? iCveSIMS_EjecucionInstitucionApoyo { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatInstitucionApoyo { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_EjecucionParticipantesAutoridades_Crear_Response_DTO
    {
        public bool? bValor { get; set; }
    }
    public class SIMS_EjecucionBrigadasParticiparon_Leer_Response_DTO
    {
        public int? iCveSIMS_EjecucionBrigadasParticiparon { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatBrigadas { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_Ejecucion_Crear_Response_DTO
    {
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_sp_GetPorcentajeCumplimientoByDelegacion_Response_DTO
    {
        public bool? bValor { get; set; }
    }
    public class SIMS_sp_GetEstadisticasSimulacros_Response_DTO
    {
        public int? iTotalUnidades { get; set; }
        public int? iUnidadesConSimulacro { get; set; }
        public int? iTotalSimulacros { get; set; }
        public int? iSimulacrosCompletados { get; set; }
        public int? iSimulacrosPendientes { get; set; }
        public int? fPromedioDuracionMinutos { get; set; }
        public int? fPromedioTiempoEvacuacionMinutos { get; set; }
        public int? iTotalParticipantes { get; set; }
    }
    public class SIMS_ListaEventosAnual_Leer_Response_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iEjecucion { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public string cDescEjecucion { get; set; }
        public string cDescHipotesis { get; set; }
    }
    public class SIMS_EjecucionParticipantesAutoridades_Leer_Response_DTO
    {
        public int? iCveSIMS_EjecucionParticipantesAutoridades { get; set; }
        public int? iCveSIMS_CatParticipantesAutoridades { get; set; }
        public int? iCveSIMS_General { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_EjecucionEquipoUsado_Crear_Response_DTO
    {
        public bool? bValor { get; set; }
    }
    public class SIMS_ListaEventosOOAD_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCveSIMS_General { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public int? iCveSIMS_CatHipotesisPlanteada { get; set; }
        public string cDescripcionHipotesisPlanteada { get; set; }
        public int? iCveSIMS_CatTipoEvacuacion { get; set; }
        public string cDescripcionTipoEvacuacion { get; set; }
        public int? iCveSIMS_CatTipoParticipacion { get; set; }
        public string cDescripcionTipoParticipacion { get; set; }
        public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_EvaluacionGeneral_Crear_Response_DTO
    {
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_sp_GetSimulacrosByDelegacion_Response_DTO
    {
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public int? iTotalSimulacros { get; set; }
        public int? iSimulacrosRealizados { get; set; }
        public int? iSimulacrosNoRealizados { get; set; }
        public int? iSimulacrosPendientes { get; set; }
        public int? iSimulacrosReprogramados { get; set; }
    }
    public class SIMS_General_Crear_Response_DTO
    {
        public int iCveSIMS_General { get; set; }
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_EjecucionBrigadasParticiparon_Crear_Response_DTO
    {
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_EjecucionEquipoInstalado_Senalizado_Crear_Response_DTO
    {
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_Modelo_Response_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public int? iPoblacionFija { get; set; }
        public int? iPoblacionFlotante { get; set; }
        public int? iNiveles { get; set; }
        public string cOtrosParticipantesAutoridades { get; set; }
        public bool? bElevadores { get; set; }
        public bool? bEscalerasdeEmergencia { get; set; }
        public bool? bEstacionamiento { get; set; }
        public bool? bHelipuerto { get; set; }
        public bool? bSalidasdeEmergencia { get; set; }
        public bool? bRampasdeEmergencia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public DateTime? dFechaUltimaActualizacion { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cCveDelegacion { get; set; }
    }
    public class SIMS_ListaEventosGuarderia_Leer_Response_DTO
    {
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public int? iCveSIMS_General { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public int? iCveSIMS_CatHipotesisPlanteada { get; set; }
        public string cDescripcionHipotesisPlanteada { get; set; }
        public int? iCveSIMS_CatTipoEvacuacion { get; set; }
        public string cDescripcionTipoEvacuacion { get; set; }
        public int? iCveSIMS_CatTipoParticipacion { get; set; }
        public string cDescripcionTipoParticipacion { get; set; }
        public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_sp_GetSimulacrosByUnidad_Response_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public string cNombreGuarderia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public int? iEjecucion { get; set; }
        public string cEstatusEjecucion { get; set; }
        public string cDuracionTotal { get; set; }
        public string cHoraInicio { get; set; }
        public string cEvaluacion { get; set; }
        public int? iPoblacionFija { get; set; }
        public int? iPoblacionFlotante { get; set; }
    }
    public class SIMS_EjecucionPersonalEvacuado_Crear_Response_DTO
    {
        public string cDescripcionMotivoSinSimulacro { get; set; }
    }
    public class SIMS_EjecucionInstitucionApoyo_Crear_Response_DTO
    {
        public int? iPendientes { get; set; }
    }
    public class SIMS_sp_GetConteoSimulacrosByUnidad_Response_DTO
    {
        public int? iTotalSimulacros { get; set; }
        public int? iRealizados { get; set; }
        public int? iNoRealizados { get; set; }
        public int? iPendientes { get; set; }
    }
    public class SIMS_AlarmasOOAD_Crear_Response_DTO
    {
        public string cCveDelegacion { get; set; }
    }
    public class SIMS_EjecucionPersonalEvacuado_Leer_Response_DTO
    {
        public int? iCveSIMS_EjecucionPersonalEvacuado { get; set; }
        public int? iCveSIMS_CatPersonalEvacuado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iValor { get; set; }
    }
    public class SIMS_AlarmasGuard_Leer_Response_DTO
    {
        public int? iCveAlarma { get; set; }
        public int? iCveUnica { get; set; }
        public int? iAlarmaProgramadosMes { get; set; }
        public int? iAlarmaProgramadosAnio { get; set; }
        public int? iAlarmaRealizadosMes { get; set; }
        public int? iAlarmaRealizadosAnio { get; set; }
    }
    public class SIMS_EjecucionEquipoUsado_Leer_Response_DTO
    {
        public int? iCveSIMS_EjecucionEquipoUsado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatEquipoUtlizado { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_ListaEventosGeneralGuarderia_Leer_Response_DTO
    {
        public int? iCveSIMS_General { get; set; }
        public int? iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cDelegacion { get; set; }
        public string cCveLocalidad { get; set; }
        public string cLocalidad { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public DateTime? dFechaSimulacro { get; set; }
        public DateTime? dFechaRegistro { get; set; }
        public int? iEjecucion { get; set; }
        public DateTime? dFechaReprogramacion { get; set; }
        public string cDescEjecucion { get; set; }
        public string cDescHipotesis { get; set; }
        public bool? bHoraSuenio { get; set; }
        public bool? bPresenciaPC { get; set; }
    }
    public class SIMS_EjecucionSIAlertamiento_Crear_Response_DTO
    {
        public string cDescHipotesis { get; set; }
    }
    public class SIMS_AlarmasOOAD_Leer_Response_DTO
    {
        public int? iCveAlarma { get; set; }
        public string cCveDelegacion { get; set; }
        public int? iAlarmaProgramacionesMes { get; set; }
        public int? iAlarmaIncompletosPeriodo { get; set; }
    }
    public class SIMS_DatosSimulacro_Crear_Response_DTO
    {
        public int? iAlarmaIncompletosPeriodo { get; set; }
    }
    public class SIMS_EjecucionEquipoInstalado_Senalizado_Leer_Response_DTO
    {
        public int? iCveSIMS_EjecucionEquipoInstalado_Senalizado { get; set; }
        public int? iCveSIMS_General { get; set; }
        public int? iCveSIMS_CatEquipoUtlizado { get; set; }
        public bool? bInstalados { get; set; }
        public bool? bSenalizados { get; set; }
    }
    public class SIMS_EjecucionSIAlertamiento_Leer_Response_DTO
    {
        public int? iCveSIMS_EjecucionSIAlertamiento { get; set; }
        public int? iCveSIMS_CatSIAlertamiento { get; set; }
        public int? iCveSIMS_General { get; set; }
        public bool? bValor { get; set; }
    }
    public class SIMS_Eliminar_Registro_Response_DTO
    {
        public bool? bValor { get; set; }
    }
}

