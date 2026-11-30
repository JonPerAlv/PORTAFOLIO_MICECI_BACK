using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_ConfirmacionOOADDTO
{
    public int iCveBroteGeneral { get; set; }

    public int iCveUnica { get; set; }

    public int iCveBroteGuarderia { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual BR_RegistroDTO iCveBroteGeneralNavigation { get; set; } = null!;

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
