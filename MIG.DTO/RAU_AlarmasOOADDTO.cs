using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_AlarmasOOADDTO
{
    public int iCveAlarma { get; set; }

    public string? cCveDelegacion { get; set; }

    public int? iAlarmaPrioridad { get; set; }

    public int? iAlarmaRevisionOOAD { get; set; }

    public int? iAlarmaRevisionNC { get; set; }

    public int? iAlarmaObservacionesOOAD { get; set; }

    public int? iAlarmaObservacionesNC { get; set; }

    public int? iAlarmaCierreSolicitado { get; set; }

    public int? iAlarmaCierreAprobado { get; set; }

    public int? iAlarmaSinCierre60Dias { get; set; }

    public int? iAlarmaActivos { get; set; }

    public virtual CatDelegacionesDTO? cCveDelegacionNavigation { get; set; }
}
