using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_ReporteRptresultado_BrotesDTO
{
    public int CveBroteUnico { get; set; }

    public int BR_iCveUnica { get; set; }

    public int BR_iCveBroteGuarderia { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public string? cCveLocalidad { get; set; }

    public string? cLocalidad { get; set; }

    public string? cCveEsquema { get; set; }

    public string? cCveNumeroUnidad { get; set; }

    public string? cNombreGuarderia { get; set; }

    public int iCvePatologia { get; set; }

    public string cDescCatPatologia { get; set; } = null!;

    public string cOtraPatologia { get; set; } = null!;

    public string cCveFuenteContagio { get; set; } = null!;

    public string cDescCatFuenteContagio { get; set; } = null!;

    public string cOtraFuenteContagio { get; set; } = null!;

    public string cCveMedioNotificacionRVE { get; set; } = null!;

    public string cDescMedioNotificacionRVE { get; set; } = null!;

    public string cOtroMedioNotificacionRVE { get; set; } = null!;

    public string cFechaNotificacionUMF { get; set; } = null!;

    public string cCveMedioNotificacionDG { get; set; } = null!;

    public string cDescMedioNotificacionDG { get; set; } = null!;

    public string cOtroMedioNotificacionDG { get; set; } = null!;

    public string cFechaNotificacionDG { get; set; } = null!;

    public string cFechaInicioSintomasPrimerCaso { get; set; } = null!;

    public string cFechaInicioBrote { get; set; } = null!;

    public string? cVisitaRVE { get; set; }

    public string cFechaVisitaRVE { get; set; } = null!;

    public string? cCierreGuarderia { get; set; }

    public string cCierreGuarderiaInicio { get; set; } = null!;

    public string cCierreGuarderiaTermino { get; set; } = null!;

    public int TotalNinosConfirmados { get; set; }

    public int TotalPersonalConfirmado { get; set; }

    public string? cAislamientoSalas { get; set; }

    public string? cCierreTempSalas { get; set; }

    public string cFechaUltimoCaso { get; set; } = null!;

    public string cFechaCierreBrote { get; set; } = null!;

    public string cObservacionesAdicionales { get; set; } = null!;

    public string cCveCatEstatus { get; set; } = null!;

    public string cDescNotificacionEstatus { get; set; } = null!;

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public string FactoresSeparacion { get; set; } = null!;

    public int? F_iCveUnica { get; set; }

    public int? F_iCveBroteGuarderia { get; set; }

    public byte? F_001 { get; set; }

    public byte? F_002 { get; set; }

    public byte? F_003 { get; set; }

    public byte? F_004 { get; set; }

    public byte? F_005 { get; set; }

    public byte? F_006 { get; set; }

    public byte? F_007 { get; set; }

    public byte? F_008 { get; set; }

    public byte? F_009 { get; set; }

    public byte? F_010 { get; set; }

    public byte? F_011 { get; set; }

    public byte? F_012 { get; set; }

    public byte? F_013 { get; set; }

    public byte? F_014 { get; set; }

    public byte? F_015 { get; set; }

    public byte? F_016 { get; set; }

    public byte? F_017 { get; set; }

    public byte? F_018 { get; set; }

    public string MedGenSeparacion { get; set; } = null!;

    public int? MG_iCveUnica { get; set; }

    public int? MG_iCveBroteGuarderia { get; set; }

    public byte? MG_018 { get; set; }

    public string MedEspSeparacion { get; set; } = null!;

    public int? ME_iCveUnica { get; set; }

    public int? ME_iCveBroteGuarderia { get; set; }

    public byte? ME_019 { get; set; }

    public byte? ME_020 { get; set; }

    public byte? ME_021 { get; set; }

    public string? cCasoAislado { get; set; }
}
