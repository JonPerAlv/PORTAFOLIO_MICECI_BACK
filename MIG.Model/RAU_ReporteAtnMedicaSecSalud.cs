using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_ReporteAtnMedicaSecSalud
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveSectorSalud { get; set; }

    public int? iPrioridad { get; set; }

    public string? cDetalleOtro { get; set; }

    public int? iCveNivelAtencion { get; set; }

    public string? cDetalleNivelAtencion { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_CatNivelAtencion? iCveNivelAtencionNavigation { get; set; }

    public virtual RAU_Notificacion iCveRAUNotificacionNavigation { get; set; } = null!;

    public virtual RAU_CatSectorSalud iCveSectorSaludNavigation { get; set; } = null!;
}
