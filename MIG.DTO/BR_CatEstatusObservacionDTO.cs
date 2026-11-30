using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatEstatusObservacionDTO
{
    public int iCveEstatusObservacion { get; set; }

    public string cDescEstatusObservacion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_ObservacionesDTO> BR_Observaciones { get; set; } = new List<BR_ObservacionesDTO>();
}
