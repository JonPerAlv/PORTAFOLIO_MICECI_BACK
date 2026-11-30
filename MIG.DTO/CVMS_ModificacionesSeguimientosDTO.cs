using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_ModificacionesSeguimientosDTO
{
    public int iCveModificacionesSeguimiento { get; set; }

    public int iCveUnica { get; set; }

    public int iSemestre { get; set; }

    public int iAnio { get; set; }

    public int iCveUsuarioUltimaActualizacion { get; set; }

    public double? fCalificacion { get; set; }

    public DateTime? dFechaAplicacion { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;

    public virtual MIG_UsuariosDTO iCveUsuarioUltimaActualizacionNavigation { get; set; } = null!;
}
