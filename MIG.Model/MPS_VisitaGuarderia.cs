using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_VisitaGuarderia
{
    public int iCveVisita { get; set; }

    public int iCveUnica { get; set; }

    public int iAnio { get; set; }

    public int iCveUsuario { get; set; }

    public DateTime dFechaProgramacion { get; set; }

    public DateTime? dFechaRealizada { get; set; }

    public bool? bReprogramada { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public double? fCalificacion { get; set; }

    public int iCveEstatusVisita { get; set; }

    public int? iTotalPapasAsistentes { get; set; }

    public int? iTotalMamasAsistentes { get; set; }

    public virtual MPS_Calendarizacion? MPS_Calendarizacion { get; set; }

    public virtual MPS_EstatusCalendarizacion? MPS_EstatusCalendarizacion { get; set; }

    public virtual ICollection<MPS_Respuestas> MPS_Respuestas { get; set; } = new List<MPS_Respuestas>();

    public virtual ICollection<MPS_VisitaHistorial> MPS_VisitaHistorial { get; set; } = new List<MPS_VisitaHistorial>();

    public virtual ICollection<MPS_VisitasCancelaciones> MPS_VisitasCancelaciones { get; set; } = new List<MPS_VisitasCancelaciones>();

    public virtual ICollection<MPS_VisitasReprogramaciones> MPS_VisitasReprogramaciones { get; set; } = new List<MPS_VisitasReprogramaciones>();

    public virtual MPS_CatEstatusVisita iCveEstatusVisitaNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;

    public virtual MIG_Usuarios iCveUsuarioNavigation { get; set; } = null!;
}
