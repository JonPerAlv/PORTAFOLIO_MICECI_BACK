using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatCalificacionEvaluacionGeneral
{
    public int iCveSIMS_CalificacionEvaluacionGeneral { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EvaluacionGeneral> SIMS_EvaluacionGeneral { get; set; } = new List<SIMS_EvaluacionGeneral>();
}
