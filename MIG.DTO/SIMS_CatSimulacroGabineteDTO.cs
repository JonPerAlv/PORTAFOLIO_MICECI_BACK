using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatSimulacroGabineteDTO
{
    public int iCveSIMS_CatSimulacroGabinete { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual ICollection<SIMS_DatosSimulacroGabineteDTO> SIMS_DatosSimulacroGabinete { get; set; } = new List<SIMS_DatosSimulacroGabineteDTO>();
}
