using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatSectorSaludDTO
{
    public int iCveSectorSalud { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAtnMedicaSecSaludDTO> RAU_ReporteAtnMedicaSecSalud { get; set; } = new List<RAU_ReporteAtnMedicaSecSaludDTO>();
}
