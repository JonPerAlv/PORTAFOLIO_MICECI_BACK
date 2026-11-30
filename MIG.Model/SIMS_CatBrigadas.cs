using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatBrigadas
{
    public int iCveSIMS_CatBrigadas { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionBrigadasParticiparon> SIMS_EjecucionBrigadasParticiparon { get; set; } = new List<SIMS_EjecucionBrigadasParticiparon>();
}
