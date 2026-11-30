using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_TipoRespuesta
{
    public int iCveCatTipoRespuesta { get; set; }

    public string cDescRespuesta { get; set; } = null!;

    public int? iValor { get; set; }

    public bool? bActiva { get; set; }

    public virtual CVMS_CatTipoRespuesta iCveCatTipoRespuestaNavigation { get; set; } = null!;
}
