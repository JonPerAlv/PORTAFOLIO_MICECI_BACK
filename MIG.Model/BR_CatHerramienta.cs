using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatHerramienta
{
    public int iCveCatHerramienta { get; set; }

    public string? cDescHerramienta { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CatSeccion> BR_CatSeccion { get; set; } = new List<BR_CatSeccion>();
}
