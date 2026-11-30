using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_DatosSimulacroGabinete
{
    public int? iCveSIMS_DatosSimulacroGabinete { get; set; }

    public int iCveSIMS_CatSimulacroGabinete { get; set; }

    public int iCveSIMS_General { get; set; }

    public bool bValor { get; set; }

    public virtual SIMS_CatSimulacroGabinete iCveSIMS_CatSimulacroGabineteNavigation { get; set; } = null!;

    public virtual SIMS_General iCveSIMS_GeneralNavigation { get; set; } = null!;
}
