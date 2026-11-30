using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EjecucionSIAlertamiento
{
    public int iCveSIMS_EjecucionSIAlertamiento { get; set; }

    public int? iCveSIMS_CatSIAlertamiento { get; set; }

    public int? iCveSIMS_General { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatSIAlertamiento? iCveSIMS_CatSIAlertamientoNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
