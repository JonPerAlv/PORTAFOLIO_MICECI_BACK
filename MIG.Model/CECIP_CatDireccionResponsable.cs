using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatDireccionResponsable
{
    public int iCveDireccionResponsable { get; set; }

    public string cDescDireccionResponsable { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_CatPregunta> CECIP_CatPregunta { get; set; } = new List<CECIP_CatPregunta>();
}
