using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_SIMS_SimulacrosDTO
{
    public int iCveSIMS_General { get; set; }

    public int? iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveEsquema { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public DateTime? dFechaSimulacro { get; set; }

    public int? iPoblacionFija { get; set; }

    public int? iPoblacionFlotante { get; set; }

    public int? iNiveles { get; set; }

    public bool? bElevadores { get; set; }

    public bool? bEscalerasdeEmergencia { get; set; }

    public bool? bSalidasdeEmergencia { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iEjecucion { get; set; }

    public DateTime? dFechaReprogramacion { get; set; }

    public string? cMotivoSinSimulacro { get; set; }

    public int? iCveSIMS_Ejecucion { get; set; }

    public string? cDuracionTotal { get; set; }

    public string? cHoraInicio { get; set; }

    public string? cHoraTermino { get; set; }

    public string? cTiempoEvacuacion { get; set; }

    public bool? bPresenciaPC { get; set; }

    public bool? bPrevioAviso { get; set; }

    public int? iCveSIMS_EvaluacionGeneral { get; set; }

    public string? cEvaluacionGeneral { get; set; }

    public int? iValorEvaluacion { get; set; }

    public string? cCalificacionEvaluacion { get; set; }
}
