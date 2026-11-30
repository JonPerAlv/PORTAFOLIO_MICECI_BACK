using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_CVMS_CalificacionesDTO
{
    public int iCveNotificacion { get; set; }

    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iCveVersion { get; set; }

    public int? iSemestre { get; set; }

    public int? iAnio { get; set; }

    public string? cDescripcionVersion { get; set; }

    public int iCveEstatusCVMS { get; set; }

    public string? cEstatus { get; set; }

    public double? fCalificacionTotal { get; set; }

    public DateTime? dFechaAplicacion { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public int iCveUsuarioRegistro { get; set; }

    public string? cNombreCapturista { get; set; }

    public int iCveUsuarioUltimaActualizacion { get; set; }

    public string? cNombreActualizador { get; set; }
}
