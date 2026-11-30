using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatOpcionesRespuesta
{
    public int iCveOpcionRespuesta { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_ProyectoRespuesta> CECIP_ProyectoRespuesta { get; set; } = new List<CECIP_ProyectoRespuesta>();
}
