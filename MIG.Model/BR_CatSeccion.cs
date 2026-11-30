using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatSeccion
{
    public int iCveSeccion { get; set; }

    public string? cDescSeccion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CatCampos> BR_CatCampos { get; set; } = new List<BR_CatCampos>();
}
