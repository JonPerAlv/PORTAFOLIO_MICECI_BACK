using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_CatTipoRespuesta
{
    public int iCveCatTipoRespuesta { get; set; }

    public string? cDescTipoRespuesta { get; set; }

    public bool? bActiva { get; set; }

    public virtual ICollection<MPS_CatTipoRespuestaActivas> MPS_CatTipoRespuestaActivas { get; set; } = new List<MPS_CatTipoRespuestaActivas>();

    public virtual ICollection<MPS_TipoRespuesta> MPS_TipoRespuesta { get; set; } = new List<MPS_TipoRespuesta>();
}
