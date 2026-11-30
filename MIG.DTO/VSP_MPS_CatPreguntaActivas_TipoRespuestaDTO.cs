using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VSP_MPS_CatPreguntaActivas_TipoRespuestaDTO
{
    public int? iCvePreguntaActiva { get; set; }
    public int? iCveCuestionario { get; set; }
    public int? iCveRegistroPregunta { get; set; }
    public int? iCveSeccion { get; set; }
    public string? cSeccionNumeral { get; set; }
    public string? cSeccionTitulo { get; set; }
    public string? cPregunta { get; set; }
    public string? cNota1 { get; set; }
    public string? cNota2 { get; set; }
    public string? iNumeral { get; set; }
    public bool? bActiva { get; set; }
    public int? iCveTipoRespuesta { get; set; }
    public string? cDescTipoRespuesta { get; set; }
}
