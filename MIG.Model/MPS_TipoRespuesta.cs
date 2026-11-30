using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_TipoRespuesta
{
    public int iCveRegistro { get; set; }

    public int iCveCatTipoRespuesta { get; set; }

    public string cDescRespuesta { get; set; } = null!;

    public int? iValor { get; set; }

    public bool? bActiva { get; set; }

    public virtual MPS_CatTipoRespuesta iCveCatTipoRespuestaNavigation { get; set; } = null!;
}
