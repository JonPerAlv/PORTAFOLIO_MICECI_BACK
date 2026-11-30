using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_CatEstatusTransicion
{
    public int iCveCatEstatusTransicion { get; set; }

    public int iCveEstatusDestino { get; set; }

    public int iCveSeccionRequerida { get; set; }

    public decimal? iPorcentajeRequerido { get; set; }

    public bool? bObligatorio { get; set; }

    public virtual CECIP_CatEstatusProyecto iCveCatEstatusTransicionNavigation { get; set; } = null!;

    public virtual CECIP_CatEstatusProyecto iCveEstatusDestinoNavigation { get; set; } = null!;
}
