using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MIG_EstatusPageDTO
{
    public int iCveRegistro { get; set; }

    public int iCveCatEstatusPage { get; set; }

    public DateTime dFechaAplicacion { get; set; }

    public bool? bActivo { get; set; }
}
