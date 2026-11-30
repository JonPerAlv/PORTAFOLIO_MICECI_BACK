using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_ProyectoSeccionAvance
{
    public int iCveProyecto { get; set; }

    public int iCveSeccion { get; set; }

    public decimal? fPorcentaje { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public virtual CECIP_Proyecto iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_Usuarios? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
