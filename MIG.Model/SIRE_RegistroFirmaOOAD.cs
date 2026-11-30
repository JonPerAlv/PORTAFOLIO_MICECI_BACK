using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_RegistroFirmaOOAD
{
    public int iCveRegistroFirmaOOAD { get; set; }

    public int iCveUnica { get; set; }

    public int iCvePersonaFirmaOOAD { get; set; }

    public int iNumFirmaOOADGuard { get; set; }

    public int? iNumFirmaOOAD { get; set; }

    public DateTime? dFechaFirmaOOAD { get; set; }

    public string? cFirma { get; set; }

    public virtual Persona iCvePersonaFirmaOOADNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
