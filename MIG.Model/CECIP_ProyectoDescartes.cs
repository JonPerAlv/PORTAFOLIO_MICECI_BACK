using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_ProyectoDescartes
{
    public int iCveRegistro { get; set; }

    public int iCveProyecto { get; set; }

    public int? iCvePregunta { get; set; }

    public string cMotivoDescarte { get; set; } = null!;

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public virtual CECIP_Proyecto iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }
}
