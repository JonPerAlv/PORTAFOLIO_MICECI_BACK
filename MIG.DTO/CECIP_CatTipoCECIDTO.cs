using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatTipoCECIDTO
{
    public int iCveTipoCECI { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }
}
