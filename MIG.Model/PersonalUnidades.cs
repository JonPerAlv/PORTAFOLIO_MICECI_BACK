using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class PersonalUnidades
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public int iCveRegistroPersona { get; set; }

    public int? iCveCatEstatusPersonal { get; set; }

    public int iCveCatPuesto { get; set; } = 1;

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual CatEstatusPersonal? iCveCatEstatusPersonalNavigation { get; set; }

    public virtual CatPuesto? iCveCatPuestoNavigation { get; set; }

    public virtual Persona iCveRegistroPersonaNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
