using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class Cat_INEGI_Localidades
{
    public string iCveCat_INEGI_Localidades { get; set; } = null!;

    public string cMUN_KEY { get; set; } = null!;

    public string cLOC_KEY { get; set; } = null!;

    public string? cLOCALIDAD { get; set; }

    public string? cCVEGEO { get; set; }

    public virtual ICollection<CECIP_Proyecto> CECIP_Proyecto { get; set; } = new List<CECIP_Proyecto>();
}
