using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ReporteAccComoOcurrioDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveFormaOcurrio { get; set; }

    public int? iPrioridad { get; set; }

    public string? cDetalleOtro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_CatFormaOcurrioDTO iCveFormaOcurrioNavigation { get; set; } = null!;

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;
}
