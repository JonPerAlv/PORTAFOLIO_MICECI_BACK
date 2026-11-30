using System;
using System.Collections.Generic;

namespace MIG.Model;

public partial class MPS_Cuestionario
{
    public int iCveCuestionario { get; set; }

    public DateTime dFechaInicia { get; set; }

    public DateTime? dFechaFin { get; set; }

    public bool bActiva { get; set; }

    public virtual ICollection<MPS_CatPreguntaActivas> MPS_CatPreguntaActivas { get; set; } = new List<MPS_CatPreguntaActivas>();

    public virtual ICollection<MPS_CatTipoRespuestaActivas> MPS_CatTipoRespuestaActivas { get; set; } = new List<MPS_CatTipoRespuestaActivas>();

    public virtual ICollection<MPS_Respuestas> MPS_Respuestas { get; set; } = new List<MPS_Respuestas>();
}
