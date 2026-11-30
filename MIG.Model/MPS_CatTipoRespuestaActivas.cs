using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_CatTipoRespuestaActivas
{
    public int iCveRegistro { get; set; }

    public int iCveCuestionario { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int iCveTipoRespuesta { get; set; }

    public virtual MPS_Cuestionario iCveCuestionarioNavigation { get; set; } = null!;

    public virtual MPS_CatPregunta iCveRegistroPreguntaNavigation { get; set; } = null!;

    public virtual MPS_CatTipoRespuesta iCveTipoRespuestaNavigation { get; set; } = null!;
}
