using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatPregunta
{
    public int iCveRegistroPregunta { get; set; }

    public int? iCveSubSeccionGeneral { get; set; }

    public int? iNumeral { get; set; }

    public string cPregunta { get; set; } = null!;

    public bool? bActiva { get; set; }

    public virtual ICollection<CVMS_VersionPregunta> CVMS_VersionPregunta { get; set; } = new List<CVMS_VersionPregunta>();

    public virtual CVMS_CatSubSeccion? iCveSubSeccionGeneralNavigation { get; set; }
}
