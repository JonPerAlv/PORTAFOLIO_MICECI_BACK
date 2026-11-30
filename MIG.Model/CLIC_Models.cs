using System;
using System.Collections.Generic;

namespace MIG.Model
{
    public class CLIC_CuestionarioVersion
    {
        public int iCveCuestionarioVersion { get; set; }
        public string cVersion { get; set; } = null!;
        public string cNombre { get; set; } = null!;
        public string? cDescripcion { get; set; }
        public bool bEsVigente { get; set; }
        public bool bEstaBloqueada { get; set; }
        public DateTime dFechaCreacion { get; set; }
        public int? iCveUsuarioCreacion { get; set; }
    }

    public class CLIC_Bloque
    {
        public int iCveBloque { get; set; }
        public int iCveCuestionarioVersion { get; set; }
        public int iOrden { get; set; }
        public string cNombreBloque { get; set; } = null!;
        public string? cDescripcion { get; set; }
        public decimal nPonderacion { get; set; }
    }

    public class CLIC_APIC
    {
        public int iCveAPIC { get; set; }
        public int iCveBloque { get; set; }
        public int iNumeroAPIC { get; set; }
        public string cNombreAPIC { get; set; } = null!;
        public string? cObjetivo { get; set; }
    }

    public class CLIC_Item
    {
        public int iCveItem { get; set; }
        public int iCveAPIC { get; set; }
        public int iNumeroItem { get; set; }
        public string cDescripcionItem { get; set; } = null!;
        public bool bActivo { get; set; }
    }

    public class CLIC_NivelMadurez
    {
        public int iCveNivelMadurez { get; set; }
        public int iCveItem { get; set; }
        public int iNivel { get; set; } // 1=Inicial, 2=Intermedio, 3=Logrado
        public string cEtiquetaNivel { get; set; } = null!;
        public string cPautaObservacion { get; set; } = null!;
        public decimal nPuntaje { get; set; } // 0.33, 0.66, 1.00
    }

    public class CLIC_PeriodoCaptura
    {
        public int iCvePeriodo { get; set; }
        public string cCodigoPeriodo { get; set; } = null!;
        public string cNombrePeriodo { get; set; } = null!;
        public int iCveCuestionarioVersion { get; set; }
        public bool bAplicaTodasGuarderias { get; set; }
        public DateTime dFechaInicio { get; set; }
        public DateTime dFechaLimiteValidacionPlantilla { get; set; }
        public DateTime dFechaFinCaptura { get; set; }
        public DateTime? dFechaCierreExtemporaneo { get; set; }
        public int iCveEstatusPeriodo { get; set; } // 1=Programado, 2=Abierto, 3=Cerrado
        public string? cObservaciones { get; set; }
        public DateTime dFechaCreacion { get; set; }
        public int? iCveUsuarioCreacion { get; set; }
    }

    public class CLIC_PeriodoGuarderia
    {
        public int iCvePeriodoGuarderia { get; set; }
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public DateTime dFechaAsignacion { get; set; }
    }

    public class CLIC_PeriodoBitacoraEvento
    {
        public int iCveBitacoraPeriodo { get; set; }
        public int iCvePeriodo { get; set; }
        public string cTipoEvento { get; set; } = null!;
        public DateTime dFechaEvento { get; set; }
        public int? iCveUsuario { get; set; }
        public string cMotivoJustificacion { get; set; } = null!;
    }

    public class CLIC_ValidacionPlantilla
    {
        public int iCveValidacionPlantilla { get; set; }
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public bool bPlantillaConfirmada { get; set; }
        public int iTotalPersonalConfirmado { get; set; }
        public string? cComentarios { get; set; }
        public DateTime dFechaValidacion { get; set; }
        public int? iCveUsuarioValidador { get; set; }
        public string? cIpAddress { get; set; }
    }

    public class CLIC_ValidacionPlantillaDetalle
    {
        public int iCveValidacionDetalle { get; set; }
        public int iCveValidacionPlantilla { get; set; }
        public int iCveRegistroPersonalUnidad { get; set; }
        public int iCveRegistroPersona { get; set; }
        public string cCURP_Snapshot { get; set; } = null!;
        public string cNombreCompleto_Snapshot { get; set; } = null!;
        public string? cDescPuesto_Snapshot { get; set; }
        public bool bEsAnexoExtemporaneo { get; set; }
        public DateTime? dFechaAnexo { get; set; }
        public string? cMotivoAnexo { get; set; }
        public bool bBajaPosteriorEnPeriodo { get; set; }
        public DateTime? dFechaBajaPosterior { get; set; }
        public string? cMotivoBajaPosterior { get; set; }
    }

