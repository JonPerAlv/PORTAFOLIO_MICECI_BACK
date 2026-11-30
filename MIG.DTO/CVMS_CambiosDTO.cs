using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CambiosDTO
{
    public int iCveRegistro { get; set; }

    public int iPreguntaMal { get; set; }

    public int? iPreguntaBien { get; set; }

    public DateTime dFechaCambio { get; set; }

    public virtual CVMS_CatPreguntaDTO? iPreguntaBienNavigation { get; set; }

    public virtual CVMS_CatPreguntaDTO iPreguntaMalNavigation { get; set; } = null!;
}
