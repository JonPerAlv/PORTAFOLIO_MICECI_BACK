using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_EjecucionInstitucionApoyoDTO
{
    public int iCveSIMS_EjecucionInstitucionApoyo { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatInstitucionApoyo { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatInstitucionApoyoDTO? iCveSIMS_CatInstitucionApoyoNavigation { get; set; }

    public virtual SIMS_GeneralDTO? iCveSIMS_GeneralNavigation { get; set; }
}
