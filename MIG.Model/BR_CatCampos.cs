using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatCampos
{
    public int iCveCampo { get; set; }

    public int? iCveSeccion { get; set; }

    public string? cDescCampo { get; set; }

    public string? cControl { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Observaciones> BR_Observaciones { get; set; } = new List<BR_Observaciones>();

    public virtual BR_CatSeccion? iCveSeccionNavigation { get; set; }
}
