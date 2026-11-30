using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_CECIP_ProyectoResumenDTO
{
    public int iCveProyecto { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cUnidad { get; set; }

    public string? cMP { get; set; }

    public int? iCapacidad { get; set; }

    public double? fSuperficie { get; set; }

    public double? fLatitud { get; set; }

    public double? fLongitud { get; set; }

    public int iCveEstatusProyecto { get; set; }

    public string? cEstatusProyecto { get; set; }

    public int? iCveTipoPropiedad { get; set; }

    public string? cTipoPropiedad { get; set; }

    public int? iCveTipoCECI { get; set; }

    public string? cTipoCECI { get; set; }

    public int? iCveTipoDonante { get; set; }

    public string? cTipoDonante { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaInicioProyecto { get; set; }

    public DateTime? dFechaInicioProbableObra { get; set; }

    public decimal fPorcentajeAvance { get; set; }
}
