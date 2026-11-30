using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatFormaOcurrio
{
    public int iCveFormaOcurrio { get; set; }

    public int? iOrden { get; set; }

    public string? cDescripcion { get; set; }

    public int? iCalificacion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAccComoOcurrio> RAU_ReporteAccComoOcurrio { get; set; } = new List<RAU_ReporteAccComoOcurrio>();
}
