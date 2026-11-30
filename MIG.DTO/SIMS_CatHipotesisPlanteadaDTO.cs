using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatHipotesisPlanteadaDTO
{
    public int iCveSIMS_CatHipotesisPlanteada { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iOrdenLista { get; set; }

    public virtual ICollection<SIMS_EjecucionDTO> SIMS_Ejecucion { get; set; } = new List<SIMS_EjecucionDTO>();
}
