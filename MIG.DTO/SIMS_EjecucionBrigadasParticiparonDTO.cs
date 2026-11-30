using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EjecucionBrigadasParticiparonDTO
{
    public int iCveSIMS_EjecucionBrigadasParticiparon { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatBrigadas { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatBrigadasDTO? iCveSIMS_CatBrigadasNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
