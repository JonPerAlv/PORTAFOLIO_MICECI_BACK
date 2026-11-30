using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatEstatusObservacionDTO
{
    public int iCveEstatusObservacion { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_ProyectoObservacionDTO> CECIP_ProyectoObservacion { get; set; } = new List<CECIP_ProyectoObservacionDTO>();
}
