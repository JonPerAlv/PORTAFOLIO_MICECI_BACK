using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MIG_CatPagina
{
    public int iCvePagina { get; set; }

    public int? iCveHerramienta { get; set; }

    public string? cRuta { get; set; }

    public string cTextoMenu { get; set; } = null!;

    public bool bVisibleEnMenu { get; set; }

    public int iOrden { get; set; }

    public bool? bActivo { get; set; }
}
