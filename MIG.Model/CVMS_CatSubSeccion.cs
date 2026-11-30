using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatSubSeccion
{
    public int iCveSubSeccionGeneral { get; set; }

    public int iCveSeccion { get; set; }

    public string? cSubSeccionTitulo1 { get; set; }

    public string? cSubSeccionTitulo2 { get; set; }

    public string? cSubSeccionPie { get; set; }

    public bool bActivo { get; set; }

    public int iOrden { get; set; }

    public virtual ICollection<CVMS_CatPregunta> CVMS_CatPregunta { get; set; } = new List<CVMS_CatPregunta>();

    public virtual ICollection<CVMS_VersionPregunta> CVMS_VersionPregunta { get; set; } = new List<CVMS_VersionPregunta>();

    public virtual CVMS_CatSeccion iCveSeccionNavigation { get; set; } = null!;
}
