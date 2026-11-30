using System;
using System.Collections.Generic;

namespace MIG.DTO
{
    // ==========================================
    // CUESTIONARIO Y VERSIONAMIENTO
    // ==========================================
    public class CLIC_CuestionarioVersionDTO
    {
        public int iCveCuestionarioVersion { get; set; }
        public string cVersion { get; set; } = null!;
        public string cNombre { get; set; } = null!;
        public string? cDescripcion { get; set; }
        public bool bEsVigente { get; set; }
        public bool bEstaBloqueada { get; set; }
        public DateTime dFechaCreacion { get; set; }
        public int iTotalPeriodosAsociados { get; set; }
        public List<CLIC_BloqueDTO> Bloques { get; set; } = new();
    }

    public class CLIC_BloqueDTO
    {
        public int iCveBloque { get; set; }
        public int iCveCuestionarioVersion { get; set; }
        public int iOrden { get; set; }
        public string cNombreBloque { get; set; } = null!;
        public string? cDescripcion { get; set; }
        public decimal nPonderacion { get; set; }
        public List<CLIC_APICDTO> APICs { get; set; } = new();
    }

    public class CLIC_APICDTO
    {
        public int iCveAPIC { get; set; }
        public int iCveBloque { get; set; }
        public int iNumeroAPIC { get; set; }
        public string cNombreAPIC { get; set; } = null!;
        public string? cObjetivo { get; set; }
        public List<CLIC_ItemDTO> Items { get; set; } = new();
    }

    public class CLIC_ItemDTO
    {
        public int iCveItem { get; set; }
        public int iCveAPIC { get; set; }
        public int iNumeroItem { get; set; }
        public string cDescripcionItem { get; set; } = null!;
        public bool bActivo { get; set; }
        public List<CLIC_NivelMadurezDTO> Niveles { get; set; } = new();
    }

    public class CLIC_NivelMadurezDTO
    {
        public int iCveNivelMadurez { get; set; }
        public int iCveItem { get; set; }
        public int iNivel { get; set; }
        public string cEtiquetaNivel { get; set; } = null!;
        public string cPautaObservacion { get; set; } = null!;
        public decimal nPuntaje { get; set; } // 0.33, 0.66, 1.00
    }

    // ==========================================
    // PERIODOS
    // ==========================================
    public class CLIC_PeriodoCapturaDTO
    {
        public int iCvePeriodo { get; set; }
        public string cCodigoPeriodo { get; set; } = null!;
        public string cNombrePeriodo { get; set; } = null!;
        public int iCveCuestionarioVersion { get; set; }
        public string? cVersionCuestionario { get; set; }
        public bool bAplicaTodasGuarderias { get; set; }
        public DateTime dFechaInicio { get; set; }
        public DateTime dFechaLimiteValidacionPlantilla { get; set; }
        public DateTime dFechaFinCaptura { get; set; }
        public DateTime? dFechaCierreExtemporaneo { get; set; }
        public int iCveEstatusPeriodo { get; set; } // 1=Programado, 2=Abierto, 3=Cerrado
        public string? cDescEstatusPeriodo { get; set; }
        public string? cObservaciones { get; set; }
        public int iDiasRestantesCaptura { get; set; }
        public int iDiasRestantesPlantilla { get; set; }
        public bool bPlantillaVencida { get; set; }
        public bool bCapturaVencida { get; set; }
    }

    public class CLIC_ProgramarPeriodo_DTO
    {
        public string cCodigoPeriodo { get; set; } = null!;
        public string cNombrePeriodo { get; set; } = null!;
        public int iCveCuestionarioVersion { get; set; }
        public bool bAplicaTodasGuarderias { get; set; }
        public List<int>? ListaUnidadesSeleccionadas { get; set; }
        public DateTime dFechaInicio { get; set; }
        public DateTime dFechaLimiteValidacionPlantilla { get; set; }
        public DateTime dFechaFinCaptura { get; set; }
        public string? cObservaciones { get; set; }
    }

    public class CLIC_ProrrogaPeriodo_DTO
    {
        public int iCvePeriodo { get; set; }
        public string cTipoProrroga { get; set; } = null!; // PRORROGA_PLANTILLA o PRORROGA_CAPTURA
        public DateTime dNuevaFechaLimite { get; set; }
        public string cMotivoJustificacion { get; set; } = null!;
    }

