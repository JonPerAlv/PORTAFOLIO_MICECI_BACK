using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VAC_CatEnfermedadesDTO
{
    public int iCveEnfermedad { get; set; }

    public string? cDescEnfermedad { get; set; }

    public virtual ICollection<VAC_JustificacionNoVacunaDTO> VAC_JustificacionNoVacuna { get; set; } = new List<VAC_JustificacionNoVacunaDTO>();

    public virtual ICollection<VAC_VacunaAplicadaDTO> VAC_VacunaAplicada { get; set; } = new List<VAC_VacunaAplicadaDTO>();
}
