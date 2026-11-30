using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class BR_CatMedidasInstrucciones
{
    public int iCveMedidasInstrucciones { get; set; }

    public int iCveMedidasAccion { get; set; }

    public string? cDescMedidasInstrucciones { get; set; }

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual BR_CatMedidasAccion iCveMedidasAccionNavigation { get; set; } = null!;
}
