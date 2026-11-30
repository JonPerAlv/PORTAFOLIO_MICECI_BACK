using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VAC_CatEnfermedades
{
    public int iCveEnfermedad { get; set; }

    public string? cDescEnfermedad { get; set; }

    public virtual ICollection<VAC_JustificacionNoVacuna> VAC_JustificacionNoVacuna { get; set; } = new List<VAC_JustificacionNoVacuna>();

    public virtual ICollection<VAC_VacunaAplicada> VAC_VacunaAplicada { get; set; } = new List<VAC_VacunaAplicada>();
}
