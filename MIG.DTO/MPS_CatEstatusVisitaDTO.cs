using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_CatEstatusVisitaDTO
{
    public int iCveEstatusVisita { get; set; }

    public string cDescEstatusVisita { get; set; } = null!;

    public bool? bActivo { get; set; }

    //public virtual ICollection<MPS_VisitaGuarderiaDTO> MPS_VisitaGuarderia { get; set; } = new List<MPS_VisitaGuarderiaDTO>();
}
