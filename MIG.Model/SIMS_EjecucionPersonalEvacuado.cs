using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EjecucionPersonalEvacuado
{
    public int? iCveSIMS_EjecucionPersonalEvacuado { get; set; }

    public int? iCveSIMS_CatPersonalEvacuado { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iValor { get; set; }

    public virtual SIMS_CatPersonalEvacuado? iCveSIMS_CatPersonalEvacuadoNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
