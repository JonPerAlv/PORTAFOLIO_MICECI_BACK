using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VAC_VacunaAplicada
{
    public int iCveVacuna { get; set; }

    public int iCvePersona { get; set; }

    public int? iCveEnfermedad { get; set; }

    public int? iCveReactivo { get; set; }

    public DateTime dFechaAplicacion { get; set; }

    public string? cObservaciones { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual VAC_CatEnfermedades? iCveEnfermedadNavigation { get; set; }

    public virtual Persona iCvePersonaNavigation { get; set; } = null!;

    public virtual VAC_CatReactivo? iCveReactivoNavigation { get; set; }
}
