using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_AlarmasOOAD
{
    public int? iCveAlarma { get; set; }

    public string? cCveDelegacion { get; set; }

    public int? iAlarmaProgramacionesMes { get; set; }

    public int? iAlarmaIncompletosPeriodo { get; set; }

    public virtual CatDelegaciones? cCveDelegacionNavigation { get; set; }
}
