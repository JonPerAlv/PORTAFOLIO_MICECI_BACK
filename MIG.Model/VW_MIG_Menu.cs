using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VW_MIG_Menu
{
    public int iCveHerramienta { get; set; }

    public string cDescHerramienta { get; set; } = null!;

    public int iCvePagina { get; set; }

    public string? cRuta { get; set; }

    public string cTextoMenu { get; set; } = null!;

    public bool bVisibleEnMenu { get; set; }

    public int iOrden { get; set; }
}
