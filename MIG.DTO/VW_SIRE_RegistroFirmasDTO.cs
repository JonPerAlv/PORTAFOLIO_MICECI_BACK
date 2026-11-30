using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_SIRE_RegistroFirmasDTO
{
    public int iCveRegistroFirma { get; set; }

    public int iCveUnica { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iCveRegistro { get; set; }

    public int iCvePersonaFirma { get; set; }

    public string? cCURP { get; set; }

    public string? cPrimerApellido { get; set; }

    public string? cSegundoApellido { get; set; }

    public string? cNombre { get; set; }

    public string cNombrePersonaFirma { get; set; } = null!;

    public int? iCveEstatus { get; set; }

    public string? cDescEstatusRegistro { get; set; }

    public int? iCveEstatusFirma { get; set; }

    public string? cDescEstatusFirma { get; set; }

    public int? iCveTipoRegistroRiesgo { get; set; }

    public string? cDescTipoRegistroRiesgo { get; set; }

    public int? iCvePeriodo { get; set; }

    public DateTime? dFechaInicioPeriodo { get; set; }

    public DateTime? dFechaFinPeriodo { get; set; }

    public DateTime? dFechaExtension { get; set; }

    public int? iNumFirmaGuard { get; set; }

    public string? cDescripcionLocal { get; set; }

    public DateTime? dFechaIdentificacion { get; set; }

    public DateTime? dFechaFirma { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
}