    // ==========================================
    // PLANTILLA Y VALIDACIÓN
    // ==========================================
    public class CLIC_GuarderiaPlantillaEstatusDTO
    {
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public bool bPlantillaConfirmada { get; set; }
        public DateTime? dFechaConfirmacion { get; set; }
        public int iTotalPersonalConfirmado { get; set; }
        public List<CLIC_ValidacionPlantillaDetalleDTO> Colaboradores { get; set; } = new();
    }

    public class CLIC_ValidacionPlantillaDetalleDTO
    {
        public int iCveValidacionDetalle { get; set; }
        public int iCveValidacionPlantilla { get; set; }
        public int iCveRegistroPersonalUnidad { get; set; }
        public int iCveRegistroPersona { get; set; }
        public string cCURP { get; set; } = null!;
        public string cNombreCompleto { get; set; } = null!;
        public string? cDescPuesto { get; set; }
        public bool bEsAnexoExtemporaneo { get; set; }
        public string? cMotivoAnexo { get; set; }
        public bool bBajaPosteriorEnPeriodo { get; set; }
        public string? cMotivoBajaPosterior { get; set; }
        
        // Estatus de la evaluación de este colaborador en este periodo
        public int? iCveEvaluacion { get; set; }
        public int iCveEstatusEvaluacion { get; set; } // 0=Sin iniciar, 1=Borrador, 2=Finalizada, 3=Reabierta
        public string cDescEstatusEvaluacion { get; set; } = "Sin iniciar";
        public decimal? nCalificacionGeneral { get; set; }
        public string? cBandasMadurez { get; set; }
        public DateTime? dFechaFinalizacion { get; set; }
    }

    public class CLIC_ConfirmarPlantilla_DTO
    {
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public string? cComentarios { get; set; }
    }

    public class CLIC_AnexarPersonal_DTO
    {
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public int iCveRegistroPersonalUnidad { get; set; }
        public string cMotivoAnexo { get; set; } = null!;
    }

    public class CLIC_RegistrarBajaPosterior_DTO
    {
        public int iCveValidacionDetalle { get; set; }
        public string cMotivoBajaPosterior { get; set; } = null!;
    }

    // ==========================================
    // EVALUACIÓN CLIC Y CAPTURA
    // ==========================================
    public class CLIC_EvaluacionDTO
    {
        public int iCveEvaluacion { get; set; }
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public int iCveValidacionDetalle { get; set; }
        public string cCURP_PersonaEvaluada { get; set; } = null!;
        public string cNombrePersonaEvaluada { get; set; } = null!;
        public string? cDescPuesto { get; set; }
        public int? iCveUsuarioCuenta { get; set; }
        public string? cNombreEvaluador { get; set; }
        public string? cRolEvaluador { get; set; }
        public DateTime dFechaEvaluacion { get; set; }
        public int iCveEstatusEvaluacion { get; set; }
        public int iNumeroVersionEnvio { get; set; }
        public decimal? nAvanceBloque1 { get; set; }
        public decimal? nAvanceBloque2 { get; set; }
        public decimal? nAvanceBloque3 { get; set; }
        public decimal? nAvanceBloque4 { get; set; }
        public decimal? nCalificacionGeneral { get; set; }
        public string? cBandasMadurez { get; set; }
        public bool bCapturaManualNC { get; set; }
        public string? cMotivoCapturaManual { get; set; }
        public string? cObservacionesGenerales { get; set; }
        public DateTime? dFechaFinalizacion { get; set; }
        public List<CLIC_RespuestaItemDTO> Respuestas { get; set; } = new();
    }

    public class CLIC_RespuestaItemDTO
    {
        public int iCveItem { get; set; }
        public int iCveNivelMadurezSeleccionado { get; set; }
        public decimal nPuntajeObtenido { get; set; }
        public string? cNotaObservacion { get; set; }
    }

    public class CLIC_GuardarEvaluacion_DTO
    {
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public int iCveValidacionDetalle { get; set; }
        public string? cNombreEvaluador { get; set; }
        public string? cRolEvaluador { get; set; }
        public DateTime dFechaEvaluacion { get; set; }
        public string? cObservacionesGenerales { get; set; }
        public List<CLIC_RespuestaItemDTO> Respuestas { get; set; } = new();
        public bool bFinalizarYEnviar { get; set; } // true = Sella e inmutabiliza
    }

    public class CLIC_DesbloquearEvaluacion_DTO
    {
        public int iCveEvaluacion { get; set; }
        public string cMotivoDesbloqueo { get; set; } = null!;
        public string? cOficioSoporte { get; set; }
    }

