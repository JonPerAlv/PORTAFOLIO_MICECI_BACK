using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ReporteSospMaltratoDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public string? cSospMaltratoDescripcionClinica { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;
}
