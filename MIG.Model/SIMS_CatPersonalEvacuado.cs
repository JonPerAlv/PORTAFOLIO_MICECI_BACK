using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatPersonalEvacuado
{
    public int iCveSIMS_CatPersonalEvacuado { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionPersonalEvacuado> SIMS_EjecucionPersonalEvacuado { get; set; } = new List<SIMS_EjecucionPersonalEvacuado>();
}
