using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_ProyectoSeccionAvanceDTO
{
    public int iCveProyecto { get; set; }

    public int iCveSeccion { get; set; }

    public decimal? fPorcentaje { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public virtual CECIP_ProyectoDTO iCveProyectoNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
