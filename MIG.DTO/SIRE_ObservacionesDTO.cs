using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class SIRE_ObservacionesDTO
{
    public int iCveObservaciones { get; set; }

    public int iCveUnica { get; set; }

    public string cObservacion { get; set; } = null!;

    public int iCveTipoObservador { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public bool iCveEstatus { get; set; }

    public virtual SIRE_CatTipoObservadorDTO iCveTipoObservadorNavigation { get; set; } = null!;

    public virtual UnidadesDTO iCveUnicaNavigation { get; set; } = null!;
}
