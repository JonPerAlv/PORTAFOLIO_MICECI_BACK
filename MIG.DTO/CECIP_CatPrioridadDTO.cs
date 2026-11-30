using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatPrioridadDTO
{
    public int iCvePrioridad { get; set; }

    public string cDescPrioridad { get; set; } = null!;

    public bool? bActivo { get; set; }
}
