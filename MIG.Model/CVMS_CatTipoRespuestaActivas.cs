using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class CVMS_CatTipoRespuestaActivas
{
    public int iCveRegistro { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int iAnio { get; set; }

    public int iSemestre { get; set; }

    public int iCveCatTipoRespuesta { get; set; }

    public virtual CVMS_CatTipoRespuesta iCveCatTipoRespuestaNavigation { get; set; } = null!;
}
