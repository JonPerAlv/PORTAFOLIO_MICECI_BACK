using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_RegistroFirmaOOADDTO
{
    public int iCveRegistroFirmaOOAD { get; set; }

    public int iCveUnica { get; set; }

    public int iCvePersonaFirmaOOAD { get; set; }

    public int iNumFirmaOOADGuard { get; set; }

    public int? iNumFirmaOOAD { get; set; }

    public DateTime? dFechaFirmaOOAD { get; set; }

    public string? cFirma { get; set; }

    public virtual PersonaDTO iCvePersonaFirmaOOADNavigation { get; set; } = null!;

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
