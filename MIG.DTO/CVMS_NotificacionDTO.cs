using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_NotificacionDTO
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

    public virtual CVMS_CatEstatusDTO iCveEstatusCVMSNavigation { get; set; } = null!;

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;

    public virtual CVMS_VersionCuestionarioDTO iCveVersionNavigation { get; set; } = null!;
}
