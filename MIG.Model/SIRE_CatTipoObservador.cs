using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_CatTipoObservador
{
    public int iCveCatTipoObservador { get; set; }

    public string cDescCatTipoObservador { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<SIRE_Observaciones> SIRE_Observaciones { get; set; } = new List<SIRE_Observaciones>();
}
