using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VAC_CatPeriodoInvernal
{
    public int iCvePeriodo { get; set; }

    public int iAnio { get; set; }

    public DateTime dFechaInicio { get; set; }

    public DateTime dFechaFin { get; set; }

    public string? cObservaciones { get; set; }
}