    public class CLIC_CapturaManualNC_DTO
    {
        public CLIC_GuardarEvaluacion_DTO Evaluacion { get; set; } = new();
        public string cMotivoCapturaManual { get; set; } = null!;
        public string? cOficioRespaldo { get; set; }
    }

    // ==========================================
    // CÉDULA IMPRIMIBLE CON FIRMA AUTÓGRAFA
    // ==========================================
    public class CLIC_CedulaImpresionDTO
    {
        public int iCveEvaluacion { get; set; }
        public string cFolio { get; set; } = null!;
        public string cPeriodo { get; set; } = null!;
        public string cVersion { get; set; } = null!;
        public DateTime dFechaEvaluacion { get; set; }
        public string cNumeroUnidad { get; set; } = null!;
        public string cNombreGuarderia { get; set; } = null!;
        public string cDelegacion { get; set; } = null!;
        public string cLocalidad { get; set; } = null!;
        public string cNombreColaborador { get; set; } = null!;
        public string cCURP { get; set; } = null!;
        public string cPuesto { get; set; } = null!;
        public string cNombreEvaluador { get; set; } = null!;
        public string cRolEvaluador { get; set; } = null!;
        public decimal nAvanceBloque1 { get; set; }
        public decimal nAvanceBloque2 { get; set; }
        public decimal nAvanceBloque3 { get; set; }
        public decimal nAvanceBloque4 { get; set; }
        public decimal nCalificacionGeneral { get; set; }
        public string cBandasMadurez { get; set; } = null!;
        public int iTotalItems { get; set; }
        public int iTotalIniciales { get; set; }
        public int iTotalIntermedios { get; set; }
        public int iTotalLogrados { get; set; }
        public List<CLIC_CedulaItemDetalleDTO> DetalleItems { get; set; } = new();
    }

    public class CLIC_CedulaItemDetalleDTO
    {
        public int iNumeroItem { get; set; }
        public string cBloque { get; set; } = null!;
        public string cAPIC { get; set; } = null!;
        public string cItem { get; set; } = null!;
        public string cNivelAlcanzado { get; set; } = null!;
        public decimal nPuntaje { get; set; }
        public string cPautaObservacion { get; set; } = null!;
        public string? cNotaObservacion { get; set; }
    }

    // ==========================================
    // MONITOREO OOAD Y NIVEL CENTRAL
    // ==========================================
    public class CLIC_OOADResumenCumplimientoDTO
    {
        public string cCveDelegacion { get; set; } = null!;
        public string cDelegacion { get; set; } = null!;
        public int iCvePeriodo { get; set; }
        public string cNombrePeriodo { get; set; } = null!;
        public int iTotalGuarderias { get; set; }
        public int iGuarderiasPlantillaConfirmada { get; set; }
        public int iGuarderiasPlantillaPendiente { get; set; }
        public double nPorcentajePlantillasConfirmadas { get; set; }
        public int iTotalPersonalProgramado { get; set; }
        public int iTotalPersonalConfirmado { get; set; }
        public int iTotalPersonalCenso { get; set; }
        public int iTotalCLICsFinalizados { get; set; }
        public double nPorcentajeAvanceCaptura { get; set; }
        public int iDiasRestantesPlantilla { get; set; }
        public int iDiasRestantesCaptura { get; set; }
        public List<CLIC_OOADGuarderiaFilaDTO> Guarderias { get; set; } = new();
    }

    public class CLIC_OOADGuarderiaFilaDTO
    {
        public int iCveUnica { get; set; }
        public string cCveNumeroUnidad { get; set; } = null!;
        public string cNombreGuarderia { get; set; } = null!;
        public string cLocalidad { get; set; } = null!;
        public string? cDelegacion { get; set; }
        public bool bPlantillaConfirmada { get; set; }
        public DateTime? dFechaConfirmacionPlantilla { get; set; }
        public int iPersonalConfirmado { get; set; }
        public int iPersonalCensoVivo { get; set; }
        public int iPersonalActivoCensoVivo { get; set; }
        public int iCLICsFinalizados { get; set; }
        public int iCLICsEnProceso { get; set; }
        public double? nPorcentajeAvanceCaptura { get; set; }
        public string cSemaforoCumplimiento { get; set; } = null!;
        public decimal? nPromedioCalificacion { get; set; }
    }

