using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MIG_EstatusPage
{
    public int iCveRegistro { get; set; }

    public int iCveCatEstatusPage { get; set; }

    public DateTime dFechaAplicacion { get; set; }

    public bool? bActivo { get; set; }
}
