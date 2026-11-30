using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatCampos
{
    public int iCveCampo { get; set; }

    public int? iCveSeccion { get; set; }

    public string? cDescCampo { get; set; }

    public string? cControl { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_Observaciones> RAU_Observaciones { get; set; } = new List<RAU_Observaciones>();

    public virtual RAU_CatSeccion? iCveSeccionNavigation { get; set; }
}
