using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EjecucionEquipoInstalado_Senalizado
{
    public int? iCveSIMS_EjecucionEquipoInstalado_Senalizado { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatEquipoUtlizado { get; set; }

    public bool? bInstalados { get; set; }

    public bool? bSenalizados { get; set; }

    public virtual SIMS_CatEquipoUtilizado? iCveSIMS_CatEquipoUtlizadoNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
