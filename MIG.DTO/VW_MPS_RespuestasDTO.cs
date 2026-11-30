using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VW_MPS_RespuestasDTO
{
    public int iCveRegistroRespuesta { get; set; }

    public int iCveUnica { get; set; }

    public int iCveVisita { get; set; }

    public int iCveCuestionario { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int? iCveSeccion { get; set; }

    public string? cSeccionNumeral { get; set; }

    public string? cSeccionTitulo { get; set; }

    public string? iNumeral { get; set; }

    public string? cPregunta { get; set; }

    public string? cPreguntaCorta { get; set; }

    public int? iRespuesta { get; set; }

    public string? cDescRespuesta { get; set; }

    public int? iValorRespuesta { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }
}
