using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatEstatusObservacion
{
    public int iCveEstatusObservacion { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_ProyectoObservacion> CECIP_ProyectoObservacion { get; set; } = new List<CECIP_ProyectoObservacion>();
}
