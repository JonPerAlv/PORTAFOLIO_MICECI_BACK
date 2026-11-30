using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatEstatus
{
    public int iCveEstatus { get; set; }

    public string cDescEstatus { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Registro> BR_Registro { get; set; } = new List<BR_Registro>();
}
