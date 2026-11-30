using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_PredioEvaluacion
{
    public int iCveEvaluacion { get; set; }

    public int? iCvePredio { get; set; }

    public int? iCveUsuarioEvaluador { get; set; }

    public DateTime? dFechaEvaluacion { get; set; }

    public string? cObservaciones { get; set; }

    public bool? bAprobado { get; set; }
}
