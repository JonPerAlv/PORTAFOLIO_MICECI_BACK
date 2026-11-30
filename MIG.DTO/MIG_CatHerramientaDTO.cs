using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MIG_CatHerramientaDTO
{
    public int iCveHerramienta { get; set; }

    public string cDescHerramienta { get; set; } = null!;

    public bool? bActivo { get; set; }
}
