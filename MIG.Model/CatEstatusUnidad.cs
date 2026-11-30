using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CatEstatusUnidad
{
    public int iCveEstatusUnidad { get; set; }

    public string cDescEstatusUnidad { get; set; } = null!;

    public bool? bActivo { get; set; }
}
