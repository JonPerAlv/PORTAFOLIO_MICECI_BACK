using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatAgresorDTO
{
    public int iCveAgresor { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_ReporteSospMaltratoAgresorDTO> RAU_ReporteSospMaltratoAgresor { get; set; } = new List<RAU_ReporteSospMaltratoAgresorDTO>();
}
