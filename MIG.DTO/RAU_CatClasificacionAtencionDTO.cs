using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class RAU_CatClasificacionAtencionDTO
{
    public int iCveClasificacionAtencion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_CatCalificacionesDTO> RAU_CatCalificaciones { get; set; } = new List<RAU_CatCalificacionesDTO>();
}
