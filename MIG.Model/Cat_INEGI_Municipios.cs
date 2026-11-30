using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class Cat_INEGI_Municipios
{
    public string iCveCat_INEGI_Municipios { get; set; } = null!;

    public string cMUN_KEY { get; set; } = null!;

    public string? cMUNICIPIO { get; set; }

    public string? cCVEGEO { get; set; }

    public virtual ICollection<CECIP_Proyecto> CECIP_Proyecto { get; set; } = new List<CECIP_Proyecto>();
}
