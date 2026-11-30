using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_ProyectoDescartesDTO
{
    public int iCveRegistro { get; set; }

    public int iCveProyecto { get; set; }

    public int? iCvePregunta { get; set; }

    public string cMotivoDescarte { get; set; } = null!;

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public virtual CECIP_ProyectoDTO iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioRegistroNavigation { get; set; }
}
