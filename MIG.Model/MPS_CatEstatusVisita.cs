using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_CatEstatusVisita
{
    public int iCveEstatusVisita { get; set; }

    public string cDescEstatusVisita { get; set; } = null!;

    public bool? bActivo { get; set; }

    public virtual ICollection<MPS_VisitaGuarderia> MPS_VisitaGuarderia { get; set; } = new List<MPS_VisitaGuarderia>();

    public virtual ICollection<MPS_VisitaHistorial> MPS_VisitaHistorialiCveEstatusVisitaAnteriorNavigation { get; set; } = new List<MPS_VisitaHistorial>();

    public virtual ICollection<MPS_VisitaHistorial> MPS_VisitaHistorialiCveEstatusVisitaNuevoNavigation { get; set; } = new List<MPS_VisitaHistorial>();
}
