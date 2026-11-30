using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatTipoRespuesta
{
    public int iCveCatTipoRespuesta { get; set; }

    public string? cDescTipoRespuesta { get; set; }

    public bool? bActiva { get; set; }

    public virtual ICollection<CVMS_VersionPregunta> CVMS_VersionPregunta { get; set; } = new List<CVMS_VersionPregunta>();
}
