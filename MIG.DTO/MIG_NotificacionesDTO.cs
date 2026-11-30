using System;

namespace MIG.DTO
{
    public class MIG_NotificacionDTO
    {
        public int iCveNotificacion { get; set; }
        public string cTitulo { get; set; } = null!;
        public string cMensaje { get; set; } = null!;
        public string cTipoNotificacion { get; set; } = null!;
        public string cNivelPrioridad { get; set; } = null!;
        public string cTipoAuditorio { get; set; } = null!;
        public int? iCveRolDestino { get; set; }
        public int? iCveUsuarioDestino { get; set; }
        public DateTime dFechaInicio { get; set; }
        public DateTime dFechaFin { get; set; }
        public bool bRequiereConfirmacion { get; set; }
        public bool bActivo { get; set; }
        public int iCveUsuarioCrea { get; set; }
        public DateTime dFechaCreacion { get; set; }
        public int TotalLecturas { get; set; }
    }

    public class MIG_NotificacionCrearDTO
    {
        public string cTitulo { get; set; } = null!;
        public string cMensaje { get; set; } = null!;
        public string cTipoNotificacion { get; set; } = "AVISO"; // 'BLOQUEO_SISTEMA', 'ALERTA', 'AVISO', 'MENSAJE_DIRECTO'
        public string cNivelPrioridad { get; set; } = "MEDIA";  // 'ALTA', 'MEDIA', 'BAJA'
        public string cTipoAuditorio { get; set; } = "TODOS";   // 'TODOS', 'POR_ROL', 'POR_USUARIO'
        public int? iCveRolDestino { get; set; }
        public int? iCveUsuarioDestino { get; set; }
        public DateTime dFechaInicio { get; set; }
        public DateTime dFechaFin { get; set; }
        public bool bRequiereConfirmacion { get; set; }
        public int iCveUsuarioCrea { get; set; }
    }

    public class MIG_NotificacionMarcarLeidaDTO
    {
        public int iCveNotificacion { get; set; }
        public int iCveUsuario { get; set; }
    }
}
