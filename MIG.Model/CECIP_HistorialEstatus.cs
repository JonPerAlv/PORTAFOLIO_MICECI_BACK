using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_HistorialEstatus
{
    public int iCveHistorial { get; set; }

    public int iCveProyecto { get; set; }

    public int? iCveEstatusAnterior { get; set; }

    public int iCveEstatusNuevo { get; set; }

    public DateTime dFechaCambio { get; set; }

    public int? iCveUsuario { get; set; }

    public string? cMotivo { get; set; }

    public virtual CECIP_CatEstatusProyecto? iCveEstatusAnteriorNavigation { get; set; }

    public virtual CECIP_CatEstatusProyecto iCveEstatusNuevoNavigation { get; set; } = null!;

    public virtual CECIP_Proyecto iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioNavigation { get; set; }
}
