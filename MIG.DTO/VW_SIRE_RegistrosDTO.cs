using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_SIRE_RegistrosDTO
{
    public int iCveRegistro { get; set; }

    public int? iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int? iCveCatTipoRiesgo { get; set; }

    public string? cDescTipoRiesgo { get; set; }

    public string? cImagenTipoRiesgo { get; set; }

    public bool? bRiesgoAlto { get; set; }

    public string? cDescripcionRiesgo { get; set; }

    public string? cLatitud { get; set; }

    public string? cLongitud { get; set; }

    public double? fDistanciaGuarderia { get; set; }

    public double? fDistanciaReal { get; set; }

    public int? iCveEstatus { get; set; }

    public string? cDescEstatus { get; set; }

    public DateTime? dFechaIdentificacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
}
