using System;

namespace MIG.DTO
{
    public class MIG_CatReporteDTO
    {
        public int iCveReporte { get; set; }
        public int iCveHerramienta { get; set; }
        public string cNombreReporte { get; set; } = null!;
        public string cNombreSP { get; set; } = null!;
        public string? cDescripcion { get; set; }
        public int iOrden { get; set; }
        public bool bActivo { get; set; }
        public DateTime? dFechaRegistro { get; set; }
    }
}
