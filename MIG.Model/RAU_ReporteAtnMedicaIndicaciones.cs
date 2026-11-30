using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_ReporteAtnMedicaIndicaciones
{
    public int iCveRegistro { get; set; }

    public int iCveRAUNotificacion { get; set; }

    public int iCveProfesionalSaludIndico { get; set; }

    public string? cDetalle { get; set; }

    public DateTime? dFechaHospitalIngreso { get; set; }

    public DateTime? dFechaHospitalEgreso { get; set; }

    public int? iSuspensionDias { get; set; }

    public DateTime? dFechaSuspensionInicio { get; set; }

    public DateTime? dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public virtual RAU_CatProfesionalSaludIndico iCveProfesionalSaludIndicoNavigation { get; set; } = null!;

    public virtual RAU_Notificacion iCveRAUNotificacionNavigation { get; set; } = null!;
}
