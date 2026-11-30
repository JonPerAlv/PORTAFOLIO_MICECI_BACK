using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatFuenteContagio
{
    public int iCveFuenteContagio { get; set; }

    public string cDescFuenteContagio { get; set; } = null!;

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Registro> BR_Registro { get; set; } = new List<BR_Registro>();
}
