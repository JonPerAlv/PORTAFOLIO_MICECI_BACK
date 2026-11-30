using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_AsignacionGuarderiasDTO
{
    public int iCveRegistro { get; set; }

    public int iCveUnica { get; set; }

    public int iSemestre { get; set; }

    public int iAnio { get; set; }

    public int iCveUsuario { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO iCveUsuarioNavigation { get; set; } = null!;
}
