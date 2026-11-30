namespace MIG.DTO
{
    public class RUN_RptListaGuarderiasCercanas_Response_DTO
    {
        public int iCveUnica { get; set; }
        public string? cCveDelegacion { get; set; }
        public string? cDescDelegacion { get; set; }
        public string? cCveLocalidad { get; set; }
        public string? cDescLocalidad { get; set; }
        public string? cCveEsquema { get; set; }
        public string? cCveNumeroUnidad { get; set; }
        public string? cNomGuarderia { get; set; }
        public string? cDomicilio { get; set; }
        public double nLatitud { get; set; }
        public double nLongitud { get; set; }
        public double nDistancia { get; set; }
        public int iCveEstatus { get; set; }
        public string? cDescEstatus { get; set; }
    }
}
