using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatTipoLesion
{
    public int iCveTipoLesion { get; set; }

    public int? iOrden { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_ReporteSospMaltratoTipoLesion> RAU_ReporteSospMaltratoTipoLesion { get; set; } = new List<RAU_ReporteSospMaltratoTipoLesion>();
}
