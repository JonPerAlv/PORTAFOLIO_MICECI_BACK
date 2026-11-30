using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_ProyectoObservacionDTO
{
    public int iCveObservaciones { get; set; }

    public int iCveProyecto { get; set; }

    public string cObservacionGeneral { get; set; } = null!;

    public int iCveEstatusObservacion { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public bool bPrincipal { get; set; }

    public bool? bActivo { get; set; }

    public virtual CECIP_CatEstatusObservacionDTO iCveEstatusObservacionNavigation { get; set; } = null!;

    public virtual CECIP_ProyectoDTO iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
