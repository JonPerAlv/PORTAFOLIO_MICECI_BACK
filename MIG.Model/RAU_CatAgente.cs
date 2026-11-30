using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatAgente
{
    public int iCveAgente { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public int? iCalificacion { get; set; }

    public virtual ICollection<RAU_ReporteAccAgente> RAU_ReporteAccAgente { get; set; } = new List<RAU_ReporteAccAgente>();
}
