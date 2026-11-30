using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_CatTipoObservadorDTO
{
    public int iCveCatTipoObservador { get; set; }

    public string cDescCatTipoObservador { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_ObservacionesDTO> SIRE_Observaciones { get; set; } = new List<SIRE_ObservacionesDTO>();
}
