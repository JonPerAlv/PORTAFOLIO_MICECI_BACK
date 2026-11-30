using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_PredioDTO
{
    public int iCvePredio { get; set; }

    public string? cClavePredio { get; set; }

    public string? cPropietario { get; set; }

    public string? cDireccion { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public string? cContacto { get; set; }

    public string? cTelefono { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cUnidad { get; set; }

    public int? iCapacidad { get; set; }

    public double? fSuperficie { get; set; }

    public double? fSuperficieConstruccion { get; set; }

    public string? cEFE_KEY { get; set; }

    public string? cMUN_KEY { get; set; }

    public string? cLOC_KEY { get; set; }

    public string? cMedioIngreso { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public bool? bActivo { get; set; }

    public int? iCveEstatusPredio { get; set; }
}
