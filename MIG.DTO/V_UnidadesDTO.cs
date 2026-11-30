using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_UnidadesDTO
{
    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveEsquema { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cCveTurno { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int? iCveEstatusUnidad { get; set; }

    public DateTime? dFechaInicioOperacion { get; set; }

    public DateTime? dFechaFinOperacion { get; set; }

    public string? cRazonSocial { get; set; }
}
