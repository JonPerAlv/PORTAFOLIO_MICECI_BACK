using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VAC_VacunaAplicadaDTO
{
    public int iCveVacuna { get; set; }

    public int iCvePersona { get; set; }

    public int? iCveEnfermedad { get; set; }

    public int? iCveReactivo { get; set; }

    public DateTime dFechaAplicacion { get; set; }

    public string? cObservaciones { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual VAC_CatEnfermedadesDTO? iCveEnfermedadNavigation { get; set; }

    public virtual PersonaDTO iCvePersonaNavigation { get; set; } = null!;

    public virtual VAC_CatReactivoDTO? iCveReactivoNavigation { get; set; }
}
