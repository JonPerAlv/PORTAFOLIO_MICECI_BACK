using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MIG_CatHerramienta
{
    public int iCveHerramienta { get; set; }

    public string cDescHerramienta { get; set; } = null!;

    public bool? bActivo { get; set; }
}
