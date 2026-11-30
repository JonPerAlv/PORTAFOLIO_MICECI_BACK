using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_VisitasCancelaciones
{
    public int iCveCancelacion { get; set; }

    public int iCveVisita { get; set; }

    public DateTime? dFechaProgramacion { get; set; }

    public string cMotivo { get; set; } = null!;

    public DateTime dFechaRegistro { get; set; }

    public virtual MPS_VisitaGuarderia iCveVisitaNavigation { get; set; } = null!;
}
