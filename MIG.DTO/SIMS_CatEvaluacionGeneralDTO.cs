using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIMS_CatEvaluacionGeneralDTO
{
    public int iCveSIMS_CatEvaluacionGeneral { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public int? iValor { get; set; }

    public virtual ICollection<SIMS_EvaluacionGeneralDTO> SIMS_EvaluacionGeneral { get; set; } = new List<SIMS_EvaluacionGeneralDTO>();
}
