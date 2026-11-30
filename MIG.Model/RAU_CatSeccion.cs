using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatSeccion
{
    public int iCveSeccion { get; set; }

    public string? cDescSeccion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_CatCampos> RAU_CatCampos { get; set; } = new List<RAU_CatCampos>();

    public virtual ICollection<RAU_Observaciones> RAU_Observaciones { get; set; } = new List<RAU_Observaciones>();
}
