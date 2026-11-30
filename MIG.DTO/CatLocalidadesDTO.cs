using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CatLocalidadesDTO
{
    public int iCveLocalidad { get; set; }

    public string cCveLocalidad { get; set; } = null!;

    public string cDescLocalidad { get; set; } = null!;

    public bool? bActivo { get; set; }

    public string? cCveDelegacion { get; set; }
}
