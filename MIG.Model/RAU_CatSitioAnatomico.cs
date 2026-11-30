using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatSitioAnatomico
{
    public int iCveSitioAnatomico { get; set; }

    public int? iOrden { get; set; }

    public int? iCalificacion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAccSitAnatLes> RAU_ReporteAccSitAnatLes { get; set; } = new List<RAU_ReporteAccSitAnatLes>();

    public virtual ICollection<RAU_ReporteSospMaltratoSitAnatLes> RAU_ReporteSospMaltratoSitAnatLes { get; set; } = new List<RAU_ReporteSospMaltratoSitAnatLes>();
}
