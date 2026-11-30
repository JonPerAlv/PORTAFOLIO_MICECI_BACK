using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatComplicacionDTO
{
    public int iCveComplicacion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteCierreComplicacionDTO> RAU_ReporteCierreComplicacion { get; set; } = new List<RAU_ReporteCierreComplicacionDTO>();
}
