using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatInstitucionApoyo
{
    public int iCveSIMS_CatInstitucionApoyo { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionInstitucionApoyo> SIMS_EjecucionInstitucionApoyo { get; set; } = new List<SIMS_EjecucionInstitucionApoyo>();
}
