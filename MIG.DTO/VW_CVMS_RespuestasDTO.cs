using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_CVMS_RespuestasDTO
{
    public int iCveRegistroRespuesta { get; set; }

    public int iCveUnica { get; set; }

    public string? cNombreGuarderia { get; set; }

    public string? cCveDelegacion { get; set; }

    public string? cDelegacion { get; set; }

    public int iCveVersion { get; set; }

    public int? iSemestre { get; set; }

    public int? iAnio { get; set; }

    public int iCveVersionPregunta { get; set; }

    public int? iCveRegistroPregunta { get; set; }

    public string? cPregunta { get; set; }

    public int? iNumeral { get; set; }

    public int? iOrden { get; set; }

    public bool? bObligatoria { get; set; }

    public int? iCveSubSeccionGeneral { get; set; }

    public int? iCveSeccion { get; set; }

    public string? cSeccionNumeral { get; set; }

    public string? cSeccionTitulo { get; set; }

    public string? cSubSeccionTitulo1 { get; set; }

    public string? cSubSeccionTitulo2 { get; set; }

    public int? iCveCatTipoRespuesta { get; set; }

    public string? cDescTipoRespuesta { get; set; }

    public int? iCveOpcionRespuesta { get; set; }

    public string? cOpcionSeleccionada { get; set; }

    public int? iValorPonderacion { get; set; }

    public string? cRespuestaAbierta { get; set; }

    public int? iRespuestaNumerica { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }
}
