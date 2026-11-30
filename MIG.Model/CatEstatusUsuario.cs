using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CatEstatusUsuario
{
    public int iCveEstatusUsuario { get; set; }

    public string cDescEstatusUsuario { get; set; } = null!;

    public bool? bActivo { get; set; }
}
