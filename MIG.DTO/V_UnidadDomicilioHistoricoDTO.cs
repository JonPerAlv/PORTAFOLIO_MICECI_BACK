using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class V_UnidadDomicilioHistoricoDTO
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public string? cNombreGuarderia { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public bool bActivo { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public int? iCveEntidadFederativa { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public string? cCalle { get; set; }

    public string? cNumeroExterior { get; set; }

    public string? cColonia { get; set; }

    public string? cCodigoPostal { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public string? cNumeroTelefonico { get; set; }
}
