using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatSeccionDTO
{
    public int iCveSeccion { get; set; }

    public string? cDescSeccion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_CatCamposDTO> BR_CatCampos { get; set; } = new List<BR_CatCamposDTO>();
}
