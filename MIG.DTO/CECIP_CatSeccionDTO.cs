using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatSeccionDTO
{
    public int iCveSeccion { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public string? cAbreviatura { get; set; }

    public int iCveFase { get; set; }

    public int iOrden { get; set; }

    public virtual CECIP_CatFaseDTO iCveFaseNavigation { get; set; } = null!;
}
