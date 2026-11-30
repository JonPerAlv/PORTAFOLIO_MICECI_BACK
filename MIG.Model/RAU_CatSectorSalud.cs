using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatSectorSalud
{
    public int iCveSectorSalud { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAtnMedicaSecSalud> RAU_ReporteAtnMedicaSecSalud { get; set; } = new List<RAU_ReporteAtnMedicaSecSalud>();
}
