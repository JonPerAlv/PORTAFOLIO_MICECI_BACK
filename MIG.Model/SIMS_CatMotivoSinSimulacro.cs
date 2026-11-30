using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIMS_CatMotivoSinSimulacro
{
    public int iCveSIMS_CatMotivoSinSimulacro { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_DatosSimulacro> SIMS_DatosSimulacro { get; set; } = new List<SIMS_DatosSimulacro>();
}
