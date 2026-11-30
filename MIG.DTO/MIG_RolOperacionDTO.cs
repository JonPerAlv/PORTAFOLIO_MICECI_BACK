using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MIG_RolOperacionDTO
{
    public int iCveRolOperacion { get; set; }

    public int iCveRol { get; set; }

    public int iCvePagina { get; set; }

    public bool? bAcceso { get; set; }

    public bool? bConsulta { get; set; }

    public bool? bRegistro { get; set; }

    public bool? bActualizacion { get; set; }

    public bool? bObservaciones { get; set; }

    public bool? bReportes { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime? dFechaUltimaActualizacion { get; set; }

    public int? iCveUsuarioRegistro { get; set; }

    public int? iCveUsuarioUltimaActualizacion { get; set; }

    public virtual MIG_CatPaginaDTO iCvePaginaNavigation { get; set; } = null!;

    public virtual MIG_CatRolDTO iCveRolNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO? iCveUsuarioRegistroNavigation { get; set; }

    public virtual MIG_UsuariosDTO? iCveUsuarioUltimaActualizacionNavigation { get; set; }
}