    public class CLIC_NCTableroNacionalDTO
    {
        public int iCvePeriodo { get; set; }
        public string cCodigoPeriodo { get; set; } = null!;
        public string cNombrePeriodo { get; set; } = null!;
        public int iTotalGuarderiasPais { get; set; }
        public int iTotalPlantillasConfirmadasPais { get; set; }
        public double nPorcentajePlantillasPais { get; set; }
        public int iTotalPersonalCensoPais { get; set; }
        public int iTotalCLICsFinalizadosPais { get; set; }
        public double nPorcentajeCLICsPais { get; set; }
        public int iTotalCapturasManualesNCPais { get; set; }
        public List<CLIC_NCOmparativoDelegacionDTO> Delegaciones { get; set; } = new();
    }

    public class CLIC_NCOmparativoDelegacionDTO
    {
        public string cCveDelegacion { get; set; } = null!;
        public string cDelegacion { get; set; } = null!;
        public int iTotalGuarderias { get; set; }
        public int iPlantillasConfirmadas { get; set; }
        public double nPorcentajePlantilla { get; set; }
        public int iPersonalCenso { get; set; }
        public int iCLICsFinalizados { get; set; }
        public double nPorcentajeAvance { get; set; }
        public string cSemaforoDelegacion { get; set; } = null!;
    }

    public class CLIC_ClonarVersion_DTO
    {
        public int iCveVersionOrigen { get; set; }
        public string cVersion { get; set; } = null!;
        public string cNombre { get; set; } = null!;
        public string? cDescripcion { get; set; }
    }

    public class CLIC_ActualizarEscalaGlobal_DTO
    {
        public int iCveVersion { get; set; }
        public decimal nPuntajeInicial { get; set; }
        public decimal nPuntajeIntermedio { get; set; }
        public decimal nPuntajeLogrado { get; set; }
    }

    public class CLIC_ActualizarPautaItem_DTO
    {
        public int iCveNivelMadurez { get; set; }
        public string cPautaObservacion { get; set; } = null!;
        public decimal nPuntaje { get; set; }
    }

    // ==========================================
    // EXTENSIONES NIVEL CENTRAL (CONSULTA, OBSERVACIONES, EDICIÓN REACTIVOS)
    // ==========================================
    public class CLIC_NC_Observacion_DTO
    {
        public int iCveEvaluacion { get; set; }
        public int iCveUsuarioNC { get; set; }
        public string cObservacionesNC { get; set; } = null!;
    }

    public class CLIC_NC_EliminarEvaluacion_DTO
    {
        public int iCveEvaluacion { get; set; }
        public int iCveUsuarioNC { get; set; }
        public string cMotivoEliminacion { get; set; } = null!;
    }

    public class CLIC_NC_PersonalEvaluaciones_Filtro_DTO
    {
        public int iCvePeriodo { get; set; }
        public string? cTextoBusqueda { get; set; }
        public string? cCveDelegacion { get; set; }
        public int? iCveEstatusEvaluacion { get; set; } // 1: Borrador, 2: Finalizada, 0: Pendiente, null: Todos
        public int iTop { get; set; } = 500;
    }

    public class CLIC_NC_PersonalEvaluacion_Item_DTO
    {
        public int iCveValidacionDetalle { get; set; }
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cLocalidad { get; set; }
        public string? cCURP { get; set; }
        public string? cPrimerApellido { get; set; }
        public string? cSegundoApellido { get; set; }
        public string? cNombre { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cDescPuesto { get; set; }
        public bool bEsAnexoExtemporaneo { get; set; }
        public bool bBajaPosterior { get; set; }
        public string? cMotivoAnexo { get; set; }
        public string? cMotivoBajaPosterior { get; set; }
        public int? iCveEvaluacion { get; set; }
        public int iCveEstatusEvaluacion { get; set; }
        public string? cDescEstatusEvaluacion { get; set; }
        public DateTime? dFechaEvaluacion { get; set; }
        public decimal? nCalificacionGeneral { get; set; }
        public string? cBandasMadurez { get; set; }
        public string? cNombreEvaluador { get; set; }
        public string? cObservacionesGenerales { get; set; }
        public string? cObservacionesNC { get; set; }
        public DateTime? dFechaObservacionNC { get; set; }
        public bool? bCapturaManualNC { get; set; }
        public DateTime? dFechaConfirmacionPlantilla { get; set; }
    }

    public class CLIC_NC_ActualizarItem_DTO
    {
        public int iCveItem { get; set; }
        public string cDescripcionItem { get; set; } = null!;
    }

    public class CLIC_NC_ActualizarAPIC_DTO
    {
        public int iCveAPIC { get; set; }
        public string cNombreAPIC { get; set; } = null!;
    }

