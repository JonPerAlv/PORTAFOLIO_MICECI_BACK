using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatPersonalEvacuadoDTO
{
    public int iCveSIMS_CatPersonalEvacuado { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionPersonalEvacuadoDTO> SIMS_EjecucionPersonalEvacuado { get; set; } = new List<SIMS_EjecucionPersonalEvacuadoDTO>();
}
