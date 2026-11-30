using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatEstatusObservacion
{
    public int iCveEstatusObservacion { get; set; }

    public string cDescEstatusObservacion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Observaciones> BR_Observaciones { get; set; } = new List<BR_Observaciones>();
}
