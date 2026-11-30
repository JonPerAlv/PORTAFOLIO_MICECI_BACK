using System;

namespace MIG.DTO
{
    public partial class SP_ReporteVisitasConMotivoDTO
    {
        public int? iCveUnica { get; set; }
        public string? ccvedelegacion { get; set; }
        public string? cDelegacion { get; set; }
        public string? ccvelocalidad { get; set; }
        public string? cLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public int? iCveVisita { get; set; }
        public int? iAnio { get; set; }
        public DateTime? dFechaProgramacion { get; set; }
        public int? iCveEstatusVisita { get; set; }
        public string? cDescEstatusVisita { get; set; }
        public string? cUltimoMotivo { get; set; }
        public DateTime? dFechaCambio { get; set; }
    }
}
