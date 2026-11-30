using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EjecucionEquipoUsado
{
    public int? iCveSIMS_EjecucionEquipoUsado { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatEquipoUtlizado { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatEquipoUtilizado? iCveSIMS_CatEquipoUtlizadoNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
