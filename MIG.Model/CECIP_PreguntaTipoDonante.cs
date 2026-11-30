using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CECIP_PreguntaTipoDonante
{
    public int iCvePreguntaTipoDonante { get; set; }

    public int iCvePregunta { get; set; }

    public int iCveTipoDonante { get; set; }

    public int? iOrden { get; set; }

    public bool? bActivo { get; set; }

    public virtual CECIP_CatDonTipoDonante iCveTipoDonanteNavigation { get; set; } = null!;
}
