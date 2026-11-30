using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatTipoCECI
{
    public int iCveTipoCECI { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }
}
