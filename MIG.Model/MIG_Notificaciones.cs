using System;

namespace MIG.Model;

public partial class MIG_Notificaciones
{
    public int iCveNotificacion { get; set; }
    public string cTitulo { get; set; } = null!;
    public string cMensaje { get; set; } = null!;
    public string cTipoNotificacion { get; set; } = "AVISO";
    public string cNivelPrioridad { get; set; } = "MEDIA";
    public string cTipoAuditorio { get; set; } = "TODOS";
    public int? iCveRolDestino { get; set; }
    public int? iCveUsuarioDestino { get; set; }
    public DateTime dFechaInicio { get; set; }
    public DateTime dFechaFin { get; set; }
    public bool bRequiereConfirmacion { get; set; }
    public bool bActivo { get; set; }
    public int iCveUsuarioCrea { get; set; }
    public DateTime dFechaCreacion { get; set; }
}

public partial class MIG_NotificacionLecturas
{
    public int iCveLectura { get; set; }
    public int iCveNotificacion { get; set; }
    public int iCveUsuario { get; set; }
    public DateTime dFechaLectura { get; set; }
}
