using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_CatTipoRespuestaDTO
{
    public int iCveCatTipoRespuesta { get; set; }

    public string? cDescTipoRespuesta { get; set; }

    public bool? bActiva { get; set; }

    //public virtual ICollection<MPS_CatTipoRespuestaActivasDTO> MPS_CatTipoRespuestaActivas { get; set; } = new List<MPS_CatTipoRespuestaActivasDTO>();

    //public virtual ICollection<MPS_TipoRespuestaDTO> MPS_TipoRespuesta { get; set; } = new List<MPS_TipoRespuestaDTO>();
}
