using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_Calendarizacion
{
    public int iCveRegistro { get; set; }

    public DateTime dFechaCalendario { get; set; }

    public bool? bActivo { get; set; }

    public virtual MPS_VisitaGuarderia iCveRegistroNavigation { get; set; } = null!;
}
