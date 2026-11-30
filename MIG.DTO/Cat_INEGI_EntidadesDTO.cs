using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class Cat_INEGI_EntidadesDTO
{
    public string cEFE_KEY { get; set; } = null!;

    public string? cNOMBRE_ENTIDAD { get; set; }

    public virtual ICollection<CECIP_ProyectoDTO> CECIP_Proyecto { get; set; } = new List<CECIP_ProyectoDTO>();
}
