using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EjecucionEquipoUsadoDTO
{
    public int iCveSIMS_EjecucionEquipoUsado { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatEquipoUtlizado { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatEquipoUtilizadoDTO? iCveSIMS_CatEquipoUtlizadoNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
