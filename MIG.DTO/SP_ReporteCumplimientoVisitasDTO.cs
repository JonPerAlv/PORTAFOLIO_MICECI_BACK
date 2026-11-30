using System;

namespace MIG.DTO
{
    public partial class SP_ReporteCumplimientoVisitasDTO
    {
        public int? iMes { get; set; }
        public int? iAnio { get; set; }
        public int? iVisitasRealizadas { get; set; }
        public int? iPadresParticipantes { get; set; }
        public int? iPapasParticipantes { get; set; }
        public int? iMamasParticipantes { get; set; }
        public int? iHorasInvertidas { get; set; }
        public int? iVisitas100 { get; set; }
        public decimal? fPorc100 { get; set; }
        public int? iVisitas90_99 { get; set; }
        public decimal? fPorc90_99 { get; set; }
        public int? iVisitas80_89 { get; set; }
        public decimal? fPorc80_89 { get; set; }
        public int? iVisitasMenor80 { get; set; }
        public decimal? fPorcMenor80 { get; set; }
        public int? iVisitasSinRealizar { get; set; }
        public decimal? fPorcSinRealizar { get; set; }
        public int? iTotalReal { get; set; }
        public int? iTotalEsperado { get; set; }
        public decimal? fPorcCumplimiento { get; set; }
    }
}
