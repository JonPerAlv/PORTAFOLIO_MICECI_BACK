using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatCensoEstatus
{
    public int iCveEstatusCenso { get; set; }

    public string cDescCensoEstatus { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_Censo> BR_Censo { get; set; } = new List<BR_Censo>();
}
