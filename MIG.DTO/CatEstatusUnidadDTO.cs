using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CatEstatusUnidadDTO
{
    public int iCveEstatusUnidad { get; set; }

    public string cDescEstatusUnidad { get; set; } = null!;

    public bool? bActivo { get; set; }
}
