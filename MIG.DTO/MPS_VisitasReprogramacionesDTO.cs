using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_VisitasReprogramacionesDTO
{
    public int? iCveReprogramacion { get; set; }

    public int? iCveVisita { get; set; }

    public DateTime? dFechaReprogramacion { get; set; }

    public string? cMotivo { get; set; } = null!;

    public DateTime? dFechaRegistro { get; set; }

    public bool? bActivo { get; set; }

}
