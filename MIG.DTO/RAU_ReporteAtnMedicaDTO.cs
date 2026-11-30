using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ReporteAtnMedicaDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public string? cCuidadosAcciones { get; set; }

    public DateTime? dFechaAtencionUrgencias { get; set; }

    public string? cHoraAtencionUrgencias { get; set; }

    public bool? bRevisionEspecialista { get; set; }

    public string? cRevisionEspecialistaDetalle { get; set; }

    public string? cDiagnosticoUrgencias { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;
}
