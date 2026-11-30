using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatProfesionalSaludIndico
{
    public int iCveProfesionalSaludIndico { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAtnMedicaIndicaciones> RAU_ReporteAtnMedicaIndicaciones { get; set; } = new List<RAU_ReporteAtnMedicaIndicaciones>();
}
