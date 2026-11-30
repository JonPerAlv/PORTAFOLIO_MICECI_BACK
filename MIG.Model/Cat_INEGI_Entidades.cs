using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class Cat_INEGI_Entidades
{
    public string cEFE_KEY { get; set; } = null!;

    public string? cNOMBRE_ENTIDAD { get; set; }

    public virtual ICollection<CECIP_Proyecto> CECIP_Proyecto { get; set; } = new List<CECIP_Proyecto>();
}
