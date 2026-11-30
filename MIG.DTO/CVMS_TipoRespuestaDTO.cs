using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_TipoRespuestaDTO
{
    public int iCveCatTipoRespuesta { get; set; }

    public string cDescRespuesta { get; set; } = null!;

    public int? iValor { get; set; }

    public bool? bActiva { get; set; }

    public virtual CVMS_CatTipoRespuestaDTO iCveCatTipoRespuestaNavigation { get; set; } = null!;
}
