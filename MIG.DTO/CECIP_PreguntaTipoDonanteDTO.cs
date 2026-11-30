using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CECIP_PreguntaTipoDonanteDTO
{
    public int iCvePreguntaTipoDonante { get; set; }

    public int iCvePregunta { get; set; }

    public int iCveTipoDonante { get; set; }

    public int? iOrden { get; set; }

    public bool? bActivo { get; set; }

    public virtual CECIP_CatDonTipoDonanteDTO iCveTipoDonanteNavigation { get; set; } = null!;
}
