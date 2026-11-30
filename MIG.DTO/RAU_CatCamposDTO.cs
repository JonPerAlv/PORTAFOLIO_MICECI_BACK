using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatCamposDTO
{
    public int iCveCampo { get; set; }

    public int? iCveSeccion { get; set; }

    public string? cDescCampo { get; set; }

    public string? cControl { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_ObservacionesDTO> RAU_Observaciones { get; set; } = new List<RAU_ObservacionesDTO>();

    public virtual RAU_CatSeccionDTO? iCveSeccionNavigation { get; set; }
}
