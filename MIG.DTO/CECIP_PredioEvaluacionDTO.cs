using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_PredioEvaluacionDTO
{
    public int iCveEvaluacion { get; set; }

    public int? iCvePredio { get; set; }

    public int? iCveUsuarioEvaluador { get; set; }

    public DateTime? dFechaEvaluacion { get; set; }

    public string? cObservaciones { get; set; }

    public bool? bAprobado { get; set; }
}
