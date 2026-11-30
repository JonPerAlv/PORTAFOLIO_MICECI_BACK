using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CatEsquemaDTO
{
    public string cCveEsquema { get; set; } = null!;

    public string? cEsquema { get; set; }

    public bool? bActivo { get; set; }
}
