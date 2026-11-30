using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CatDelegaciones
{
    public string cCveDelegacion { get; set; } = null!;

    public string cDescDelegacion { get; set; } = null!;

    public int? iOrdenMemoria { get; set; }

    public bool? bActivo { get; set; }

    public int? iCveEntidadFederativa { get; set; }
}
