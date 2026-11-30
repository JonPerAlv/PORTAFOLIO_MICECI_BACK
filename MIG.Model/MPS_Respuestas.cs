using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_Respuestas
{
    public int iCveRegistroRespuesta { get; set; }

    public int iCveUnica { get; set; }

    public int iCveCuestionario { get; set; }

    public int iCveVisita { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int? iRespuesta { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaUltimaActualizacion { get; set; }

    public virtual MPS_Cuestionario iCveCuestionarioNavigation { get; set; } = null!;

    public virtual MPS_CatPregunta iCveRegistroPreguntaNavigation { get; set; } = null!;

    public virtual Unidades iCveUnicaNavigation { get; set; } = null!;

    public virtual MPS_VisitaGuarderia iCveVisitaNavigation { get; set; } = null!;
}
