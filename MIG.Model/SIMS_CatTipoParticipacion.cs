using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatTipoParticipacion
{
    public int iCveSIMS_CatTipoParticipacion { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_Ejecucion> SIMS_Ejecucion { get; set; } = new List<SIMS_Ejecucion>();
}
