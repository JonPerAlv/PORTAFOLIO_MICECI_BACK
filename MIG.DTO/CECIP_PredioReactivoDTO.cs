using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_PredioReactivoDTO
{
    public int iCveReactivo { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }
}
