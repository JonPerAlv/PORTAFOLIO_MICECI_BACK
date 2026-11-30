using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatProfesionalSaludDTO
{
    public int iCveProfesionalSalud { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAtnMedicaProfSaludDTO> RAU_ReporteAtnMedicaProfSalud { get; set; } = new List<RAU_ReporteAtnMedicaProfSaludDTO>();

    public virtual ICollection<RAU_ReporteSeguimientosDTO> RAU_ReporteSeguimientos { get; set; } = new List<RAU_ReporteSeguimientosDTO>();
}
