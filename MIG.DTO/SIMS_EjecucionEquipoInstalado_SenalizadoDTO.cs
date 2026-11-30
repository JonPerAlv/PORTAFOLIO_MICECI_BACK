using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EjecucionEquipoInstalado_SenalizadoDTO
{
    public int iCveSIMS_EjecucionEquipoInstalado_Senalizado { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatEquipoUtlizado { get; set; }

    public bool? bInstalados { get; set; }

    public bool? bSenalizados { get; set; }

    public virtual SIMS_CatEquipoUtilizadoDTO? iCveSIMS_CatEquipoUtlizadoNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
