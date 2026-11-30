using System;
using System.Collections.Generic;

namespace MIG.DTO;

public partial class MPS_VisitaRespuestasReporteDTO
{
    public int iCveRegistroRespuesta { get; set; }

    public int iCveUnica { get; set; }

    public int iCveCuestionario { get; set; }

    public int iCveVisita { get; set; }

    public int iCveRegistroPregunta { get; set; }

    public int? iRespuesta { get; set; }

    public string? cDescRespuesta { get; set; }

    public DateTime dFechaRegistro { get; set; }

    public DateTime dFechaultimaActualizacion { get; set; }

    //public virtual MPS_CuestionarioDTO iCveCuestionarioNavigation { get; set; } = null!;

    //public virtual MPS_CatPreguntaDTO iCveRegistroPreguntaNavigation { get; set; } = null!;

    //public virtual MPS_VisitaGuarderiaDTO iCveVisitaNavigation { get; set; } = null!;
}
