using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_EjecucionInstitucionApoyo
{
    public int? iCveSIMS_EjecucionInstitucionApoyo { get; set; }

    public int? iCveSIMS_General { get; set; }

    public int? iCveSIMS_CatInstitucionApoyo { get; set; }

    public bool? bValor { get; set; }

    public virtual SIMS_CatInstitucionApoyo? iCveSIMS_CatInstitucionApoyoNavigation { get; set; }

    public virtual SIMS_General? iCveSIMS_GeneralNavigation { get; set; }
}
