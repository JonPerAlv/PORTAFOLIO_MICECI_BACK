using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VAC_JustificacionNoVacuna
{
    public int iCveJustificacion { get; set; }

    public int iCvePersona { get; set; }

    public int iCveEnfermedad { get; set; }

    public int iCveMotivo { get; set; }

    public string? cMotivoOtro { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual VAC_CatEnfermedades iCveEnfermedadNavigation { get; set; } = null!;

    public virtual VAC_CatMotivosJustificaciones iCveMotivoNavigation { get; set; } = null!;

    public virtual Persona iCvePersonaNavigation { get; set; } = null!;
}
