using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_SIMS_GeneralDTO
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

    public DateTime? dFechaRegistro { get; set; }

    public int? iEjecucion { get; set; }

    public DateTime? dFechaReprogramacion { get; set; }
}
