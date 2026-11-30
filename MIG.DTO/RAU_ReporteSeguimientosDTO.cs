using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ReporteSeguimientosDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public DateTime dFechaSeguimiento { get; set; }

    public int iCveProfesionalSalud { get; set; }

    public string? cDetalleEspecialistaOtro { get; set; }

    public string? cDiagnostico { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual RAU_CatProfesionalSaludDTO iCveProfesionalSaludNavigation { get; set; } = null!;

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;
}
