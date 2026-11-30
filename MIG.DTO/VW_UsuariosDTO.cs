using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_UsuariosDTO
{
    public int iCveUsuario { get; set; }

    public string cUsuario { get; set; } = null!;

    public string? cEmail { get; set; }

    public string? cNombrePersona { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public int? iCveUnica { get; set; }

    public string? cNombreGuarderia { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public int? iCveRol { get; set; }

    public string? cDescRol { get; set; }

    public int? iCveEstatus { get; set; }

    public string? cDescEstatus { get; set; }

    public bool bActivo { get; set; }

    public bool bBloqueado { get; set; }

    public bool bDosFactores { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
}
