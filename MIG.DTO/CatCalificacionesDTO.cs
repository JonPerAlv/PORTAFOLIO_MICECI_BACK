using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CatCalificacionesDTO
{
    public int iCveCalificacion { get; set; }

    public string? cDescripcion { get; set; }

    public double? nValorMinimo { get; set; }

    public double? nValorMaximo { get; set; }

    public int iCveClasificacionAtencion { get; set; }

    public virtual CatClasificacionAtencionDTO iCveClasificacionAtencionNavigation { get; set; } = null!;
}
