using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ReporteAtnMedicaProfSaludDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveProfesionalSalud { get; set; }

    public int? iPrioridad { get; set; }

    public string? cDetalleEspecialistaOtro { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_CatProfesionalSaludDTO iCveProfesionalSaludNavigation { get; set; } = null!;

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;
}
