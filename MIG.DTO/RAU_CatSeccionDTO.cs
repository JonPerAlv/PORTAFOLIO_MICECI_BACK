using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatSeccionDTO
{
    public int iCveSeccion { get; set; }

    public string? cDescSeccion { get; set; }

    public bool? bActivo { get; set; }

    public virtual ICollection<RAU_CatCamposDTO> RAU_CatCampos { get; set; } = new List<RAU_CatCamposDTO>();

    public virtual ICollection<RAU_ObservacionesDTO> RAU_Observaciones { get; set; } = new List<RAU_ObservacionesDTO>();
}
