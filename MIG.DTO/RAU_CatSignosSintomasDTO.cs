using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatSignosSintomasDTO
{
    public int iCveSignosSintomas { get; set; }

    public int? iOrden { get; set; }

    public int? iNumCatalogo { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteSignosSintomasDTO> RAU_ReporteSignosSintomas { get; set; } = new List<RAU_ReporteSignosSintomasDTO>();
}
