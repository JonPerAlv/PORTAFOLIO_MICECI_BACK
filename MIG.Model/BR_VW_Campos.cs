using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_VW_Campos
{
    public int iCveCampo { get; set; }

    public int? iCveSeccion { get; set; }

    public string? cDescCampo { get; set; }

    public string? cControl { get; set; }

    public bool? bActivo { get; set; }

    public string? cDescSeccion { get; set; }
}
