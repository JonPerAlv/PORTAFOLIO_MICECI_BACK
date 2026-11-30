using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class VAC_CatReactivoDTO
{
    public int iCveReactivo { get; set; }

    public string cNombre { get; set; } = null!;

    public string? cDescripcion { get; set; }

    public virtual ICollection<VAC_VacunaAplicadaDTO> VAC_VacunaAplicada { get; set; } = new List<VAC_VacunaAplicadaDTO>();
}
