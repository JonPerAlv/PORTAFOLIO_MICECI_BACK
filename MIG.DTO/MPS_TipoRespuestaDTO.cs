using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_TipoRespuestaDTO
{
    public int iCveRegistro { get; set; }

    public int iCveCatTipoRespuesta { get; set; }

    public string cDescRespuesta { get; set; } = null!;

    public int? iValor { get; set; }

    public bool? bActiva { get; set; }

    //public virtual MPS_CatTipoRespuestaDTO iCveCatTipoRespuestaNavigation { get; set; } = null!;
}
