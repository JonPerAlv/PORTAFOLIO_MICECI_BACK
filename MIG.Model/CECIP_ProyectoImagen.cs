using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_ProyectoImagen
{
    public int iCveImagen { get; set; }

    public int iCveProyecto { get; set; }

    public string cRutaImagen { get; set; } = null!;

    public DateTime dFechaRegistro { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public bool bPrincipal { get; set; }

    public bool? bActivo { get; set; }

    public virtual CECIP_Proyecto iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
