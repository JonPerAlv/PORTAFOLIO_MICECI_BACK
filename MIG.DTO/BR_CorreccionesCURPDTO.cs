using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CorreccionesCURPDTO
{
    public int iCveCorreccion { get; set; }

    public string cCURPErronea { get; set; } = null!;

    public string cCURPCorrecta { get; set; } = null!;

    public DateTime? dFechaRegistro { get; set; }
}
