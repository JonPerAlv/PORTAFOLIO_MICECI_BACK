using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatDonTipoDonante
{
    public int iCveDonTipoDonante { get; set; }

    public string? cDescDonTipoDonante { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_PreguntaTipoDonante> CECIP_PreguntaTipoDonante { get; set; } = new List<CECIP_PreguntaTipoDonante>();

    public virtual ICollection<CECIP_Proyecto> CECIP_Proyecto { get; set; } = new List<CECIP_Proyecto>();
}
