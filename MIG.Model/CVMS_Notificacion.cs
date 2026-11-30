using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_Notificacion
{
    public int iCveNotificacion { get; set; }

    public int iCveUnica { get; set; }

    public int iCveVersion { get; set; }

    public int iCveEstatusCVMS { get; set; }

    public int iCveUsuarioRegistro { get; set; }

    public int iCveUsuarioUltimaActualizacion { get; set; }

    public double? fCalificacionTotal { get; set; }

    public DateTime? dFechaAplicacion { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public virtual CVMS_CatEstatus iCveEstatusCVMSNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;

    public virtual CVMS_VersionCuestionario iCveVersionNavigation { get; set; } = null!;
}
