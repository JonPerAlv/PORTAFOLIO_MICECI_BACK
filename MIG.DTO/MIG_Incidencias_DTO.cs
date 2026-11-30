#nullable disable
using System;

namespace MIG.DTO
{
    public class MIG_Incidencia_DTO
    {
        public int iCveIncidencia { get; set; }
        public string cTipoIncidencia { get; set; }
        public string cModulo { get; set; }
        public string cPantalla { get; set; }
        public string cTitulo { get; set; }
        public string cDescripcion { get; set; }
        public string cDetalleTecnico { get; set; }
        public string cUsuarioReporta { get; set; }
        public int? iCveUsuario { get; set; }
        public int iCveRol { get; set; }
        public string cDescRol { get; set; }
        public DateTime dFechaRegistro { get; set; }
        public string cEstatus { get; set; }
        public string cSeveridad { get; set; }
        public string cSolucion { get; set; }
        public string cVersionSolucion { get; set; }
        public string cUsuarioAtendio { get; set; }
        public DateTime? dFechaAtencion { get; set; }
    }

    public class MIG_IncidenciaCrear_DTO
    {
        public string cTipoIncidencia { get; set; }
        public string cModulo { get; set; }
        public string cPantalla { get; set; }
        public string cTitulo { get; set; }
        public string cDescripcion { get; set; }
        public string cDetalleTecnico { get; set; }
        public string cUsuarioReporta { get; set; }
        public int? iCveUsuario { get; set; }
        public int iCveRol { get; set; }
        public string cDescRol { get; set; }
        public string cSeveridad { get; set; }
    }

    public class MIG_IncidenciaActualizar_DTO
    {
        public int iCveIncidencia { get; set; }
        public string cEstatus { get; set; }
        public string cSolucion { get; set; }
        public string cVersionSolucion { get; set; }
        public string cUsuarioAtendio { get; set; }
        public bool bNotificarUsuario { get; set; } = true;
    }
}