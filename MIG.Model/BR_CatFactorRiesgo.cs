using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatFactorRiesgo
{
    public int iCveFactorRiesgo { get; set; }

    public string cDescFactorRiesgo { get; set; } = null!;

    public string? cAbreviatura { get; set; }

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_FactoresIdentificados> BR_FactoresIdentificados { get; set; } = new List<BR_FactoresIdentificados>();
}
