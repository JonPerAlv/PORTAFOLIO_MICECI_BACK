using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatEquipoUtilizado
{
    public int iCveSIMS_CatEquipoUtlizado { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public bool? bInstaladoSenalizado { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionEquipoInstalado_Senalizado> SIMS_EjecucionEquipoInstalado_Senalizado { get; set; } = new List<SIMS_EjecucionEquipoInstalado_Senalizado>();

    public virtual ICollection<SIMS_EjecucionEquipoUsado> SIMS_EjecucionEquipoUsado { get; set; } = new List<SIMS_EjecucionEquipoUsado>();
}
