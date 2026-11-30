using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatSignosSintomas
{
    public int iCveSignosSintomas { get; set; }

    public int? iOrden { get; set; }

    public int? iNumCatalogo { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteSignosSintomas> RAU_ReporteSignosSintomas { get; set; } = new List<RAU_ReporteSignosSintomas>();
}
