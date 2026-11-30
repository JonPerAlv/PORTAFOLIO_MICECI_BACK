using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VAC_JustificacionNoVacunaDTO
{
    public int iCveJustificacion { get; set; }

    public int iCvePersona { get; set; }

    public int iCveEnfermedad { get; set; }

    public int iCveMotivo { get; set; }

    public string? cMotivoOtro { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual VAC_CatEnfermedadesDTO iCveEnfermedadNavigation { get; set; } = null!;

    public virtual VAC_CatMotivosJustificacionesDTO iCveMotivoNavigation { get; set; } = null!;

    public virtual PersonaDTO iCvePersonaNavigation { get; set; } = null!;
}
