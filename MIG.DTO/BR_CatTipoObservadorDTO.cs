using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatTipoObservadorDTO
{
    public int iCveTipoObservador { get; set; }

    public string cDescTipoObservador { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_ObservacionesDTO> BR_Observaciones { get; set; } = new List<BR_ObservacionesDTO>();
}