    public class CLIC_EvaluacionEncabezado
    {
        public int iCveEvaluacion { get; set; }
        public int iCvePeriodo { get; set; }
        public int iCveUnica { get; set; }
        public int iCveValidacionDetalle { get; set; }
        public int? iCveUsuarioCuenta { get; set; }
        public string? cNombreEvaluador { get; set; }
        public string? cRolEvaluador { get; set; }
        public DateTime dFechaEvaluacion { get; set; }
        public int iCveEstatusEvaluacion { get; set; } // 1=Borrador, 2=Finalizada y Enviada, 3=Reabierta por NC
        public int iNumeroVersionEnvio { get; set; }
        public decimal? nAvanceBloque1 { get; set; }
        public decimal? nAvanceBloque2 { get; set; }
        public decimal? nAvanceBloque3 { get; set; }
        public decimal? nAvanceBloque4 { get; set; }
        public decimal? nCalificacionGeneral { get; set; }
        public string? cBandasMadurez { get; set; }
        public bool bCapturaManualNC { get; set; }
        public int? iCveUsuarioCapturaNC { get; set; }
        public string? cMotivoCapturaManual { get; set; }
        public string? cObservacionesGenerales { get; set; }
        public DateTime? dFechaFinalizacion { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public DateTime dFechaActualizacion { get; set; }
    }

    public class CLIC_EvaluacionDetalle
    {
        public int iCveEvaluacionDetalle { get; set; }
        public int iCveEvaluacion { get; set; }
        public int iCveItem { get; set; }
        public int iCveNivelMadurezSeleccionado { get; set; }
        public decimal nPuntajeObtenido { get; set; }
        public string? cNotaObservacion { get; set; }
        public DateTime dFechaRespuesta { get; set; }
    }

    public class CLIC_EvaluacionHistorialEnvio
    {
        public int iCveHistorialEnvio { get; set; }
        public int iCveEvaluacion { get; set; }
        public int iNumeroVersionEnvio { get; set; }
        public DateTime dFechaEnvioOriginal { get; set; }
        public decimal? nCalificacionGeneral { get; set; }
        public string cRespuestasJson { get; set; } = null!;
        public DateTime dFechaReapertura { get; set; }
        public int? iCveUsuarioReapertura { get; set; }
        public string cMotivoReapertura { get; set; } = null!;
    }

    public class CLIC_BitacoraDesbloqueo
    {
        public int iCveBitacoraDesbloqueo { get; set; }
        public int iCveEvaluacion { get; set; }
        public DateTime dFechaDesbloqueo { get; set; }
        public int iCveUsuarioNC { get; set; }
        public string cMotivoDesbloqueo { get; set; } = null!;
        public string? cOficioSoporte { get; set; }
    }

    public class VW_CLIC_MonitoreoOOAD
    {
        public int iCvePeriodo { get; set; }
        public string cCodigoPeriodo { get; set; } = null!;
        public string cNombrePeriodo { get; set; } = null!;
        public DateTime dFechaInicio { get; set; }
        public DateTime dFechaLimiteValidacionPlantilla { get; set; }
        public DateTime dFechaFinCaptura { get; set; }
        public int iCveEstatusPeriodo { get; set; }
        public int iCveUnica { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cLocalidad { get; set; }
        public bool bPlantillaConfirmada { get; set; }
        public DateTime? dFechaConfirmacionPlantilla { get; set; }
        public int iPersonalConfirmadoEnSnapshot { get; set; }
        public int iPersonalActivoCensoVivo { get; set; }
        public int iCLICsFinalizados { get; set; }
        public int iCLICsEnProceso { get; set; }
        public double? nPorcentajeAvanceCaptura { get; set; }
        public string cSemaforoCumplimiento { get; set; } = null!;
        public decimal? nPromedioCalificacionGuarderia { get; set; }
    }
}
