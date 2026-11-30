namespace MIG.DTO
{
    public partial class SP_ReporteCumplimientoGuarderiasDTO
    {
        public string? cMesAnio { get; set; }
        public string? cOOAD { get; set; }
        public string? cLocalidad { get; set; }
        public string? cEsquema { get; set; }
        public string? cNumeroUnidad { get; set; }
        public string? cNombreGuarderia { get; set; }
        public int? iPuntosObtenidosGuard { get; set; }
        public int? iPuntosEsperadosGuard { get; set; }
        public string? cPorcCumplimientoGuard { get; set; }
        public int? iPuntosObtenidosMensual { get; set; }
        public int? iPuntosEsperadosMensual { get; set; }
        public string? cPorcCumplimientoMensual { get; set; }
        public int? iPuntosObtenidosAnual { get; set; }
        public int? iPuntosEsperadosAnual { get; set; }
        public string? cPorcCumplimientoAnual { get; set; }
        public int? iParticipacionGuard { get; set; }
        public int? iParticipacionMensual { get; set; }
        public int? iParticipacionAnual { get; set; }
    }
}