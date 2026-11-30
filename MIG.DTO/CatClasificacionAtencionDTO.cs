using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CatClasificacionAtencionDTO
{
    public int iCveClasificacionAtencion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<CatCalificacionesDTO> CatCalificaciones { get; set; } = new List<CatCalificacionesDTO>();
}
