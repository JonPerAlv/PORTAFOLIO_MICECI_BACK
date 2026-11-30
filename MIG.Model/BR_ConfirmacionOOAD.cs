using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_ConfirmacionOOAD
{
    public int iCveBroteGeneral { get; set; }

    public int iCveUnica { get; set; }

    public int iCveBroteGuarderia { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual BR_Registro iCveBroteGeneralNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
