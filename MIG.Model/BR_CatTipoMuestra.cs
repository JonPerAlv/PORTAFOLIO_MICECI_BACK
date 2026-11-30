using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatTipoMuestra
{
    public int iCveTipoMuestra { get; set; }

    public string cDescTipoMuestra { get; set; } = null!;

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Censo> BR_Censo { get; set; } = new List<BR_Censo>();
}
