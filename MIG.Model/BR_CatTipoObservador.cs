using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatTipoObservador
{
    public int iCveTipoObservador { get; set; }

    public string cDescTipoObservador { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Observaciones> BR_Observaciones { get; set; } = new List<BR_Observaciones>();
}
