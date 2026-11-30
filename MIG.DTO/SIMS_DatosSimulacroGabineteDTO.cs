using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_DatosSimulacroGabineteDTO
{
    public int iCveSIMS_DatosSimulacroGabinete { get; set; }

    public int iCveSIMS_CatSimulacroGabinete { get; set; }

    public int iCveSIMS_General { get; set; }

    public bool bValor { get; set; }

    public virtual SIMS_CatSimulacroGabineteDTO iCveSIMS_CatSimulacroGabineteNavigation { get; set; } = null!;

    public virtual SIMS_GeneralDTO iCveSIMS_GeneralNavigation { get; set; } = null!;
}
