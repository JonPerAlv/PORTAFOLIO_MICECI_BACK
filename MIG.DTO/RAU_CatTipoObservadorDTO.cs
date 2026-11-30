using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatTipoObservadorDTO
{
    public int iCveTipoObservador { get; set; }

    public string? cDescCatTipoObservador { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_ObservacionesDTO> RAU_Observaciones { get; set; } = new List<RAU_ObservacionesDTO>();
}
