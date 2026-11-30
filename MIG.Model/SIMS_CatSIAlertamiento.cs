using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatSIAlertamiento
{
    public int iCveSIMS_CatSIAlertamiento { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionSIAlertamiento> SIMS_EjecucionSIAlertamiento { get; set; } = new List<SIMS_EjecucionSIAlertamiento>();
}
