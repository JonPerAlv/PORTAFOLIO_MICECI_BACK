using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_BR_BrotesResumenDTO
{
    public int iCveBroteGeneral { get; set; }

    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveEsquema { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iCvePatologia { get; set; }

    public string? cPatologia { get; set; }

    public DateTime? dFechaInicioBrote { get; set; }

    public int? iCveCatEstatus { get; set; }

    public string? cEstatus { get; set; }

    public bool? bCierreGuarderia { get; set; }

    public DateTime? dFechaCierreBrote { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public int? iTotalCasos { get; set; }
}
