using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatTipoLesionDTO
{
    public int iCveTipoLesion { get; set; }

    public int? iOrden { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_ReporteSospMaltratoTipoLesionDTO> RAU_ReporteSospMaltratoTipoLesion { get; set; } = new List<RAU_ReporteSospMaltratoTipoLesionDTO>();
}
