using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class NinosUnidades
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public int iCveRegistroPersona { get; set; }

    public int? iCveCatEstatusNino { get; set; }

    public string? cDiagnosticoIngreso { get; set; }

    public DateTime? dFechaIngreso { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual CatEstatusNino? iCveCatEstatusNinoNavigation { get; set; }

    public virtual Persona iCveRegistroPersonaNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
