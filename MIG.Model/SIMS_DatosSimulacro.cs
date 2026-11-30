using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_DatosSimulacro
{
    public int? iCveSIMS_DatoSimilacro { get; set; }

    public int iCveSIMS_General { get; set; }

    public int iEjecucion { get; set; }

    public DateTime? dFechaReprogramacion { get; set; }

    public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }

    public string? cOtroMotivoSinSimulacro { get; set; }

    public virtual SIMS_CatMotivoSinSimulacro? iCveSIMS_CatMotivoSinSimulacroNavigation { get; set; }

    public virtual SIMS_General iCveSIMS_GeneralNavigation { get; set; } = null!;
}
