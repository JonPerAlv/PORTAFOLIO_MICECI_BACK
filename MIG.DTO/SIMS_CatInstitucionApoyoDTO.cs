using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatInstitucionApoyoDTO
{
    public int iCveSIMS_CatInstitucionApoyo { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionInstitucionApoyoDTO> SIMS_EjecucionInstitucionApoyo { get; set; } = new List<SIMS_EjecucionInstitucionApoyoDTO>();
}
