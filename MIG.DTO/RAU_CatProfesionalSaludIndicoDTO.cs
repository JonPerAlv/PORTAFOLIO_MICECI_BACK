using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatProfesionalSaludIndicoDTO
{
    public int iCveProfesionalSaludIndico { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_ReporteAtnMedicaIndicacionesDTO> RAU_ReporteAtnMedicaIndicaciones { get; set; } = new List<RAU_ReporteAtnMedicaIndicacionesDTO>();
}
