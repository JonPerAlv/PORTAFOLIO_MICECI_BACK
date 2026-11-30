using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EjecucionSIAlertamientoDTO
{
    public int iCveSIMS_EjecucionSIAlertamiento { get; set; }

    public int? iCveSIMS_CatSIAlertamiento { get; set; }

    public int? iCveSIMS_General { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatSIAlertamientoDTO? iCveSIMS_CatSIAlertamientoNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
