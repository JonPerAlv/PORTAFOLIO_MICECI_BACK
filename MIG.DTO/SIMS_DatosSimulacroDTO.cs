using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_DatosSimulacroDTO
{
    public int iCveSIMS_DatoSimilacro { get; set; }

    public int iCveSIMS_General { get; set; }

    public int iEjecucion { get; set; }

    public DateTime? dFechaReprogramacion { get; set; }

    public int? iCveSIMS_CatMotivoSinSimulacro { get; set; }

    public string? cOtroMotivoSinSimulacro { get; set; }

    public virtual SIMS_CatMotivoSinSimulacroDTO? iCveSIMS_CatMotivoSinSimulacroNavigation { get; set; }

    public virtual SIMS_GeneralDTO iCveSIMS_GeneralNavigation { get; set; } = null!;
}
