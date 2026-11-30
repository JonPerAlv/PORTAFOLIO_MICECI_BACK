using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class VAC_CatMotivosJustificaciones
{
    public int iCveMotivo { get; set; }

    public string? cMotivo { get; set; }

    public virtual ICollection<VAC_JustificacionNoVacuna> VAC_JustificacionNoVacuna { get; set; } = new List<VAC_JustificacionNoVacuna>();
}
