using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_ReporteAtnMedicaProfSalud
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveProfesionalSalud { get; set; }

    public int? iPrioridad { get; set; }

    public string? cDetalleEspecialistaOtro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_CatProfesionalSalud iCveProfesionalSaludNavigation { get; set; } = null!;

    public virtual RAU_Notificacion iCveRAUNotificacionNavigation { get; set; } = null!;
}
