using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatSitioAnatomicoDTO
{
    public int iCveSitioAnatomico { get; set; }

    public int? iOrden { get; set; }

    public int? iCalificacion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAccSitAnatLesDTO> RAU_ReporteAccSitAnatLes { get; set; } = new List<RAU_ReporteAccSitAnatLesDTO>();

    public virtual ICollection<RAU_ReporteSospMaltratoSitAnatLesDTO> RAU_ReporteSospMaltratoSitAnatLes { get; set; } = new List<RAU_ReporteSospMaltratoSitAnatLesDTO>();
}
