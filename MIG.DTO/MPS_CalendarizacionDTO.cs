using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_CalendarizacionDTO
{
    public int iCveRegistro { get; set; }

    public DateTime dFechaCalendario { get; set; }

    public int? iAnio { get; set; }

    public bool? bActivo { get; set; }
}
