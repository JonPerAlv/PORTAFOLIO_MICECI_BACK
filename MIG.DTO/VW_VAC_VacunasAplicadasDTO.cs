using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_VAC_VacunasAplicadasDTO
{
    public int iCveVacuna { get; set; }

    public int iCvePersona { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string cNombreCompleto { get; set; } = null!;

    public int? iCveEnfermedad { get; set; }

    public string? cDescEnfermedad { get; set; }

    public int? iCveReactivo { get; set; }

    public string? cNombreReactivo { get; set; }

    public string? cDescReactivo { get; set; }

    public DateTime dFechaAplicacion { get; set; }

    public string? cObservaciones { get; set; }

    public DateTime dFechaRegistro { get; set; }
}
