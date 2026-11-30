using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class RAU_CatCalificaciones
{
    public int iCveCalificacion { get; set; }

    public string? cDescripcion { get; set; }

    public double? nValorMinimo { get; set; }

    public double? nValorMaximo { get; set; }

    public int iCveClasificacionAtencion { get; set; }

    public virtual RAU_CatClasificacionAtencion iCveClasificacionAtencionNavigation { get; set; } = null!;
}
