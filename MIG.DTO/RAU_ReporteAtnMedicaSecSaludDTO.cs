using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ReporteAtnMedicaSecSaludDTO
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

    public virtual RAU_CatNivelAtencionDTO? iCveNivelAtencionNavigation { get; set; }

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;

    public virtual RAU_CatSectorSaludDTO iCveSectorSaludNavigation { get; set; } = null!;
}
