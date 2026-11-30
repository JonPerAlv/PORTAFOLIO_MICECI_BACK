using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class PersonalUnidadesDTO
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public int iCveRegistroPersona { get; set; }

    public int? iCveCatEstatusPersonal { get; set; }

    public int? iCveCatPuesto { get; set; }

    public string? cDescPuesto { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual CatEstatusPersonalDTO? iCveCatEstatusPersonalNavigation { get; set; }

    public virtual CatPuestoDTO? iCveCatPuestoNavigation { get; set; }

    public virtual PersonaDTO iCveRegistroPersonaNavigation { get; set; } = null!;

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
