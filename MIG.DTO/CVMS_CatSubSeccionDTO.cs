using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatSubSeccionDTO
{
    public int iCveSubSeccionGeneral { get; set; }

    public int iCveSeccion { get; set; }

    public string? cSubSeccionTitulo1 { get; set; }

    public string? cSubSeccionTitulo2 { get; set; }

    public string? cSubSeccionPie { get; set; }

    public bool bActivo { get; set; }

    public int iOrden { get; set; }

    public virtual ICollection<CVMS_CatPreguntaDTO> CVMS_CatPregunta { get; set; } = new List<CVMS_CatPreguntaDTO>();

    public virtual ICollection<CVMS_VersionPreguntaDTO> CVMS_VersionPregunta { get; set; } = new List<CVMS_VersionPreguntaDTO>();

    public virtual CVMS_CatSeccionDTO iCveSeccionNavigation { get; set; } = null!;
}
