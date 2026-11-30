using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatSeccion
{
    public int iCveSeccion { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public string? cAbreviatura { get; set; }

    public int iCveFase { get; set; }

    public int iOrden { get; set; }

    public virtual CECIP_CatFase iCveFaseNavigation { get; set; } = null!;
}
