#nullable disable
using System;

namespace MIG.DTO
{
    public class MIG_AvisoPrivacidad_Consultar_DTO
    {
        public int? iCveUnica { get; set; }
        public int? iCveUsuario { get; set; }
    }

    public class MIG_AvisoPrivacidad_Registrar_DTO
    {
        public int? iCveUnica { get; set; }
        public int iCveUsuario { get; set; }
        public string cNombreDirectora { get; set; }
        public string cCurpDirectora { get; set; }
        public string cPasswordConfirmacion { get; set; }
        public string cVersionAviso { get; set; } = "1.0";
        public string cObservaciones { get; set; }
    }

    public class MIG_AvisoPrivacidad_Response_DTO
    {
        public int iCveFirmaAviso { get; set; }
        public int? iCveUnica { get; set; }
        public int iCveUsuario { get; set; }
        public string cNombreDirectora { get; set; }
        public string cCurpDirectora { get; set; }
        public string cVersionAviso { get; set; }
        public DateTime dFechaFirma { get; set; }
        public string cHashSelloDigital { get; set; }
        public bool bVigente { get; set; }
        public DateTime? dFechaRelevo { get; set; }
        public int? iCveUsuarioRelevo { get; set; }
        public string cObservaciones { get; set; }
        public string cUsuarioRegistro { get; set; }
        public string cNombreUsuarioRegistro { get; set; }
        public string cUsuarioRelevo { get; set; }
    }

    public class MIG_AvisoPrivacidad_Monitoreo_DTO
    {
        public string cCveDelegacion { get; set; }
        public string cEstatusFiltro { get; set; }
    }

    public class MIG_AvisoPrivacidad_Monitoreo_Response_DTO
    {
        public int iCveUnica { get; set; }
        public string cCveDelegacion { get; set; }
        public string cNombreDelegacion { get; set; }
        public string cCveEsquema { get; set; }
        public string cCveNumeroUnidad { get; set; }
        public string cNombreGuarderia { get; set; }
        public string cNombreLocalidad { get; set; }
        public bool bTieneFirmaVigente { get; set; }
        public string cNombreDirectora { get; set; }
        public string cCurpDirectora { get; set; }
        public DateTime? dFechaFirma { get; set; }
        public string cHashSelloDigital { get; set; }
    }

    public class MIG_AvisoPrivacidad_AdminListarUsuarios_DTO
    {
        public string cCveDelegacion { get; set; }
        public int? iCveRol { get; set; }
        public string cEstatusFiltro { get; set; }
        public string cTextoBusqueda { get; set; }
    }

    public class MIG_AvisoPrivacidad_AdminListarUsuarios_Response_DTO
    {
        public int iCveUsuario { get; set; }
        public string cUsuario { get; set; }
        public string cNombrePersona { get; set; }
        public string cEmail { get; set; }
        public int iCveRol { get; set; }
        public string cDescRol { get; set; }
        public string cCveDelegacion { get; set; }
        public string cNombreDelegacion { get; set; }
        public int? iCveUnica { get; set; }
        public bool bTieneFirmaVigente { get; set; }
        public int iTotalFirmas { get; set; }
        public string cNombreFirmanteVigente { get; set; }
        public string cCurpFirmanteVigente { get; set; }
        public DateTime? dFechaFirmaVigente { get; set; }
        public string cHashSelloDigitalVigente { get; set; }
    }
}
