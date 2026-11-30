using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class Cat_INEGI_MunicipiosDTO
{
    public string iCveCat_INEGI_Municipios { get; set; } = null!;

    public string cMUN_KEY { get; set; } = null!;

    public string? cMUNICIPIO { get; set; }

    public string? cCVEGEO { get; set; }

    public virtual ICollection<CECIP_ProyectoDTO> CECIP_Proyecto { get; set; } = new List<CECIP_ProyectoDTO>();
}
