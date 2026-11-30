using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_UnidadesDomicilioDTO
{
    public int iCveUnica { get; set; }

    public string? cNombreGuarderia { get; set; }

    public string? cRazonSocial { get; set; }

    public string? cCalle { get; set; }

    public string? cNumeroExterior { get; set; }

    public string? cColonia { get; set; }

    public string? cCodigoPostal { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public string? cNumeroTelefonico { get; set; }

    public string? cDescEntidadFederativa { get; set; }

    public string? cDomicilioCompleto { get; set; }
}
