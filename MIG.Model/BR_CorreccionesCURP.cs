using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CorreccionesCURP
{
    public int iCveCorreccion { get; set; }

    public string cCURPErronea { get; set; } = null!;

    public string cCURPCorrecta { get; set; } = null!;

    public DateTime? dFechaRegistro { get; set; }
}
