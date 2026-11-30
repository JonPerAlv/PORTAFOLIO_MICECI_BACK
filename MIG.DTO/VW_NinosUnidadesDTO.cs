using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_NinosUnidadesDTO
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iCveRegistroPersona { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string cNombreCompleto { get; set; } = null!;

    public bool? bPersonaActiva { get; set; }

    public int? iCveCatEstatusNino { get; set; }

    public string? cDescEstatusNino { get; set; }

    public string? cDiagnosticoIngreso { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public bool? bVigente { get; set; }
}
