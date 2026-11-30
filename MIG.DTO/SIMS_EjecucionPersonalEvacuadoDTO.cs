using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EjecucionPersonalEvacuadoDTO
{
    public int iCveSIMS_EjecucionPersonalEvacuado { get; set; }

    public int? iCveSIMS_CatPersonalEvacuado { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iValor { get; set; }

    public virtual SIMS_CatPersonalEvacuadoDTO? iCveSIMS_CatPersonalEvacuadoNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
