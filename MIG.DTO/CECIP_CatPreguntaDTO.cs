using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatPreguntaDTO
{
    public int iCveCatPregunta { get; set; }

    public int iCvePregunta { get; set; }

    public int? iOrden { get; set; }

    public string cDescripcion { get; set; } = null!;

    public string cTipo { get; set; } = null!;

    public string? cAbreviatura { get; set; }

    public string? cDescripcionLarga { get; set; }

    public string? cEjecuta { get; set; }

    public bool? bActivo { get; set; }

    public string? cEjecutaExterno { get; set; }

    public int? iCveDireccionResponsable { get; set; }

    public virtual ICollection<CECIP_ProyectoRespuestaDTO> CECIP_ProyectoRespuesta { get; set; } = new List<CECIP_ProyectoRespuestaDTO>();

    public virtual CECIP_CatDireccionResponsableDTO? iCveDireccionResponsableNavigation { get; set; }
}
