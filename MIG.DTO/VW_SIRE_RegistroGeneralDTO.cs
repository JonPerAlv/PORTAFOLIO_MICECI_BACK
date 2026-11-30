using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_SIRE_RegistroGeneralDTO
{
    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public string? cDescEstatusUnidad { get; set; }

    public int? iCveEstatus { get; set; }

    public string? cDescEstatusGeneral { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iTotalRegistros { get; set; }

    public int? iTotalRiesgoAlto { get; set; }
}
