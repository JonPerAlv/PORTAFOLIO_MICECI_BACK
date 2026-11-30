using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EjecucionBrigadasParticiparon
{
    public int? iCveSIMS_EjecucionBrigadasParticiparon { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatBrigadas { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatBrigadas? iCveSIMS_CatBrigadasNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
