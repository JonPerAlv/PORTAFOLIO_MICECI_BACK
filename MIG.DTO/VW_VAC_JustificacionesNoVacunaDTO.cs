using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_VAC_JustificacionesNoVacunaDTO
{
    public int iCveJustificacion { get; set; }

    public int iCvePersona { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string cNombreCompleto { get; set; } = null!;

    public int iCveEnfermedad { get; set; }

    public string? cDescEnfermedad { get; set; }

    public int iCveMotivo { get; set; }

    public string? cMotivo { get; set; }

    public string? cMotivoOtro { get; set; }

    public DateTime dFechaRegistro { get; set; }
}
