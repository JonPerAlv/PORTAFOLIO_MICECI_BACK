using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatClasificacionAtencion
{
    public int iCveClasificacionAtencion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<RAU_CatCalificaciones> RAU_CatCalificaciones { get; set; } = new List<RAU_CatCalificaciones>();
}
