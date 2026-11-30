using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VAC_CatPeriodoInvernalDTO
{
    public int iCvePeriodo { get; set; }

    public int iAnio { get; set; }

    public DateTime dFechaInicio { get; set; }

    public DateTime dFechaFin { get; set; }

    public string? cObservaciones { get; set; }
}
