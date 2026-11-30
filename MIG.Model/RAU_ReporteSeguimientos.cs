using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_ReporteSeguimientos
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public DateTime dFechaSeguimiento { get; set; }

    public int iCveProfesionalSalud { get; set; }

    public string? cDetalleEspecialistaOtro { get; set; }

    public string? cDiagnostico { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public virtual RAU_CatProfesionalSalud iCveProfesionalSaludNavigation { get; set; } = null!;

    public virtual RAU_Notificacion iCveRAUNotificacionNavigation { get; set; } = null!;
}
