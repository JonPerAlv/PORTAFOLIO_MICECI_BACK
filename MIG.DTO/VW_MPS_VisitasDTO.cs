using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_MPS_VisitasDTO
{
    public int iCveVisita { get; set; }

    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveEsquema { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iAnio { get; set; }

    public int iCveUsuario { get; set; }

    public string? cNombreSupervisor { get; set; }

    public string? cUsuarioSupervisor { get; set; }

    public DateTime dFechaProgramacion { get; set; }

    public DateTime? dFechaRealizada { get; set; }

    public bool? bReprogramada { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public double? fCalificacion { get; set; }

    public int iCveEstatusVisita { get; set; }

    public string? cDescEstatusVisita { get; set; }

    public int? iTotalPapasAsistentes { get; set; }

    public int? iTotalMamasAsistentes { get; set; }
}
