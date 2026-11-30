using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatConsecuencia
{
    public int iCveConsecuencia { get; set; }

    public int? iOrden { get; set; }

    public string? cDescripcion { get; set; }

    public int? iCalificacion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAccConsecuencia> RAU_ReporteAccConsecuencia { get; set; } = new List<RAU_ReporteAccConsecuencia>();
}
