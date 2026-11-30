using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatPrioridad
{
    public int iCvePrioridad { get; set; }

    public string cDescPrioridad { get; set; } = null!;

    public bool? bActivo { get; set; }
}
