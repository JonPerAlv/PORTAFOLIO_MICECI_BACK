using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_AlarmasGuard
{
    public int iCveAlarma { get; set; }

    public int? iCveUnica { get; set; }

    public int? iAlarmaActivos { get; set; }

    public int? iAlarmaObservacionesOOAD { get; set; }

    public int? iAlarmaPrioridad { get; set; }

    public virtual Unidades? iCveUnicaNavigation { get; set; }
}
