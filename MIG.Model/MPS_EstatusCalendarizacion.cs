using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_EstatusCalendarizacion
{
    public int iCveRegistro { get; set; }

    public int iAnio { get; set; }

    public bool? bActivo { get; set; }

    public virtual MPS_VisitaGuarderia iCveRegistroNavigation { get; set; } = null!;
}
