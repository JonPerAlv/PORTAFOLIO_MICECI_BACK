using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatComplicacion
{
    public int iCveComplicacion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteCierreComplicacion> RAU_ReporteCierreComplicacion { get; set; } = new List<RAU_ReporteCierreComplicacion>();
}
