using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_AlarmasGuardDTO
{
    public int iCveAlarma { get; set; }

    public int? iCveUnica { get; set; }

    public int? iAlarmaProgramadosMes { get; set; }

    public int? iAlarmaProgramadosAnio { get; set; }

    public int? iAlarmaRealizadosMes { get; set; }

    public int? iAlarmaRealizadosAnio { get; set; }

    public virtual UnidadesDTO? iCveUnicaNavigation { get; set; }
}
