using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatTipoManejo
{
    public int iCveTipoManejo { get; set; }

    public string cDescTipoManejo { get; set; } = null!;

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Censo> BR_Censo { get; set; } = new List<BR_Censo>();
}
