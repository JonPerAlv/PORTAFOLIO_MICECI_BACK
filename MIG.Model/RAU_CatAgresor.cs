using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatAgresor
{
    public int iCveAgresor { get; set; }

    public string? cDescripcion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_ReporteSospMaltratoAgresor> RAU_ReporteSospMaltratoAgresor { get; set; } = new List<RAU_ReporteSospMaltratoAgresor>();
}
