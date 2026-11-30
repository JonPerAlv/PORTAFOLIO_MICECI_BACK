using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatMedidasInstruccionesDTO
{
    public int iCveMedidasInstrucciones { get; set; }

    public int iCveMedidasAccion { get; set; }

    public string? cDescMedidasInstrucciones { get; set; }

    public int? iOrdenMuestra { get; set; }

    public bool? bActivo { get; set; }

    public virtual BR_CatMedidasAccionDTO iCveMedidasAccionNavigation { get; set; } = null!;
}
