using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_AlarmasOOADDTO
{
    public int iCveAlarma { get; set; }

    public string? cCveDelegacion { get; set; }

    public int? iAlarmaProgramacionesMes { get; set; }

    public int? iAlarmaIncompletosPeriodo { get; set; }

    public virtual CatDelegacionesDTO? cCveDelegacionNavigation { get; set; }
}