    public class CLIC_NC_CrearItem_DTO
    {
        public int iCveAPIC { get; set; }
        public string cDescripcionItem { get; set; } = null!;
        public string? cPautaInicial { get; set; }
        public string? cPautaIntermedio { get; set; }
        public string? cPautaLogrado { get; set; }
    }

    public class CLIC_SabanaInformacion_Item_DTO
    {
        public int iCvePeriodo { get; set; }
        public string? cCodigoPeriodo { get; set; }
        public string? cNombrePeriodo { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public int iCveUnica { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cLocalidad { get; set; }
        public int iCveValidacionDetalle { get; set; }
        public string? cCURP { get; set; }
        public string? cNombreCompleto { get; set; }
        public string? cDescPuesto { get; set; }
        public bool bEsAnexoExtemporaneo { get; set; }
        public bool bBajaPosterior { get; set; }
        public string? cMotivoBajaPosterior { get; set; }
        public int? iCveEvaluacion { get; set; }
        public int iCveEstatusEvaluacion { get; set; }
        public string? cDescEstatusEvaluacion { get; set; }
        public decimal? nCalificacionGeneral { get; set; }
        public string? cBandasMadurez { get; set; }
        public decimal? nAvanceBloque1 { get; set; }
        public decimal? nAvanceBloque2 { get; set; }
        public decimal? nAvanceBloque3 { get; set; }
        public decimal? nAvanceBloque4 { get; set; }
        public DateTime? dFechaEvaluacion { get; set; }
        public DateTime? dFechaFinalizacion { get; set; }
        public bool? bCapturaManualNC { get; set; }
        public string? cObservacionesGenerales { get; set; }
    }

    public class CLIC_FichaSeguimientoDTO
    {
        public int iCveFichaSeguimiento { get; set; }
        public int iCveEvaluacion { get; set; }
        public int iNumeroCiclo { get; set; } = 1;
        public DateTime dFechaSeguimiento { get; set; } = DateTime.UtcNow;
        public string? cNombreMentora { get; set; }
        public string? cObservacionesGenerales { get; set; }
        public bool bActivo { get; set; } = true;
        public DateTime dFechaRegistro { get; set; } = DateTime.UtcNow;
        public DateTime dFechaActualizacion { get; set; } = DateTime.UtcNow;
        public int? iCveUsuario { get; set; }
        public int iTotalAPICsConCiclo { get; set; }
        public List<CLIC_FichaSeguimientoDetalleDTO> Detalles { get; set; } = new();
    }

    public class CLIC_FichaSeguimientoDetalleDTO
    {
        public int iCveFichaSeguimientoDetalle { get; set; }
        public int iCveFichaSeguimiento { get; set; }
        public int iCveAPIC { get; set; }
        public int iNumeroAPIC { get; set; }
        public string? cNombreAPIC { get; set; }
        public bool bConCiclo { get; set; }
        public string? cItemsNivelInicialIntermedio { get; set; }
        public string? cEstrategiaImplementacion { get; set; }
        public DateTime? dFechaRegistro { get; set; }
    }

    public class CLIC_FichaSeguimientoGuardar_DTO
    {
        public int iCveFichaSeguimiento { get; set; }
        public int iCveEvaluacion { get; set; }
        public int iNumeroCiclo { get; set; } = 1;
        public DateTime? dFechaSeguimiento { get; set; }
        public string? cNombreMentora { get; set; }
        public string? cObservacionesGenerales { get; set; }
        public List<CLIC_FichaSeguimientoDetalleDTO> Detalles { get; set; } = new();
    }

    public class CLIC_PersonaHistorialEvaluacionDTO
    {
        public int iCveEvaluacion { get; set; }
        public int iCvePeriodo { get; set; }
        public string? cNombrePeriodo { get; set; }
        public string? cCodigoPeriodo { get; set; }
        public int iCveUnica { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cNombrePersona { get; set; }
        public string? cDescPuesto { get; set; }
        public DateTime? dFechaEvaluacion { get; set; }
        public DateTime? dFechaFinalizacion { get; set; }
        public decimal? nCalificacionGeneral { get; set; }
        public string? cBandasMadurez { get; set; }
        public decimal? nAvanceBloque1 { get; set; }
        public decimal? nAvanceBloque2 { get; set; }
        public decimal? nAvanceBloque3 { get; set; }
        public decimal? nAvanceBloque4 { get; set; }
        public string? cNombreEvaluador { get; set; }
        public string? cRolEvaluador { get; set; }
        public int iCveEstatusEvaluacion { get; set; }
        public string? cDescEstatusEvaluacion { get; set; }
        public int iTotalFichasSeguimiento { get; set; }
    }
}
