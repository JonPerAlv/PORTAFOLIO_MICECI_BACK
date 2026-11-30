using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_CatEstatusTransicionDTO
{
    public int iCveCatEstatusTransicion { get; set; }

    public int iCveEstatusDestino { get; set; }

    public int iCveSeccionRequerida { get; set; }

    public decimal? iPorcentajeRequerido { get; set; }

    public bool? bObligatorio { get; set; }

    public virtual CECIP_CatEstatusProyectoDTO iCveCatEstatusTransicionNavigation { get; set; } = null!;

    public virtual CECIP_CatEstatusProyectoDTO iCveEstatusDestinoNavigation { get; set; } = null!;
}
