using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_AlarmasGuardDTO
{
    public int iCveAlarma { get; set; }

    public int? iCveUnica { get; set; }

    public int? iAlarmaActivos { get; set; }

    public int? iAlarmaObservacionesOOAD { get; set; }

    public int? iAlarmaPrioridad { get; set; }

    public virtual UnidadesDTO? iCveUnicaNavigation { get; set; }
}
