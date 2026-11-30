using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CatLocalidades
{
    public int iCveLocalidad { get; set; }

    public string cCveLocalidad { get; set; } = null!;

    public string cDescLocalidad { get; set; } = null!;

    public bool? bActivo { get; set; }

    public string? cCveDelegacion { get; set; }
}
