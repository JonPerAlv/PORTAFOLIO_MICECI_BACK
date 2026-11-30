using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class SIRE_Observaciones
{
    public int iCveObservaciones { get; set; }

    public int iCveUnica { get; set; }

    public string cObservacion { get; set; } = null!;

    public int iCveTipoObservador { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public bool iCveEstatus { get; set; }

    public virtual SIRE_CatTipoObservador iCveTipoObservadorNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;
}
