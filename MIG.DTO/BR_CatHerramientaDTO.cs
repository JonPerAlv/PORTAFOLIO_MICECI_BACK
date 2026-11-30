using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatHerramientaDTO
{
    public int iCveCatHerramienta { get; set; }

    public string? cDescHerramienta { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CatSeccionDTO> BR_CatSeccion { get; set; } = new List<BR_CatSeccionDTO>();
}
