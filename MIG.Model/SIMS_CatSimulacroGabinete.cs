using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatSimulacroGabinete
{
    public int iCveSIMS_CatSimulacroGabinete { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_DatosSimulacroGabinete> SIMS_DatosSimulacroGabinete { get; set; } = new List<SIMS_DatosSimulacroGabinete>();
}
