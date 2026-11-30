using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatEstatusObservacion
{
    public int iCveEstatusObservacion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_Observaciones> RAU_Observaciones { get; set; } = new List<RAU_Observaciones>();
}
