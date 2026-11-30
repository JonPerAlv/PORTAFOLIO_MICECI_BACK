using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class BR_CatCamposDTO
{
    public int iCveCampo { get; set; }

    public int? iCveSeccion { get; set; }

    public string? cDescCampo { get; set; }

    public string? cControl { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<BR_ObservacionesDTO> BR_Observaciones { get; set; } = new List<BR_ObservacionesDTO>();

    public virtual BR_CatSeccionDTO? iCveSeccionNavigation { get; set; }
}
