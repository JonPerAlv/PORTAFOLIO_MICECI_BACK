using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_UsuarioRolDetalleDTO
{
    public int iCveUsuario { get; set; }

    public int? iCveUnica { get; set; }

    public int? iCveEstatus { get; set; }

    public int? iCveRol { get; set; }

    public string? cCveDelegacion { get; set; }

    public string cUsuario { get; set; } = null!;

    public string? cPassword { get; set; }

    public string? cEmail { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public string? cDescRol { get; set; }

    public string? cDelegacion { get; set; }
}
