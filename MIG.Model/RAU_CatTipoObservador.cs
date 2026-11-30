using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatTipoObservador
{
    public int iCveTipoObservador { get; set; }

    public string? cDescCatTipoObservador { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_Observaciones> RAU_Observaciones { get; set; } = new List<RAU_Observaciones>();
}
