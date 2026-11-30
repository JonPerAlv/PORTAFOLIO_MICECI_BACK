using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatProfesionalSalud
{
    public int iCveProfesionalSalud { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAtnMedicaProfSalud> RAU_ReporteAtnMedicaProfSalud { get; set; } = new List<RAU_ReporteAtnMedicaProfSalud>();

    public virtual ICollection<RAU_ReporteSeguimientos> RAU_ReporteSeguimientos { get; set; } = new List<RAU_ReporteSeguimientos>();
}
