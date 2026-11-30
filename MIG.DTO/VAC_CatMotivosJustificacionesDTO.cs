using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VAC_CatMotivosJustificacionesDTO
{
    public int iCveMotivo { get; set; }

    public string? cMotivo { get; set; }

    public virtual ICollection<VAC_JustificacionNoVacunaDTO> VAC_JustificacionNoVacuna { get; set; } = new List<VAC_JustificacionNoVacunaDTO>();
}
