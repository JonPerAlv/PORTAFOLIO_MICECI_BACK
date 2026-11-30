using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_ReporteCierreDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int? iCveDiagnosticoUnificado { get; set; }

    public int? iTotalValoracionesGeneradas { get; set; }

    public bool? bBajaGuarderia { get; set; }

    public DateTime? dFechaBaja { get; set; }

    public bool? bReincorporacionGuarderia { get; set; }

    public string? cMotivoNoReincorporacion { get; set; }

    public DateTime? dFechaReincorporacionGuarderia { get; set; }

    public DateTime? dFechaCierre { get; set; }

    public bool? bConfirmacionMaltrato { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_NotificacionDTO iCveRAUNotificacionNavigation { get; set; } = null!;
}
