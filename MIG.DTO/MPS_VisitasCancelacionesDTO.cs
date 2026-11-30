using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_VisitasCancelacionesDTO
{
    public int? iCveCancelacion { get; set; }

    public int? iCveVisita { get; set; }

    public DateTime? dFechaProgramacion { get; set; }

    public string? cMotivo { get; set; } = null!;

    public DateTime? dFechaRegistro { get; set; }



}
