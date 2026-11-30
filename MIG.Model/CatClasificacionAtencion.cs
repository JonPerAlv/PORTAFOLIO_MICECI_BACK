using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CatClasificacionAtencion
{
    public int iCveClasificacionAtencion { get; set; }

    public string? cDescripcion { get; set; }

    public bool bActivo { get; set; }

    public virtual ICollection<CatCalificaciones> CatCalificaciones { get; set; } = new List<CatCalificaciones>();
}
