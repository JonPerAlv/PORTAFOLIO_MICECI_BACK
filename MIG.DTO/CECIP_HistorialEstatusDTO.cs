using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_HistorialEstatusDTO
{
    public int iCveHistorial { get; set; }

    public int iCveProyecto { get; set; }

    public int? iCveEstatusAnterior { get; set; }

    public int iCveEstatusNuevo { get; set; }

    public DateTime dFechaCambio { get; set; }

    public int? iCveUsuario { get; set; }

    public string? cMotivo { get; set; }

    public virtual CECIP_CatEstatusProyectoDTO? iCveEstatusAnteriorNavigation { get; set; }

    public virtual CECIP_CatEstatusProyectoDTO iCveEstatusNuevoNavigation { get; set; } = null!;

    public virtual CECIP_ProyectoDTO iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioNavigation { get; set; }
}
