using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_ReporteSospMaltratoTipoLesion
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveTipoLesion { get; set; }

    public int? iPrioridad { get; set; }

    public string? cDetalleOtro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_Notificacion iCveRAUNotificacionNavigation { get; set; } = null!;

    public virtual RAU_CatTipoLesion iCveTipoLesionNavigation { get; set; } = null!;
}
