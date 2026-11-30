using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_Cambios
{
    public int iCveRegistro { get; set; }

    public int iPreguntaMal { get; set; }

    public int? iPreguntaBien { get; set; }

    public DateTime dFechaCambio { get; set; }

    public virtual CVMS_CatPregunta? iPreguntaBienNavigation { get; set; }

    public virtual CVMS_CatPregunta iPreguntaMalNavigation { get; set; } = null!;
}
