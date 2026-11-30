using System;

namespace MIG.DTO
{
    public class CVMS_ReporteSabana_Filtros_DTO
    {
        public int p_iAnio { get; set; }
        public int p_iSemestre { get; set; }
        public string? p_cCveDelegacion { get; set; }
        public int? p_iCveEstatus { get; set; }
    }

    public class CVMS_ReporteSabana_CatalogoPregunta_DTO
    {
        public string Columna { get; set; } = string.Empty;
        public string NumeralSeccion { get; set; } = string.Empty;
        public string Seccion { get; set; } = string.Empty;
        public string? Subseccion { get; set; }
        public int NumeralPregunta { get; set; }
        public string Pregunta { get; set; } = string.Empty;
        public bool bObligatoria { get; set; }
        public string? OpcionesPermitidas { get; set; }
        public string? Condicionante { get; set; }
    }
}
