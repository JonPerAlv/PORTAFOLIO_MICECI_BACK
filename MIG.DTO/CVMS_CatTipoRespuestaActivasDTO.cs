using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class CVMS_CatTipoRespuestaActivasDTO
{
    public int iCveRegistro { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int iAnio { get; set; }

    public int iSemestre { get; set; }

    public int iCveCatTipoRespuesta { get; set; }

    public virtual CVMS_CatTipoRespuestaDTO iCveCatTipoRespuestaNavigation { get; set; } = null!;
}
