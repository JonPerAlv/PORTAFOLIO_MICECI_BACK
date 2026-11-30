using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_AlarmasGuard
{
    public int? iCveAlarma { get; set; }

    public int? iCveUnica { get; set; }

    public int? iAlarmaProgramadosMes { get; set; }

    public int? iAlarmaProgramadosAnio { get; set; }

    public int? iAlarmaRealizadosMes { get; set; }

    public int? iAlarmaRealizadosAnio { get; set; }

    public virtual Unidades? iCveUnicaNavigation { get; set; }
}
