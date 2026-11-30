using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VAC_CatReactivo
{
    public int iCveReactivo { get; set; }

    public string cNombre { get; set; } = null!;

    public string? cDescripcion { get; set; }

    public virtual ICollection<VAC_VacunaAplicada> VAC_VacunaAplicada { get; set; } = new List<VAC_VacunaAplicada>();
}
