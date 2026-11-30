using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatOpcionesRespuestaDTO
{
    public int iCveOpcionRespuesta { get; set; }

    public string cDescripcion { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<CECIP_ProyectoRespuestaDTO> CECIP_ProyectoRespuesta { get; set; } = new List<CECIP_ProyectoRespuestaDTO>();
}
