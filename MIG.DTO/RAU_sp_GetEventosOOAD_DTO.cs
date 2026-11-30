using System;

namespace MIG.DTO
{
    public class RAU_sp_GetEventosOOAD_DTO
    {
        public string? cCveDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public string? cCURP { get; set; }
        public DateTime? dFechaIdentificacion { get; set; }
        public int? iCveClasificacion { get; set; }
        public int? iConsecutivoGuarderia { get; set; }
        public int? iAnio { get; set; }
        public int? iConsecutivoGuarderiaXAnio { get; set; }
        public int? iCveSala { get; set; }
        public int? iCveEstatus { get; set; }
        public bool? bMas60Dias { get; set; }
        public string? cSortColumn { get; set; }
        public string? cSortDirection { get; set; }
        public int? iPage { get; set; }
        public int? iPageSize { get; set; }
    }
}
