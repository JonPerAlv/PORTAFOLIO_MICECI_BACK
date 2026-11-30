using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatMotivoSinSimulacroDTO
{
    public int iCveSIMS_CatMotivoSinSimulacro { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_DatosSimulacroDTO> SIMS_DatosSimulacro { get; set; } = new List<SIMS_DatosSimulacroDTO>();
}
