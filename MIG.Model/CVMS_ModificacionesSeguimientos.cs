using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_ModificacionesSeguimientos
{
    public int iCveModificacionesSeguimiento { get; set; }

    public int iCveUnica { get; set; }

    public int iSemestre { get; set; }

    public int iAnio { get; set; }

    public int iCveUsuarioUltimaActualizacion { get; set; }

    public double? fCalificacion { get; set; }

    public DateTime? dFechaAplicacion { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;

    public virtual MIG_Usuarios iCveUsuarioUltimaActualizacionNavigation { get; set; } = null!;
}
