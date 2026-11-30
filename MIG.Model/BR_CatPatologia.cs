using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatPatologia
{
    public int iCvePatologia { get; set; }

    public string cDescPatologia { get; set; } = null!;

    public int? iEPIClave { get; set; }

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public bool? bPatologiaResumida { get; set; }

    public virtual ICollection<BR_Censo> BR_Censo { get; set; } = new List<BR_Censo>();
}
