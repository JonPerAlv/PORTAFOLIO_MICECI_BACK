using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_VisitaHistorial
{
    public int iCveHistorial { get; set; }

    public int iCveVisita { get; set; }

    public int? iCveEstatusVisitaAnterior { get; set; }

    public int iCveEstatusVisitaNuevo { get; set; }

    public DateTime dFechaCambio { get; set; }

    public int iCveUsuario { get; set; }

    public string? cMotivo { get; set; }

    public string cTipoMovimiento { get; set; } = null!;

    public DateTime? dFechaReprogramacion { get; set; }

    public DateTime? dFechaCancelacion { get; set; }

    public int iAnio { get; set; }

    public virtual MPS_CatEstatusVisita? iCveEstatusVisitaAnteriorNavigation { get; set; }

    public virtual MPS_CatEstatusVisita iCveEstatusVisitaNuevoNavigation { get; set; } = null!;

    public virtual MIG_Usuarios iCveUsuarioNavigation { get; set; } = null!;

    public virtual MPS_VisitaGuarderia iCveVisitaNavigation { get; set; } = null!;
}
