using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatBrigadasDTO
{
    public int iCveSIMS_CatBrigadas { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_EjecucionBrigadasParticiparonDTO> SIMS_EjecucionBrigadasParticiparon { get; set; } = new List<SIMS_EjecucionBrigadasParticiparonDTO>();
}
